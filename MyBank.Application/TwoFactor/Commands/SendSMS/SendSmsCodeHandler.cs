using MediatR;
using Microsoft.Extensions.Logging;
using MyBank.Application.Interfaces;
using MyBank.Application.TwoFactor.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBank.Application.TwoFactor.Commands.SendSMS
{
    public class SendSmsCodeHandler : IRequestHandler<SendSmsCodeCommand, SendSmsCodeResponse>
    {
        private readonly ITwoFactorService _twoFactorService;
        private readonly ILogger<SendSmsCodeHandler> _logger;

        public SendSmsCodeHandler(
            ITwoFactorService twoFactorService,
            ILogger<SendSmsCodeHandler> logger)
        {
            _twoFactorService = twoFactorService;
            _logger = logger;
        }

        public async Task<SendSmsCodeResponse> Handle(SendSmsCodeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _twoFactorService.SendSmsCodeAsync(request.UserId, request.PhoneNumber);

                return new SendSmsCodeResponse
                {
                    Success = result.Success,
                    Message = result.Message,
                    ExpiresAt = result.ExpiresAt
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending SMS code for user {UserId}", request.UserId);
                return new SendSmsCodeResponse
                {
                    Success = false,
                    Message = "An error occurred while sending SMS code"
                };
            }
        }
    }

}
