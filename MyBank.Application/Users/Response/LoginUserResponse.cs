using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBank.Application.Users.Response
{
    public record LoginUserResponse(
     Guid UserId,
     string Email,
     string FirstName,
     string LastName,
     string Token
 );
}
