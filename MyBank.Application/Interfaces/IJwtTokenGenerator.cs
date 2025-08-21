using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBank.Application.Interfaces
{
    public interface IJwtTokenGenerator
    {
        String GenerateJwtToken(Guid userId, string email, string role);
    }
}
