using MediatR;
using MyBank.Application.TwoFactor.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBank.Application.TwoFactor.Commands.VerifyEmail
{
    public class VerifyEmailCodeCommand : IRequest<VerifyEmailCodeResponse>
    {
        public string UserId { get; set; }
        public string EmailCode { get; set; }
    }
}
