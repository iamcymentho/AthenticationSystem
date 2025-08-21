using MediatR;
using Microsoft.Extensions.Logging;
using MyBank.Application.Interfaces;
using MyBank.Application.TwoFactor.Responses;

namespace MyBank.Application.TwoFactor.Commands.VerifySMS
{
    public class VerifySmsCodeHandler : IRequestHandler<VerifySmsCodeCommand, VerifySmsCodeResponse>
    {
        private readonly ITwoFactorService _twoFactorService;
        private readonly ITokenService _tokenService;
        private readonly ILogger<VerifySmsCodeHandler> _logger;

        public VerifySmsCodeHandler(
            ITwoFactorService twoFactorService,
            ITokenService tokenService,
            ILogger<VerifySmsCodeHandler> logger)
        {
            _twoFactorService = twoFactorService;
            _tokenService = tokenService;
            _logger = logger;
        }

        public async Task<VerifySmsCodeResponse> Handle(VerifySmsCodeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var verificationResult = await _twoFactorService.VerifySmsCodeAsync(request.UserId, request.SmsCode);

                if (!verificationResult.Success)
                {
                    return new VerifySmsCodeResponse
                    {
                        Success = false,
                        Message = verificationResult.Message
                    };
                }

                var tokenResult = await _tokenService.GenerateTokensAsync(request.UserId);

                return new VerifySmsCodeResponse
                {
                    Success = true,
                    Message = "SMS code verified successfully",
                    AccessToken = tokenResult.AccessToken,
                    RefreshToken = tokenResult.RefreshToken,
                    ExpiresAt = tokenResult.ExpiresAt
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error verifying SMS code for user {UserId}", request.UserId);
                return new VerifySmsCodeResponse
                {
                    Success = false,
                    Message = "An error occurred while verifying SMS code"
                };
            }
        }
    }
}
