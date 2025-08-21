using MediatR;
using MyBank.Application.TwoFactor.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBank.Application.TwoFactor.Commands.DisableTwoFactor
{
    public class DisableTwoFactorCommand : IRequest<DisableTwoFactorResponse>
    {
        public string UserId { get; set; } = string.Empty;
        public string VerificationCode { get; set; }
    }
}
