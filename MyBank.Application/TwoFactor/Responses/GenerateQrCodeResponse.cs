using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBank.Application.TwoFactor.Responses
{
    public class GenerateQrCodeResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public string? SecretKey { get; set; }
        public string? QrCodeUri { get; set; }
        public string? ManualEntryKey { get; set; }
    }
}
