using MyBank.Domain.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBank.Application.Interfaces
{
    public interface IEmailService
    {
        Task<ServiceResult> SendEmailAsync(string email, string subject, string body);
    }
}
