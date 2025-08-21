using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBank.Domain.Enum
{
    public enum TwoFactorCodeType
    {
        TOTP = 1,
        SMS = 2,
        Email = 3,
        BackupCode = 4
    }
}
