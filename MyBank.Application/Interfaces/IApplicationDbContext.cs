using Microsoft.EntityFrameworkCore;
using MyBank.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBank.Application.Interfaces
{
    public interface IApplicationDbContext
    {
        DbSet<User> Users { get;  }
        DbSet<UserTwoFactor> UserTwoFactors { get; set; }
        DbSet<TwoFactorCode> TwoFactorCodes { get; set; }
        DbSet<TrustedDevice> TrustedDevices { get; set; }
        DbSet<TwoFactorAttempt> TwoFactorAttempts { get; set; }
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
