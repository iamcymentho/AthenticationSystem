using Microsoft.AspNetCore.Identity;
using MyBank.Application.Interfaces;

namespace MyBank.Infrastructure.Authentication
{
    public class PasswordHashNode : IPasswordHashNode
    {
        private readonly IPasswordHasher<object> _passwordHasher;

        public PasswordHashNode()
        {
            _passwordHasher = new PasswordHasher<object>();
        }

        public string HashPassword(string password)
        {
           return _passwordHasher.HashPassword(new object(), password);
        }

        public bool VerifyPassword(string password, string hashedPassword)
        {
            var result = _passwordHasher.VerifyHashedPassword(new object(), password, hashedPassword);
            return result == PasswordVerificationResult.Success ||
               result == PasswordVerificationResult.SuccessRehashNeeded;
        }
    }
}
