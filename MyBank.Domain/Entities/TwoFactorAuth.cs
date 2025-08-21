using MyBank.Domain.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBank.Domain.Entities
{
    public class UserTwoFactor
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; }

        public bool IsEnabled { get; set; }

        // TOTP Secret Key (Base32 encoded)
        public string? SecretKey { get; set; }

        // Phone number for SMS 2FA
        public string? PhoneNumber { get; set; }

        // Email for email-based 2FA
        public string? Email { get; set; }

        // Enabled methods (can be multiple)
        public string EnabledMethods { get; set; } = string.Empty; // JSON array of TwoFactorMethod

        // Backup codes (encrypted JSON array)
        public string? BackupCodes { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        // Navigation property
        public virtual User User { get; set; }
    }

    public class TwoFactorCode
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; }

        [Required]
        public string Code { get; set; }

        public TwoFactorCodeType CodeType { get; set; }

        public bool IsUsed { get; set; }

        public DateTime ExpiresAt { get; set; }

        public DateTime CreatedAt { get; set; }

        // For tracking attempts
        public int AttemptCount { get; set; } = 0;

        // For rate limiting
        public string? IpAddress { get; set; }

        // Navigation property
        public virtual User User { get; set; }
    }

    public class TrustedDevice
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; }

        [Required]
        public string DeviceId { get; set; }

        public string DeviceName { get; set; }

        public string? UserAgent { get; set; }

        public string? IpAddress { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime ExpiresAt { get; set; }

        public DateTime? LastUsedAt { get; set; }

        public bool IsActive { get; set; } = true;

        // Navigation property
        public virtual User User { get; set; }
    }

    public class TwoFactorAttempt
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; }

        public TwoFactorMethod Method { get; set; }

        public bool IsSuccessful { get; set; }

        public string? IpAddress { get; set; }

        public string? UserAgent { get; set; }

        public DateTime AttemptedAt { get; set; }

        public string? FailureReason { get; set; }

        // Navigation property
        public virtual User User { get; set; }
    }
}
