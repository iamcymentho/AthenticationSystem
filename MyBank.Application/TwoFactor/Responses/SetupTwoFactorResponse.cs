using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBank.Application.TwoFactor.Responses
{
    public class SetupTwoFactorResponse
    {
        public string? QrCodeUri { get; set; } // For Authenticator App
        public string? SecretKey { get; set; } // For manual entry
        public bool IsSetupComplete { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
