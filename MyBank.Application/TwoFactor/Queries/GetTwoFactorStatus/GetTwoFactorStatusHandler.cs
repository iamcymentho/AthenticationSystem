using MediatR;
using Microsoft.Extensions.Logging;
using MyBank.Application.Interfaces;
using MyBank.Application.TwoFactor.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBank.Application.TwoFactor.Queries.GetTwoFactorStatus
{
    public class GetTwoFactorStatusHandler : IRequestHandler<GetTwoFactorStatusQuery, GetTwoFactorStatusResponse>
    {
        private readonly ITwoFactorService _twoFactorService;
        private readonly IUserService _userService;
        private readonly ILogger<GetTwoFactorStatusHandler> _logger;

        public GetTwoFactorStatusHandler(
            ITwoFactorService twoFactorService,
            IUserService userService,
            ILogger<GetTwoFactorStatusHandler> logger)
        {
            _twoFactorService = twoFactorService;
            _userService = userService;
            _logger = logger;
        }

        public async Task<GetTwoFactorStatusResponse> Handle(GetTwoFactorStatusQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var user = await _userService.GetByIdAsync(request.UserId);
                if (user == null)
                {
                    return new GetTwoFactorStatusResponse
                    {
                        Success = false,
                        Message = "User not found"
                    };
                }

                var result = await _twoFactorService.GetTwoFactorStatusAsync(request.UserId);

                return new GetTwoFactorStatusResponse
                {
                    Success = result.Success,
                    Message = result.Message,
                    IsEnabled = result.IsEnabled,
                    EnabledMethods = result.EnabledMethods,
                    HasBackupCodes = result.HasBackupCodes,
                    RemainingBackupCodes = result.RemainingBackupCodes,
                    MaskedPhoneNumber = result.MaskedPhoneNumber,
                    MaskedEmail = result.MaskedEmail
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting two factor status for user {UserId}", request.UserId);
                return new GetTwoFactorStatusResponse
                {
                    Success = false,
                    Message = "An error occurred while retrieving two factor status"
                };
            }
        }
    }
}

