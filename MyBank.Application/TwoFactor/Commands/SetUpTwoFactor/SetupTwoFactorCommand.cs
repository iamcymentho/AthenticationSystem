//using MediatR;
//using MyBank.Application.TwoFactor.Responses;
//using MyBank.Domain.Enum;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace MyBank.Application.TwoFactor.Commands.SetUpTwoFactor
//{
//    public class SetupTwoFactorCommand : IRequest<ApiResponse<SetupTwoFactorResponse>>
//    {
//        public string UserId { get; set; } = string.Empty;
//        public TwoFactorMethodType Method { get; set; }
//        public string PhoneNumber { get; set; } = string.Empty;
//        public string Email { get; set; } = string.Empty;
//    }

//}
