using MediatR;
using Microsoft.Extensions.Logging;
using MyBank.Application.Interfaces;
using MyBank.Application.TwoFactor.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBank.Application.TwoFactor.Commands.VerifyEmail
{
    public class VerifyEmailCodeHandler : IRequestHandler<VerifyEmailCodeCommand, VerifyEmailCodeResponse>
    {
        private readonly ITwoFactorService _twoFactorService;
        private readonly ITokenService _tokenService;
        private readonly ILogger<VerifyEmailCodeHandler> _logger;

        public VerifyEmailCodeHandler(
            ITwoFactorService twoFactorService,
            ITokenService tokenService,
            ILogger<VerifyEmailCodeHandler> logger)
        {
            _twoFactorService = twoFactorService;
            _tokenService = tokenService;
            _logger = logger;
        }

        public async Task<VerifyEmailCodeResponse> Handle(VerifyEmailCodeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var verificationResult = await _twoFactorService.VerifyEmailCodeAsync(request.UserId, request.EmailCode);

                if (!verificationResult.Success)
                {
                    return new VerifyEmailCodeResponse
                    {
                        Success = false,
                        Message = verificationResult.Message
                    };
                }

                var tokenResult = await _tokenService.GenerateTokensAsync(request.UserId);

                return new VerifyEmailCodeResponse
                {
                    Success = true,
                    Message = "Email code verified successfully",
                    AccessToken = tokenResult.AccessToken,
                    RefreshToken = tokenResult.RefreshToken,
                    ExpiresAt = tokenResult.ExpiresAt
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error verifying email code for user {UserId}", request.UserId);
                return new VerifyEmailCodeResponse
                {
                    Success = false,
                    Message = "An error occurred while verifying email code"
                };
            }
        }

    }

}
