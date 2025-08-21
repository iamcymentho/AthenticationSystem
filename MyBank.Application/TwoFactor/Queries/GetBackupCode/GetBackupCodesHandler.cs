using MediatR;
using Microsoft.Extensions.Logging;
using MyBank.Application.Interfaces;
using MyBank.Application.TwoFactor.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBank.Application.TwoFactor.Queries.GetBackupCode
{
    public class GetBackupCodesHandler : IRequestHandler<GetBackupCodesQuery, GetBackupCodesResponse>
    {
        private readonly ITwoFactorService _twoFactorService;
        private readonly IUserService _userService;
        private readonly ILogger<GetBackupCodesHandler> _logger;

        public GetBackupCodesHandler(
            ITwoFactorService twoFactorService,
            IUserService userService,
            ILogger<GetBackupCodesHandler> logger)
        {
            _twoFactorService = twoFactorService;
            _userService = userService;
            _logger = logger;
        }

        public async Task<GetBackupCodesResponse> Handle(GetBackupCodesQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var user = await _userService.GetByIdAsync(request.UserId);
                if (user == null)
                {
                    return new GetBackupCodesResponse
                    {
                        Success = false,
                        Message = "User not found"
                    };
                }

                var result = await _twoFactorService.GetBackupCodesAsync(request.UserId);

                return new GetBackupCodesResponse
                {
                    Success = result.Success,
                    Message = result.Message,
                    BackupCodes = result.BackupCodes,
                    RemainingCodes = result.RemainingCodes
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting backup codes for user {UserId}", request.UserId);
                return new GetBackupCodesResponse
                {
                    Success = false,
                    Message = "An error occurred while retrieving backup codes"
                };
            }
        }
    }
}
