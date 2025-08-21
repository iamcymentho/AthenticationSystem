using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBank.Domain.Enum
{
    public enum TwoFactorStatus
    {
        Disabled = 0,
        PendingVerification = 1,
        Enabled = 2,
        Suspended = 3
    }
}
