using MyBank.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBank.Application.TwoFactor.Responses
{
    public class TwoFactorStatusResponse
    {
        public bool IsEnabled { get; set; }
        public List<TwoFactorMethod> EnabledMethods { get; set; } = new List<TwoFactorMethod>();
        public int BackupCodesRemaining { get; set; }
        public DateTime? LastUsed { get; set; }
    }
}
