using MediatR;
using Microsoft.Extensions.Logging;
using MyBank.Application.Interfaces;
using MyBank.Application.TwoFactor.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBank.Application.TwoFactor.Commands.SendEmail
{
    public class SendEmailCodeHandler : IRequestHandler<SendEmailCodeCommand, SendEmailCodeResponse>
    {
        private readonly ITwoFactorService _twoFactorService;
        private readonly ILogger<SendEmailCodeHandler> _logger;

        public SendEmailCodeHandler(
            ITwoFactorService twoFactorService,
            ILogger<SendEmailCodeHandler> logger)
        {
            _twoFactorService = twoFactorService;
            _logger = logger;
        }

        public async Task<SendEmailCodeResponse> Handle(SendEmailCodeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _twoFactorService.SendEmailCodeAsync(request.UserId, request.Email);

                return new SendEmailCodeResponse
                {
                    Success = result.Success,
                    Message = result.Message,
                    ExpiresAt = result.ExpiresAt
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending email code for user {UserId}", request.UserId);
                return new SendEmailCodeResponse
                {
                    Success = false,
                    Message = "An error occurred while sending email code"
                };
            }
        }
    }

}
