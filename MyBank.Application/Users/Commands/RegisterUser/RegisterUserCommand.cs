using MediatR;
using MyBank.Application.Users.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace MyBank.Application.Users.Commands.RegisterUser
{
    public record RegisterUserCommand(string Email,
                                      string FirstName,
                                      string LastName,
                                      string Password,
                                      string ConfirmPassword) : IRequest<RegisterUserResponse>;
    
}
