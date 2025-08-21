using MediatR;
using MyBank.Application.TwoFactor.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBank.Application.TwoFactor.Queries
{
    public class GetTwoFactorStatusQuery : IRequest<GetTwoFactorStatusResponse>
    {
        public string UserId { get; set; } = string.Empty;
    }
}
