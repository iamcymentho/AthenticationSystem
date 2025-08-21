using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBank.Domain.Entities
{
    public class User
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Email { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public bool IsActive { get; set; } = true;
        public string Role { get; set; } = "Customer"; // Customer, Baker, Admin
        public string UserName { get; set; } = string.Empty;


        public virtual UserTwoFactor? UserTwoFactor { get; set; }
        public virtual ICollection<TwoFactorCode> TwoFactorCodes { get; set; } = new List<TwoFactorCode>();
        public virtual ICollection<TrustedDevice> TrustedDevices { get; set; } = new List<TrustedDevice>();
        public virtual ICollection<TwoFactorAttempt> TwoFactorAttempts { get; set; } = new List<TwoFactorAttempt>();
    }
}
