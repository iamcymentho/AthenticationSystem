using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBank.Application.TwoFactor.Responses
{
    public class EnableTwoFactorResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? SecretKey { get; set; } // For TOTP
        public string? QrCodeUri { get; set; } // For TOTP
        public List<string>? BackupCodes { get; set; }
    }
}
