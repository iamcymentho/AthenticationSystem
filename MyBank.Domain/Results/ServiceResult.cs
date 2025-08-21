using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBank.Domain.Results
{
    public class ServiceResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
    }
}
