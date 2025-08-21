using MyBank.Domain.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBank.Application.Interfaces
{
    public interface ISmsService
    {
        Task<ServiceResult> SendSmsAsync(string phoneNumber, string message);
    }
}
