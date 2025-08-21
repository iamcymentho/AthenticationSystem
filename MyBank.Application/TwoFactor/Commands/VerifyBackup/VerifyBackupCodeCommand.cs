using MediatR;
using MyBank.Application.TwoFactor.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBank.Application.TwoFactor.Commands.VerifyBackup
{
    public class VerifyBackupCodeCommand : IRequest<VerifyBackupCodeResponse>
    {
        public string UserId { get; set; }
        public string BackupCode { get; set; }
    }
}
