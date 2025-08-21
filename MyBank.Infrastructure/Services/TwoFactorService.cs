using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MyBank.Application.Interfaces;
using MyBank.Domain.Entities;
using MyBank.Domain.Enum;
using MyBank.Domain.Results;
using MyBank.Domain.Settings;
using MyBank.Infrastructure.Helper;
using OtpNet;
using System.Runtime;
using System.Text.Json;

namespace MyBank.Infrastructure.Services
{
    public class TwoFactorService : ITwoFactorService
    {
        private readonly IApplicationDbContext _applicationDbContext;
        private readonly ISmsService _smsService;
        private readonly IEmailService _emailService;
        private readonly IEncryptionService _encryptionService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<TwoFactorService> _logger;
        private readonly TwoFactorSettings _settings;
        private readonly IMethodHelper _methodHelper;

        private const int TOTP_WINDOW = 1; 
        private const int SMS_CODE_LENGTH = 6;
        private const int EMAIL_CODE_LENGTH = 6;
        private const int BACKUP_CODE_LENGTH = 8;
        private const int BACKUP_CODE_COUNT = 10;
        private const int CODE_EXPIRY_MINUTES = 10;
        private const int MAX_ATTEMPTS_PER_HOUR = 5;

        public TwoFactorService(IApplicationDbContext applicationDbContext,
                                ISmsService smsService,
                                IEmailService emailService,
                                IEncryptionService encryptionService,
                                IHttpContextAccessor httpContextAccessor,
                                ILogger<TwoFactorService> logger,
                                IOptions<TwoFactorSettings> options,
                                IMethodHelper methodHelper)
        {
            _applicationDbContext = applicationDbContext;
            _smsService = smsService;
            _emailService = emailService;
            _encryptionService = encryptionService;
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
            _settings = options.Value;
            _methodHelper = methodHelper;
        }

        public async Task<TwoFactorServiceResult> EnableTwoFactorAsync(string userId, TwoFactorMethod method, string? phoneNumber = null, string? email = null)
        {
            try
            {
                var userTwoFactor = await _applicationDbContext.UserTwoFactors.FirstOrDefaultAsync(utf => utf.UserId  == userId);
                if (userTwoFactor == null)
                {
                    userTwoFactor = new UserTwoFactor
                    {
                        UserId = userId,
                        IsEnabled = false,
                        CreatedAt = DateTime.UtcNow,
                    };
                    _applicationDbContext.UserTwoFactors.Add(userTwoFactor);

                }

                var enabledMethods = _methodHelper.GetEnabledMethods(userTwoFactor.EnabledMethods);

                switch (method)
                {
                    case TwoFactorMethod.TOTP:
                        if (string.IsNullOrEmpty(userTwoFactor.SecretKey))
                        {
                            userTwoFactor.SecretKey = _methodHelper.GenerateSecretKey();
                        }
                        break;

                    case TwoFactorMethod.SMS:
                        if (string.IsNullOrEmpty(phoneNumber))
                            return new TwoFactorServiceResult { Success = false, Message = "Phone number is required for SMS 2FA" };
                        userTwoFactor.PhoneNumber = phoneNumber;
                        break;

                    case TwoFactorMethod.Email:
                        if (string.IsNullOrEmpty(email))
                            return new TwoFactorServiceResult { Success = false, Message = "Email is required for Email 2FA" };
                        userTwoFactor.Email = email;
                        break;
                }

                if (!enabledMethods.Contains(method))
                {
                    enabledMethods.Add(method);
                }

                userTwoFactor.EnabledMethods = JsonSerializer.Serialize(enabledMethods);
                userTwoFactor.UpdatedAt = DateTime.UtcNow;

                await _applicationDbContext.SaveChangesAsync();

                var result = new TwoFactorServiceResult { Success = true, Message = "Two factor authentication setup initiated" };

                if (method == TwoFactorMethod.TOTP)
                {
                    result.SecretKey = userTwoFactor.SecretKey;
                    result.QrCodeUri = _methodHelper.GenerateQrCodeUri(userTwoFactor.SecretKey!, email ?? userId, _settings.ApplicationName);
                    result.ManualEntryKey = _methodHelper.FormatSecretKeyForManualEntry(userTwoFactor.SecretKey!);
                }

                return result;
            }
            catch (Exception ex)
            {

                _logger.LogError(ex, "Error enabling two factor authentication for user {UserId}", userId);
                return new TwoFactorServiceResult { Success = false, Message = "An error occurred while enabling two factor authentication" };
            }
        }

        public async Task<TwoFactorServiceResult> DisableTwoFactorAsync(string userId, string verificationCode)
        {
            try
            {
                var userTwoFactor = await _applicationDbContext.UserTwoFactors.FirstOrDefaultAsync(utf => utf.UserId == userId);

                if (userTwoFactor == null || !userTwoFactor.IsEnabled)
                {
                    return new TwoFactorServiceResult { Success = false, Message = "Two factor authentication is not enabled" };
                }

                // Verify the current code before disabling
                var enabledMethods = _methodHelper.GetEnabledMethods(userTwoFactor.EnabledMethods);
                bool isValidCode = false;

                foreach (var method in enabledMethods)
                {
                    var verificationResult = await VerifyCodeAsync(userId, verificationCode, method);
                    if (verificationResult.Success)
                    {
                        isValidCode = true;
                        break;
                    }
                }

                if (!isValidCode)
                {
                    await LogTwoFactorAttemptAsync(userId, TwoFactorMethod.TOTP, false, "Invalid code during disable attempt");
                    return new TwoFactorServiceResult { Success = false, Message = "Invalid verification code" };
                }

                // Disable 2FA
                userTwoFactor.IsEnabled = false;
                userTwoFactor.EnabledMethods = string.Empty;
                userTwoFactor.SecretKey = null;
                userTwoFactor.BackupCodes = null;
                userTwoFactor.UpdatedAt = DateTime.UtcNow;

                // Remove all trusted devices
                var trustedDevices = await _applicationDbContext.TrustedDevices.Where(td => td.UserId == userId).ToListAsync();
                _applicationDbContext.TrustedDevices.RemoveRange(trustedDevices);

                await _applicationDbContext.SaveChangesAsync();

                return new TwoFactorServiceResult { Success = true, Message = "Two factor authentication has been disabled" };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error disabling two factor authentication for user {UserId}", userId);
                return new TwoFactorServiceResult { Success = false, Message = "An error occurred while disabling two factor authentication" };
            }
        }

        public async Task<TwoFactorServiceResult> VerifySetupAsync(string userId, string verificationCode, TwoFactorMethod method)
        {
            try
            {
                var userTwoFactor = await _applicationDbContext.UserTwoFactors.FirstOrDefaultAsync(utf => utf.UserId == userId);

                if (userTwoFactor == null)
                {
                    return new TwoFactorServiceResult { Success = false, Message = "Two factor authentication setup not found" };
                }

                var verificationResult = await VerifyCodeAsync(userId, verificationCode, method);

                if (!verificationResult.Success)
                {
                    return verificationResult;
                }

                // Enable 2FA after successful verification
                userTwoFactor.IsEnabled = true;
                userTwoFactor.UpdatedAt = DateTime.UtcNow;

                // Generate backup codes
                var backupCodesResult = await GenerateBackupCodesAsync(userId);

                await _applicationDbContext.SaveChangesAsync();

                await LogTwoFactorAttemptAsync(userId, method, true, "Setup completed successfully");

                return new TwoFactorServiceResult
                {
                    Success = true,
                    Message = "Two factor authentication has been enabled successfully",
                    BackupCodes = backupCodesResult.BackupCodes
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error verifying two factor setup for user {UserId}", userId);
                return new TwoFactorServiceResult { Success = false, Message = "An error occurred while verifying setup" };
            }
        }


        public async Task<TwoFactorServiceResult> GenerateQrCodeAsync(string userId, string userEmail, string applicationName)
        {
            try
            {
                var userTwoFactor = await _applicationDbContext.UserTwoFactors.FirstOrDefaultAsync(utf => utf.UserId == userId);

                if (userTwoFactor == null || string.IsNullOrEmpty(userTwoFactor.SecretKey))
                {
                    return new TwoFactorServiceResult { Success = false, Message = "TOTP is not set up for this user" };
                }

                var qrCodeUri = _methodHelper.GenerateQrCodeUri(userTwoFactor.SecretKey, userEmail, applicationName);
                var manualEntryKey = _methodHelper.FormatSecretKeyForManualEntry(userTwoFactor.SecretKey);

                return new TwoFactorServiceResult
                {
                    Success = true,
                    Message = "QR code generated successfully",
                    SecretKey = userTwoFactor.SecretKey,
                    QrCodeUri = qrCodeUri,
                    ManualEntryKey = manualEntryKey
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating QR code for user {UserId}", userId);
                return new TwoFactorServiceResult { Success = false, Message = "An error occurred while generating QR code" };
            }
        }

        public async Task<TwoFactorServiceResult> VerifyCodeAsync(string userId, string code, TwoFactorMethod method)
        {
            try
            {
                if (await IsRateLimitedAsync(userId))
                {
                    return new TwoFactorServiceResult { Success = false, Message = "Too many attempts. Please try again later." };
                }

                TwoFactorServiceResult result = method switch
                {
                    TwoFactorMethod.TOTP => await VerifyTotpCodeAsync(userId, code),
                    TwoFactorMethod.SMS => await VerifySmsCodeAsync(userId, code),
                    TwoFactorMethod.Email => await VerifyEmailCodeAsync(userId, code),
                    _ => new TwoFactorServiceResult { Success = false, Message = "Invalid verification method" }
                };

                await LogTwoFactorAttemptAsync(userId, method, result.Success, result.Success ? null : result.Message);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error verifying code for user {UserId}", userId);
                return new TwoFactorServiceResult { Success = false, Message = "An error occurred while verifying the code" };
            }
        }

        public async Task<TwoFactorServiceResult> VerifyTotpCodeAsync(string userId, string totpCode)
        {
            try
            {
                var userTwoFactor = await _applicationDbContext.UserTwoFactors.FirstOrDefaultAsync(utf => utf.UserId == userId);

                if (userTwoFactor == null || string.IsNullOrEmpty(userTwoFactor.SecretKey))
                {
                    return new TwoFactorServiceResult { Success = false, Message = "TOTP is not set up for this user" };
                }

                var secretKey = Base32Encoding.ToBytes(userTwoFactor.SecretKey);
                var totp = new Totp(secretKey);

                var isValid = totp.VerifyTotp(totpCode, out _, new VerificationWindow(TOTP_WINDOW, TOTP_WINDOW));

                return new TwoFactorServiceResult
                {
                    Success = isValid,
                    Message = isValid ? "TOTP code verified successfully" : "Invalid TOTP code"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error verifying TOTP code for user {UserId}", userId);
                return new TwoFactorServiceResult { Success = false, Message = "An error occurred while verifying TOTP code" };
            }
        }


        public async Task<TwoFactorServiceResult> VerifySmsCodeAsync(string userId, string smsCode)
        {
            try
            {
                var twoFactorCode = await _applicationDbContext.TwoFactorCodes
                    .FirstOrDefaultAsync(tfc => tfc.UserId == userId &&
                                               tfc.Code == smsCode &&
                                               tfc.CodeType == TwoFactorCodeType.SMS &&
                                               !tfc.IsUsed &&
                                               tfc.ExpiresAt > DateTime.UtcNow);

                if (twoFactorCode == null)
                {
                    return new TwoFactorServiceResult { Success = false, Message = "Invalid or expired SMS code" };
                }

                twoFactorCode.IsUsed = true;
                await _applicationDbContext.SaveChangesAsync();

                return new TwoFactorServiceResult
                {
                    Success = true,
                    Message = "SMS code verified successfully"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error verifying SMS code for user {UserId}", userId);
                return new TwoFactorServiceResult { Success = false, Message = "An error occurred while verifying SMS code" };
            }
        }


        public async Task<TwoFactorServiceResult> VerifyEmailCodeAsync(string userId, string emailCode)
        {
            try
            {
                var twoFactorCode = await _applicationDbContext.TwoFactorCodes
                    .FirstOrDefaultAsync(tfc => tfc.UserId == userId &&
                                               tfc.Code == emailCode &&
                                               tfc.CodeType == TwoFactorCodeType.Email &&
                                               !tfc.IsUsed &&
                                               tfc.ExpiresAt > DateTime.UtcNow);

                if (twoFactorCode == null)
                {
                    return new TwoFactorServiceResult { Success = false, Message = "Invalid or expired email code" };
                }

                twoFactorCode.IsUsed = true;
                await _applicationDbContext.SaveChangesAsync();

                return new TwoFactorServiceResult
                {
                    Success = true,
                    Message = "Email code verified successfully"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error verifying email code for user {UserId}", userId);
                return new TwoFactorServiceResult { Success = false, Message = "An error occurred while verifying email code" };
            }
        }

        public async Task<TwoFactorServiceResult> GenerateBackupCodesAsync(string userId)
        {
            try
            {
                var backupCodes = new List<string>();

                for (int i = 0; i < BACKUP_CODE_COUNT; i++)
                {
                    backupCodes.Add(_methodHelper.GenerateBackupCode());
                }

                var userTwoFactor = await _applicationDbContext.UserTwoFactors.FirstOrDefaultAsync(utf => utf.UserId == userId);
                if (userTwoFactor != null)
                {
                    var encryptedBackupCodes = await _encryptionService.EncryptAsync(JsonSerializer.Serialize(backupCodes));
                    userTwoFactor.BackupCodes = encryptedBackupCodes;
                    userTwoFactor.UpdatedAt = DateTime.UtcNow;
                    await _applicationDbContext.SaveChangesAsync();
                }

                return new TwoFactorServiceResult
                {
                    Success = true,
                    Message = "Backup codes generated successfully",
                    BackupCodes = backupCodes
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating backup codes for user {UserId}", userId);
                return new TwoFactorServiceResult { Success = false, Message = "An error occurred while generating backup codes" };
            }
        }

        public async Task<TwoFactorServiceResult> RegenerateBackupCodesAsync(string userId, string verificationCode)
        {
            try
            {
                var userTwoFactor = await _applicationDbContext.UserTwoFactors.FirstOrDefaultAsync(utf => utf.UserId == userId);

                if (userTwoFactor == null || !userTwoFactor.IsEnabled)
                {
                    return new TwoFactorServiceResult { Success = false, Message = "Two factor authentication is not enabled" };
                }

                // Verify current code before regenerating
                var enabledMethods = _methodHelper.GetEnabledMethods(userTwoFactor.EnabledMethods);
                bool isValidCode = false;

                foreach (var method in enabledMethods)
                {
                    var verificationResult = await VerifyCodeAsync(userId, verificationCode, method);
                    if (verificationResult.Success)
                    {
                        isValidCode = true;
                        break;
                    }
                }

                if (!isValidCode)
                {
                    return new TwoFactorServiceResult { Success = false, Message = "Invalid verification code" };
                }

                return await GenerateBackupCodesAsync(userId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error regenerating backup codes for user {UserId}", userId);
                return new TwoFactorServiceResult { Success = false, Message = "An error occurred while regenerating backup codes" };
            }
        }

        public async Task<TwoFactorServiceResult> VerifyBackupCodeAsync(string userId, string backupCode)
        {
            try
            {
                var userTwoFactor = await _applicationDbContext.UserTwoFactors.FirstOrDefaultAsync(utf => utf.UserId == userId);

                if (userTwoFactor == null || string.IsNullOrEmpty(userTwoFactor.BackupCodes))
                {
                    return new TwoFactorServiceResult { Success = false, Message = "No backup codes found" };
                }

                var encryptedBackupCodes = userTwoFactor.BackupCodes;
                var decryptedBackupCodes = await _encryptionService.DecryptAsync(encryptedBackupCodes);
                var backupCodes = JsonSerializer.Deserialize<List<string>>(decryptedBackupCodes);

                if (backupCodes == null || !backupCodes.Contains(backupCode))
                {
                    return new TwoFactorServiceResult { Success = false, Message = "Invalid backup code" };
                }

                // Remove used backup code
                backupCodes.Remove(backupCode);
                var updatedEncryptedCodes = await _encryptionService.EncryptAsync(JsonSerializer.Serialize(backupCodes));
                userTwoFactor.BackupCodes = updatedEncryptedCodes;
                userTwoFactor.UpdatedAt = DateTime.UtcNow;

                await _applicationDbContext.SaveChangesAsync();

                return new TwoFactorServiceResult
                {
                    Success = true,
                    Message = "Backup code verified successfully",
                    RemainingCodes = backupCodes.Count
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error verifying backup code for user {UserId}", userId);
                return new TwoFactorServiceResult { Success = false, Message = "An error occurred while verifying backup code" };
            }
        }

        public async Task<TwoFactorServiceResult> GetBackupCodesAsync(string userId)
        {
            try
            {
                var userTwoFactor = await _applicationDbContext.UserTwoFactors.FirstOrDefaultAsync(utf => utf.UserId == userId);

                if (userTwoFactor == null || string.IsNullOrEmpty(userTwoFactor.BackupCodes))
                {
                    return new TwoFactorServiceResult { Success = false, Message = "No backup codes found" };
                }

                var encryptedBackupCodes = userTwoFactor.BackupCodes;
                var decryptedBackupCodes = await _encryptionService.DecryptAsync(encryptedBackupCodes);
                var backupCodes = JsonSerializer.Deserialize<List<string>>(decryptedBackupCodes);

                return new TwoFactorServiceResult
                {
                    Success = true,
                    Message = "Backup codes retrieved successfully",
                    BackupCodes = backupCodes,
                    RemainingCodes = backupCodes?.Count ?? 0
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting backup codes for user {UserId}", userId);
                return new TwoFactorServiceResult { Success = false, Message = "An error occurred while retrieving backup codes" };
            }
        }

        public async Task<TwoFactorServiceResult> SendSmsCodeAsync(string userId, string phoneNumber)
        {
            try
            {
                if (await IsRateLimitedAsync(userId))
                {
                    return new TwoFactorServiceResult { Success = false, Message = "Too many SMS requests. Please try again later." };
                }

                var code = _methodHelper.GenerateNumericCode(SMS_CODE_LENGTH);
                var expiresAt = DateTime.UtcNow.AddMinutes(CODE_EXPIRY_MINUTES);

                // Store the code
                var twoFactorCode = new TwoFactorCode
                {
                    UserId = userId,
                    Code = code,
                    CodeType = TwoFactorCodeType.SMS,
                    ExpiresAt = expiresAt,
                    CreatedAt = DateTime.UtcNow,
                    IpAddress = _methodHelper.GetClientIpAddress()
                };

                _applicationDbContext.TwoFactorCodes.Add(twoFactorCode);
                await _applicationDbContext.SaveChangesAsync();

                // Send SMS
                var smsResult = await _smsService.SendSmsAsync(phoneNumber, $"Your verification code is: {code}. This code expires in {CODE_EXPIRY_MINUTES} minutes.");

                if (!smsResult.Success)
                {
                    return new TwoFactorServiceResult { Success = false, Message = "Failed to send SMS code" };
                }

                return new TwoFactorServiceResult
                {
                    Success = true,
                    Message = "SMS code sent successfully",
                    ExpiresAt = expiresAt
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending SMS code for user {UserId}", userId);
                return new TwoFactorServiceResult { Success = false, Message = "An error occurred while sending SMS code" };
            }
        }


        public async Task<TwoFactorServiceResult> SendEmailCodeAsync(string userId, string email)
        {
            try
            {
                if (await IsRateLimitedAsync(userId))
                {
                    return new TwoFactorServiceResult { Success = false, Message = "Too many email requests. Please try again later." };
                }

                var code = _methodHelper.GenerateNumericCode(EMAIL_CODE_LENGTH);
                var expiresAt = DateTime.UtcNow.AddMinutes(CODE_EXPIRY_MINUTES);

                // Store the code
                var twoFactorCode = new TwoFactorCode
                {
                    UserId = userId,
                    Code = code,
                    CodeType = TwoFactorCodeType.Email,
                    ExpiresAt = expiresAt,
                    CreatedAt = DateTime.UtcNow,
                    IpAddress = _methodHelper.GetClientIpAddress()
                };

                _applicationDbContext.TwoFactorCodes.Add(twoFactorCode);
                await _applicationDbContext.SaveChangesAsync();

                // Send Email
                var subject = "Your Two-Factor Authentication Code";
                var body = $"Your verification code is: <strong>{code}</strong><br/>This code expires in {CODE_EXPIRY_MINUTES} minutes.";

                var emailResult = await _emailService.SendEmailAsync(email, subject, body);

                if (!emailResult.Success)
                {
                    return new TwoFactorServiceResult { Success = false, Message = "Failed to send email code" };
                }

                return new TwoFactorServiceResult
                {
                    Success = true,
                    Message = "Email code sent successfully",
                    ExpiresAt = expiresAt
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending email code for user {UserId}", userId);
                return new TwoFactorServiceResult { Success = false, Message = "An error occurred while sending email code" };
            }
        }


        public async Task<TwoFactorStatusResult> GetTwoFactorStatusAsync(string userId)
        {
            try
            {
                var userTwoFactor = await _applicationDbContext.UserTwoFactors.FirstOrDefaultAsync(utf => utf.UserId == userId);

                if (userTwoFactor == null)
                {
                    return new TwoFactorStatusResult
                    {
                        Success = true,
                        Message = "Two factor authentication status retrieved",
                        IsEnabled = false,
                        EnabledMethods = new List<TwoFactorMethod>(),
                        HasBackupCodes = false,
                        RemainingBackupCodes = 0
                    };
                }

                var enabledMethods = _methodHelper.GetEnabledMethods(userTwoFactor.EnabledMethods);
                int remainingBackupCodes = 0;

                if (!string.IsNullOrEmpty(userTwoFactor.BackupCodes))
                {
                    var decryptedBackupCodes = await _encryptionService.DecryptAsync(userTwoFactor.BackupCodes);
                    var backupCodes = JsonSerializer.Deserialize<List<string>>(decryptedBackupCodes);
                    remainingBackupCodes = backupCodes?.Count ?? 0;
                }

                return new TwoFactorStatusResult
                {
                    Success = true,
                    Message = "Two factor authentication status retrieved",
                    IsEnabled = userTwoFactor.IsEnabled,
                    EnabledMethods = enabledMethods,
                    HasBackupCodes = !string.IsNullOrEmpty(userTwoFactor.BackupCodes),
                    RemainingBackupCodes = remainingBackupCodes,
                    MaskedPhoneNumber = _methodHelper.MaskPhoneNumber(userTwoFactor.PhoneNumber),
                    MaskedEmail = _methodHelper.MaskEmail(userTwoFactor.Email)
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting two factor status for user {UserId}", userId);
                return new TwoFactorStatusResult { Success = false, Message = "An error occurred while retrieving status" };
            }
        }

        public async Task<bool> IsTwoFactorEnabledAsync(string userId)
        {
            try
            {
                var userTwoFactor = await _applicationDbContext.UserTwoFactors.FirstOrDefaultAsync(utf => utf.UserId == userId);
                return userTwoFactor?.IsEnabled ?? false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking if two factor is enabled for user {UserId}", userId);
                return false;
            }
        }

        public async Task<bool> RequiresTwoFactorAsync(string userId)
        {
            try
            {
                var isTwoFactorEnabled = await IsTwoFactorEnabledAsync(userId);
                if (!isTwoFactorEnabled) return false;

                // Check if device is trusted
                var deviceId = _methodHelper.GetDeviceId();
                if (!string.IsNullOrEmpty(deviceId))
                {
                    var isDeviceTrusted = await IsDeviceTrustedAsync(userId, deviceId);
                    return !isDeviceTrusted;
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking if user requires two factor for user {UserId}", userId);
                return false;
            }
        }

        public async Task<TwoFactorServiceResult> RememberDeviceAsync(string userId, string? deviceId = null)
        {
            try
            {
                deviceId ??= _methodHelper.GetDeviceId();
                if (string.IsNullOrEmpty(deviceId))
                {
                    return new TwoFactorServiceResult { Success = false, Message = "Unable to identify device" };
                }

                var existingDevice = await _applicationDbContext.TrustedDevices
                    .FirstOrDefaultAsync(td => td.UserId == userId && td.DeviceId == deviceId);

                if (existingDevice != null)
                {
                    existingDevice.ExpiresAt = DateTime.UtcNow.AddDays(_settings.TrustedDeviceExpiryDays);
                    existingDevice.LastUsedAt = DateTime.UtcNow;
                    existingDevice.IsActive = true;
                }
                else
                {
                    var trustedDevice = new TrustedDevice
                    {
                        UserId = userId,
                        DeviceId = deviceId,
                        DeviceName = _methodHelper.GetDeviceName(),
                        UserAgent = _methodHelper.GetUserAgent(),
                        IpAddress = _methodHelper.GetClientIpAddress(),
                        CreatedAt = DateTime.UtcNow,
                        ExpiresAt = DateTime.UtcNow.AddDays(_settings.TrustedDeviceExpiryDays),
                        LastUsedAt = DateTime.UtcNow,
                        IsActive = true
                    };

                    _applicationDbContext.TrustedDevices.Add(trustedDevice);
                }

                await _applicationDbContext.SaveChangesAsync();

                return new TwoFactorServiceResult { Success = true, Message = "Device remembered successfully" };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error remembering device for user {UserId}", userId);
                return new TwoFactorServiceResult { Success = false, Message = "An error occurred while remembering device" };
            }
        }

        public async Task<bool> IsDeviceTrustedAsync(string userId, string deviceId)
        {
            try
            {
                var trustedDevice = await _applicationDbContext.TrustedDevices
                    .FirstOrDefaultAsync(td => td.UserId == userId &&
                                              td.DeviceId == deviceId &&
                                              td.IsActive &&
                                              td.ExpiresAt > DateTime.UtcNow);

                if (trustedDevice != null)
                {
                    trustedDevice.LastUsedAt = DateTime.UtcNow;
                    await _applicationDbContext.SaveChangesAsync();
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking if device is trusted for user {UserId}", userId);
                return false;
            }
        }

        public async Task<TwoFactorServiceResult> RemoveTrustedDeviceAsync(string userId, string deviceId)
        {
            try
            {
                var trustedDevice = await _applicationDbContext.TrustedDevices
                    .FirstOrDefaultAsync(td => td.UserId == userId && td.DeviceId == deviceId);

                if (trustedDevice == null)
                {
                    return new TwoFactorServiceResult { Success = false, Message = "Trusted device not found" };
                }

                _applicationDbContext.TrustedDevices.Remove(trustedDevice);
                await _applicationDbContext.SaveChangesAsync();

                return new TwoFactorServiceResult { Success = true, Message = "Trusted device removed successfully" };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removing trusted device for user {UserId}", userId);
                return new TwoFactorServiceResult { Success = false, Message = "An error occurred while removing trusted device" };
            }
        }

        public async Task<List<string>> GetTrustedDevicesAsync(string userId)
        {
            try
            {
                var trustedDevices = await _applicationDbContext.TrustedDevices
                    .Where(td => td.UserId == userId && td.IsActive && td.ExpiresAt > DateTime.UtcNow)
                    .Select(td => td.DeviceId)
                    .ToListAsync();

                return trustedDevices;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting trusted devices for user {UserId}", userId);
                return new List<string>();
            }
        }

        public async Task LogTwoFactorAttemptAsync(string userId, TwoFactorMethod method, bool isSuccessful, string? failureReason = null, string? ipAddress = null, string? userAgent = null)
        {
            try
            {
                var attempt = new TwoFactorAttempt
                {
                    UserId = userId,
                    Method = method,
                    IsSuccessful = isSuccessful,
                    IpAddress = ipAddress ?? _methodHelper.GetClientIpAddress(),
                    UserAgent = userAgent ?? _methodHelper.GetUserAgent(),
                    AttemptedAt = DateTime.UtcNow,
                    FailureReason = failureReason
                };

                _applicationDbContext.TwoFactorAttempts.Add(attempt);
                await _applicationDbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error logging two factor attempt for user {UserId}", userId);
            }
        }

        public async Task<bool> IsRateLimitedAsync(string userId, string? ipAddress = null)
        {
            try
            {
                ipAddress ??= _methodHelper.GetClientIpAddress();
                var oneHourAgo = DateTime.UtcNow.AddHours(-1);

                var attemptCount = await _applicationDbContext.TwoFactorAttempts
                    .CountAsync(tfa => (tfa.UserId == userId || tfa.IpAddress == ipAddress) &&
                                      !tfa.IsSuccessful &&
                                      tfa.AttemptedAt > oneHourAgo);

                return attemptCount >= MAX_ATTEMPTS_PER_HOUR;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking rate limit for user {UserId}", userId);
                return false;
            }
        }

        public async Task CleanupExpiredCodesAsync()
        {
            try
            {
                var expiredCodes = await _applicationDbContext.TwoFactorCodes
                    .Where(tfc => tfc.ExpiresAt < DateTime.UtcNow)
                    .ToListAsync();

                _applicationDbContext.TwoFactorCodes.RemoveRange(expiredCodes);

                var expiredDevices = await _applicationDbContext.TrustedDevices
                    .Where(td => td.ExpiresAt < DateTime.UtcNow)
                    .ToListAsync();

                _applicationDbContext.TrustedDevices.RemoveRange(expiredDevices);

                var oldAttempts = await _applicationDbContext.TwoFactorAttempts
                    .Where(tfa => tfa.AttemptedAt < DateTime.UtcNow.AddDays(-30))
                    .ToListAsync();

                _applicationDbContext.TwoFactorAttempts.RemoveRange(oldAttempts);

                await _applicationDbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error cleaning up expired two factor data");
            }
        }


    }
}
