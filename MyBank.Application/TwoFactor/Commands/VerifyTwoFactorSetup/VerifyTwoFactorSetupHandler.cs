using MediatR;
using Microsoft.Extensions.Logging;
using MyBank.Application.Interfaces;
using MyBank.Application.TwoFactor.Commands.VerifyTwoFactor;
using MyBank.Application.TwoFactor.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBank.Application.TwoFactor.Commands.VerifyTwoFactorSetup
{
    public class VerifyTwoFactorSetupHandler : IRequestHandler<VerifyTwoFactorSetupCommand, VerifyTwoFactorSetupResponse>
    {
        private readonly ITwoFactorService _twoFactorService;
        private readonly ILogger<VerifyTwoFactorSetupHandler> _logger;

        public VerifyTwoFactorSetupHandler(
            ITwoFactorService twoFactorService,
            ILogger<VerifyTwoFactorSetupHandler> logger)
        {
            _twoFactorService = twoFactorService;
            _logger = logger;
        }

        public async Task<VerifyTwoFactorSetupResponse> Handle(VerifyTwoFactorSetupCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _twoFactorService.VerifySetupAsync(request.UserId, request.VerificationCode, request.Method);

                return new VerifyTwoFactorSetupResponse
                {
                    Success = result.Success,
                    Message = result.Message,
                    BackupCodes = result.BackupCodes
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error verifying two factor setup for user {UserId}", request.UserId);
                return new VerifyTwoFactorSetupResponse
                {
                    Success = false,
                    Message = "An error occurred while verifying setup"
                };
            }
        }
    }
}
