using MyBank.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBank.Domain.Results
{
    public class TwoFactorServiceResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public string? SecretKey { get; set; }
        public string? QrCodeUri { get; set; }
        public string? ManualEntryKey { get; set; }
        public List<string>? BackupCodes { get; set; }
        public DateTime ExpiresAt { get; set; }
        public int RemainingCodes { get; set; }
    }

    public class TwoFactorStatusResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public bool IsEnabled { get; set; }
        public List<TwoFactorMethod> EnabledMethods { get; set; } = new();
        public bool HasBackupCodes { get; set; }
        public int RemainingBackupCodes { get; set; }
        public string? MaskedPhoneNumber { get; set; }
        public string? MaskedEmail { get; set; }
    }

    public class TokenResult
    {
        public string AccessToken { get; set; }
        public string RefreshToken { get; set; }
        public DateTime ExpiresAt { get; set; }
    }
}
