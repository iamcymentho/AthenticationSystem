using MyBank.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBank.Application.TwoFactor.Responses
{
    public class GetTwoFactorStatusResponse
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
}
