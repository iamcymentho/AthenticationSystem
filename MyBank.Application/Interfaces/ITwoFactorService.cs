using FluentValidation;
using MyBank.Domain.Enum;
using MyBank.Domain.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Model;

namespace MyBank.Application.Interfaces
{
    public interface ITwoFactorService
    {
        // Setup and Management
        Task<TwoFactorServiceResult> EnableTwoFactorAsync(string userId, TwoFactorMethod method, string? phoneNumber = null, string? email = null);
        Task<TwoFactorServiceResult> DisableTwoFactorAsync(string userId, string verificationCode);
        Task<TwoFactorServiceResult> VerifySetupAsync(string userId, string verificationCode, TwoFactorMethod method);

        // QR Code Generation (for TOTP)
        Task<TwoFactorServiceResult> GenerateQrCodeAsync(string userId, string userEmail, string applicationName);

        // Code Verification
        Task<TwoFactorServiceResult> VerifyCodeAsync(string userId, string code, TwoFactorMethod method);
        Task<TwoFactorServiceResult> VerifyTotpCodeAsync(string userId, string totpCode);
        Task<TwoFactorServiceResult> VerifySmsCodeAsync(string userId, string smsCode);
        Task<TwoFactorServiceResult> VerifyEmailCodeAsync(string userId, string emailCode);

        // Backup Codes
        Task<TwoFactorServiceResult> GenerateBackupCodesAsync(string userId);
        Task<TwoFactorServiceResult> RegenerateBackupCodesAsync(string userId, string verificationCode);
        Task<TwoFactorServiceResult> VerifyBackupCodeAsync(string userId, string backupCode);
        Task<TwoFactorServiceResult> GetBackupCodesAsync(string userId);

        // SMS and Email
        Task<TwoFactorServiceResult> SendSmsCodeAsync(string userId, string phoneNumber);
        Task<TwoFactorServiceResult> SendEmailCodeAsync(string userId, string email);

        // Status and Information
        Task<TwoFactorStatusResult> GetTwoFactorStatusAsync(string userId);
        Task<bool> IsTwoFactorEnabledAsync(string userId);
        Task<bool> RequiresTwoFactorAsync(string userId);

        // Device Management
        Task<TwoFactorServiceResult> RememberDeviceAsync(string userId, string? deviceId = null);
        Task<bool> IsDeviceTrustedAsync(string userId, string deviceId);
        Task<TwoFactorServiceResult> RemoveTrustedDeviceAsync(string userId, string deviceId);
        Task<List<string>> GetTrustedDevicesAsync(string userId);

        // Security and Monitoring
        Task LogTwoFactorAttemptAsync(string userId, TwoFactorMethod method, bool isSuccessful, string? failureReason = null, string? ipAddress = null, string? userAgent = null);
        Task<bool> IsRateLimitedAsync(string userId, string? ipAddress = null);
        Task CleanupExpiredCodesAsync();
    }
}
