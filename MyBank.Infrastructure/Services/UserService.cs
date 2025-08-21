using MyBank.Application.Interfaces;
using MyBank.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBank.Infrastructure.Services
{
    public class UserService : IUserService
    {
        public Task<User?> GetByEmailAsync(string email)
        {
            throw new NotImplementedException();
        }

        public Task<User?> GetByIdAsync(string userId)
        {
            throw new NotImplementedException();
        }
    }
}
