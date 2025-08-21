using MediatR;
using Microsoft.Extensions.Logging;
using MyBank.Application.Interfaces;
using MyBank.Application.TwoFactor.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBank.Application.TwoFactor.Commands.VerifyBackup
{
    public class VerifyBackupCodeHandler : IRequestHandler<VerifyBackupCodeCommand, VerifyBackupCodeResponse>
    {
        private readonly ITwoFactorService _twoFactorService;
        private readonly ITokenService _tokenService;
        private readonly ILogger<VerifyBackupCodeHandler> _logger;

        public VerifyBackupCodeHandler(
            ITwoFactorService twoFactorService,
            ITokenService tokenService,
            ILogger<VerifyBackupCodeHandler> logger)
        {
            _twoFactorService = twoFactorService;
            _tokenService = tokenService;
            _logger = logger;
        }

        public async Task<VerifyBackupCodeResponse> Handle(VerifyBackupCodeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var verificationResult = await _twoFactorService.VerifyBackupCodeAsync(request.UserId, request.BackupCode);

                if (!verificationResult.Success)
                {
                    return new VerifyBackupCodeResponse
                    {
                        Success = false,
                        Message = verificationResult.Message
                    };
                }

                // Generate tokens after successful backup code verification
                var tokenResult = await _tokenService.GenerateTokensAsync(request.UserId);

                return new VerifyBackupCodeResponse
                {
                    Success = true,
                    Message = "Backup code verified successfully",
                    AccessToken = tokenResult.AccessToken,
                    RefreshToken = tokenResult.RefreshToken,
                    ExpiresAt = tokenResult.ExpiresAt
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error verifying backup code for user {UserId}", request.UserId);
                return new VerifyBackupCodeResponse
                {
                    Success = false,
                    Message = "An error occurred while verifying the backup code"
                };
            }
        }
    }

}
