using MediatR;
using Microsoft.Extensions.Logging;
using MyBank.Application.Interfaces;
using MyBank.Application.TwoFactor.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBank.Application.TwoFactor.Commands.RegenerateBackup
{
    public class RegenerateBackupCodesHandler : IRequestHandler<RegenerateBackupCodesCommand, RegenerateBackupCodesResponse>
    {
        private readonly ITwoFactorService _twoFactorService;
        private readonly ILogger<RegenerateBackupCodesHandler> _logger;

        public RegenerateBackupCodesHandler(
            ITwoFactorService twoFactorService,
            ILogger<RegenerateBackupCodesHandler> logger)
        {
            _twoFactorService = twoFactorService;
            _logger = logger;
        }

        public async Task<RegenerateBackupCodesResponse> Handle(RegenerateBackupCodesCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _twoFactorService.RegenerateBackupCodesAsync(request.UserId, request.VerificationCode);

                return new RegenerateBackupCodesResponse
                {
                    Success = result.Success,
                    Message = result.Message,
                    BackupCodes = result.BackupCodes
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error regenerating backup codes for user {UserId}", request.UserId);
                return new RegenerateBackupCodesResponse
                {
                    Success = false,
                    Message = "An error occurred while regenerating backup codes"
                };
            }
        }
    }
}
