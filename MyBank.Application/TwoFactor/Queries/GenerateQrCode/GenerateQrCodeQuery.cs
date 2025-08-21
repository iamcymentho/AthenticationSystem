using MediatR;
using MyBank.Application.TwoFactor.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBank.Application.TwoFactor.Queries.GenerateQrCode
{
    public class GenerateQrCodeQuery : IRequest<GenerateQrCodeResponse>
    {
        public string UserId { get; set; }
        public string ApplicationName { get; set; } = "AuthSystem";
    }
}
