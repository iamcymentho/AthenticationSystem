using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBank.Domain.Enum
{
    public enum TwoFactorMethod
    {
        TOTP = 1,       // Time-based One-Time Password (Authenticator apps)
        SMS = 2,        // SMS-based verification
        Email = 3       // Email-based verification
    }
}
