using MyBank.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBank.Infrastructure.Services
{
    public class TokenService : ITokenService
    {
        public Task<TokenResult> GenerateTokensAsync(string userId)
        {
            throw new NotImplementedException();
        }
    }
}
