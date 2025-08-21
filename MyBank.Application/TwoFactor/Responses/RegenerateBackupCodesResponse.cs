using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBank.Application.TwoFactor.Responses
{
    public class RegenerateBackupCodesResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public List<string>? BackupCodes { get; set; }
    }
}

