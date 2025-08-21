using MediatR;
using MyBank.Application.TwoFactor.Responses;
using MyBank.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBank.Application.TwoFactor.Commands.EnableTwoFactor
{
    public class EnableTwoFactorCommand : IRequest<EnableTwoFactorResponse>
    {
        public string UserId { get; set; } = string.Empty;
        public TwoFactorMethod Method { get; set; } // TOTP, SMS, Email
        public string? PhoneNumber { get; set; } // Required for SMS
        public string? Email { get; set; } // Required for Email
    }
}

