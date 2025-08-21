using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBank.Domain.Settings
{
    public class TwoFactorSettings
    {
        public string ApplicationName { get; set; } = "AuthSystem";
        public int TrustedDeviceExpiryDays { get; set; } = 30;
        public int MaxAttemptsPerHour { get; set; } = 5;
        public int CodeExpiryMinutes { get; set; } = 10;
    }
}
