using MediatR;
using MyBank.Application.TwoFactor.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBank.Application.TwoFactor.Commands.SendSMS
{
    public class SendSmsCodeCommand : IRequest<SendSmsCodeResponse>
    {
        public string UserId { get; set; }
        public string PhoneNumber { get; set; }
    }
}
