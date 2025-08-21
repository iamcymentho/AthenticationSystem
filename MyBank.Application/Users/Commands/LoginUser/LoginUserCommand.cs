using MediatR;
using MyBank.Application.Users.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBank.Application.Users.Commands.LoginUser
{
    public record LoginUserCommand(
        string Email,
        string Password
        ) : IRequest<LoginUserResponse>;
    
}
