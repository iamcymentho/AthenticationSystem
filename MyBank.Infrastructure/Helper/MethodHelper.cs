using Microsoft.AspNetCore.Http;
using MyBank.Application.Interfaces;
using MyBank.Domain.Enum;
using OtpNet;
using System.Text;
using System.Text.Json;

namespace MyBank.Infrastructure.Helper
{
    public class MethodHelper : IMethodHelper
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private const int BACKUP_CODE_LENGTH = 8;

        public MethodHelper(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }
        public string GenerateSecretKey()
        {
            var key = KeyGeneration.GenerateRandomKey(20);
            return Base32Encoding.ToString(key);
        }

        public string GenerateBackupCode()
        {
            var random = new Random();
            var code = new StringBuilder();

            for (int i = 0; i < BACKUP_CODE_LENGTH; i++)
            {
                code.Append(random.Next(0, 10));
            }

            return code.ToString();
        }

        public string GenerateNumericCode(int length)
        {
            var random = new Random();
            var code = new StringBuilder();

            for (int i = 0; i < length; i++)
            {
                code.Append(random.Next(0, 10));
            }

            return code.ToString();
        }

        public string GenerateQrCodeUri(string secretKey, string userEmail, string applicationName)
        {
            return $"otpauth://totp/{Uri.EscapeDataString(applicationName)}:{Uri.EscapeDataString(userEmail)}?secret={secretKey}&issuer={Uri.EscapeDataString(applicationName)}";
        }

        public string FormatSecretKeyForManualEntry(string secretKey)
        {
            return secretKey.ToUpper().Insert(4, " ").Insert(9, " ").Insert(14, " ").Insert(19, " ");
        }

        public List<TwoFactorMethod> GetEnabledMethods(string enabledMethodsJson)
        {
            try
            {
                if (string.IsNullOrEmpty(enabledMethodsJson))
                    return new List<TwoFactorMethod>();

                return JsonSerializer.Deserialize<List<TwoFactorMethod>>(enabledMethodsJson) ?? new List<TwoFactorMethod>();
            }
            catch
            {
                return new List<TwoFactorMethod>();
            }
        }

        public string? MaskPhoneNumber(string? phoneNumber)
        {
            if (string.IsNullOrEmpty(phoneNumber) || phoneNumber.Length < 4)
                return phoneNumber;

            return $"***-***-{phoneNumber.Substring(phoneNumber.Length - 4)}";
        }

        public string? MaskEmail(string? email)
        {
            if (string.IsNullOrEmpty(email) || !email.Contains("@"))
                return email;

            var parts = email.Split('@');
            var username = parts[0];
            var domain = parts[1];

            if (username.Length <= 2)
                return email;

            return $"{username.Substring(0, 2)}***@{domain}";
        }

        public string? GetClientIpAddress()
        {
            return _httpContextAccessor.HttpContext?.Connection?.RemoteIpAddress?.ToString();
        }

        public string? GetUserAgent()
        {
            return _httpContextAccessor.HttpContext?.Request?.Headers["User-Agent"];
        }

        public string GetDeviceId()
        {
            // Generate or retrieve device ID from cookies/headers
            var deviceId = _httpContextAccessor.HttpContext?.Request?.Cookies["DeviceId"];

            if (string.IsNullOrEmpty(deviceId))
            {
                deviceId = Guid.NewGuid().ToString();
                _httpContextAccessor.HttpContext?.Response?.Cookies?.Append("DeviceId", deviceId, new CookieOptions
                {
                    Expires = DateTimeOffset.UtcNow.AddYears(1),
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict
                });
            }

            return deviceId;
        }

        public string GetDeviceName()
        {
            var userAgent = GetUserAgent();
            if (string.IsNullOrEmpty(userAgent))
                return "Unknown Device";

            // Simple device name extraction from user agent
            if (userAgent.Contains("iPhone")) return "iPhone";
            if (userAgent.Contains("iPad")) return "iPad";
            if (userAgent.Contains("Android")) return "Android Device";
            if (userAgent.Contains("Windows")) return "Windows Device";
            if (userAgent.Contains("Mac")) return "Mac";
            if (userAgent.Contains("Linux")) return "Linux Device";

            return "Unknown Device";
        }

    }

}

