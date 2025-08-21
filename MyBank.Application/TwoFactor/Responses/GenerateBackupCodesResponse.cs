using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBank.Application.TwoFactor.Responses
{
    public class GenerateBackupCodesResponse
    {
        public List<string> BackupCodes { get; set; } = new List<string>();
    }
}
