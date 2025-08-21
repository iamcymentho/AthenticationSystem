using MediatR;
using MyBank.Application.TwoFactor.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBank.Application.TwoFactor.Queries.GetBackupCode
{
    public class GetBackupCodesQuery : IRequest<GetBackupCodesResponse>
    {
        public string UserId { get; set; }
    }
}
