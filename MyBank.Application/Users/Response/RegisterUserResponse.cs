using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBank.Application.Users.Response
{
    public record RegisterUserResponse(
    Guid UserId,
    string Email,
    string FirstName,
    string LastName,
    string Token
);
}
