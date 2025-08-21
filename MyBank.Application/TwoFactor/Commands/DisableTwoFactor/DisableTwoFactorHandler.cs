using MediatR;
using Microsoft.Extensions.Logging;
using MyBank.Application.Interfaces;
using MyBank.Application.TwoFactor.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBank.Application.TwoFactor.Commands.DisableTwoFactor
{
    public class DisableTwoFactorHandler : IRequestHandler<DisableTwoFactorCommand, DisableTwoFactorResponse>
    {
        private readonly ITwoFactorService _twoFactorService;
        private readonly IUserService _userService;
        private readonly ILogger<DisableTwoFactorHandler> _logger;

        public DisableTwoFactorHandler(
            ITwoFactorService twoFactorService,
            IUserService userService,
            ILogger<DisableTwoFactorHandler> logger)
        {
            _twoFactorService = twoFactorService;
            _userService = userService;
            _logger = logger;
        }

        public async Task<DisableTwoFactorResponse> Handle(DisableTwoFactorCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var user = await _userService.GetByIdAsync(request.UserId);
                if (user == null)
                {
                    return new DisableTwoFactorResponse
                    {
                        Success = false,
                        Message = "User not found"
                    };
                }

                var result = await _twoFactorService.DisableTwoFactorAsync(request.UserId, request.VerificationCode);

                return new DisableTwoFactorResponse
                {
                    Success = result.Success,
                    Message = result.Message
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error disabling two factor authentication for user {UserId}", request.UserId);
                return new DisableTwoFactorResponse
                {
                    Success = false,
                    Message = "An error occurred while disabling two factor authentication"
                };
            }
        }
    }
}
