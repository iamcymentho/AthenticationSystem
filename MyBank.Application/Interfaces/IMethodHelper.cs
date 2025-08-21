using MyBank.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBank.Application.Interfaces
{
    public interface IMethodHelper
    {
        string GenerateSecretKey();
        string GenerateBackupCode();
        string GenerateNumericCode(int length);
        string GenerateQrCodeUri(string secretKey, string userEmail, string applicationName);
        string FormatSecretKeyForManualEntry(string secretKey);
        List<TwoFactorMethod> GetEnabledMethods(string enabledMethodsJson);
        string? MaskPhoneNumber(string? phoneNumber);
        string? MaskEmail(string? email);
        string? GetClientIpAddress();
        string? GetUserAgent();
        string GetDeviceId();
        string GetDeviceName();
    }
}
