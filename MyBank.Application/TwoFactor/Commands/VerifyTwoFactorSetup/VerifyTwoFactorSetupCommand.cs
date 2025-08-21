using MediatR;
using MyBank.Application.TwoFactor.Responses;
using MyBank.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBank.Application.TwoFactor.Commands.VerifyTwoFactor
{
    public class VerifyTwoFactorSetupCommand : IRequest<VerifyTwoFactorSetupResponse>
    {
        public string UserId { get; set; }
        public string VerificationCode { get; set; }
        public TwoFactorMethod Method { get; set; }
    }
}
