using MediatR;
using Microsoft.Extensions.Logging;
using MyBank.Application.Interfaces;
using MyBank.Application.TwoFactor.Responses;

namespace MyBank.Application.TwoFactor.Commands.EnableTwoFactor
{
    public class EnableTwoFactorHandler : IRequestHandler<EnableTwoFactorCommand, EnableTwoFactorResponse>
    {
        private readonly ITwoFactorService _twoFactorService;
        private readonly IUserService _userService;
        private readonly ILogger<EnableTwoFactorHandler> _logger;

        public EnableTwoFactorHandler(
            ITwoFactorService twoFactorService,
            IUserService userService,
            ILogger<EnableTwoFactorHandler> logger)
        {
            _twoFactorService = twoFactorService;
            _userService = userService;
            _logger = logger;
        }

        public async Task<EnableTwoFactorResponse> Handle(EnableTwoFactorCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var user = await _userService.GetByIdAsync(request.UserId);
                if (user == null)
                {
                    return new EnableTwoFactorResponse
                    {
                        Success = false,
                        Message = "User not found"
                    };
                }

                var result = await _twoFactorService.EnableTwoFactorAsync(request.UserId, request.Method, request.PhoneNumber, request.Email);

                return new EnableTwoFactorResponse
                {
                    Success = result.Success,
                    Message = result.Message,
                    SecretKey = result.SecretKey,
                    QrCodeUri = result.QrCodeUri,
                    BackupCodes = result.BackupCodes
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error enabling two factor authentication for user {UserId}", request.UserId);
                return new EnableTwoFactorResponse
                {
                    Success = false,
                    Message = "An error occurred while enabling two factor authentication"
                };
            }
        }
    }
}
