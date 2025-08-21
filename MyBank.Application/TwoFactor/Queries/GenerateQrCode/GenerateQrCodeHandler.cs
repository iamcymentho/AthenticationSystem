using MediatR;
using Microsoft.Extensions.Logging;
using MyBank.Application.Interfaces;
using MyBank.Application.TwoFactor.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBank.Application.TwoFactor.Queries.GenerateQrCode
{
    public class GenerateQrCodeHandler : IRequestHandler<GenerateQrCodeQuery, GenerateQrCodeResponse>
    {
        private readonly ITwoFactorService _twoFactorService;
        private readonly IUserService _userService;
        private readonly ILogger<GenerateQrCodeHandler> _logger;

        public GenerateQrCodeHandler(
            ITwoFactorService twoFactorService,
            IUserService userService,
            ILogger<GenerateQrCodeHandler> logger)
        {
            _twoFactorService = twoFactorService;
            _userService = userService;
            _logger = logger;
        }

        public async Task<GenerateQrCodeResponse> Handle(GenerateQrCodeQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var user = await _userService.GetByIdAsync(request.UserId);
                if (user == null)
                {
                    return new GenerateQrCodeResponse
                    {
                        Success = false,
                        Message = "User not found"
                    };
                }

                var result = await _twoFactorService.GenerateQrCodeAsync(request.UserId, user.Email, request.ApplicationName);

                return new GenerateQrCodeResponse
                {
                    Success = result.Success,
                    Message = result.Message,
                    SecretKey = result.SecretKey,
                    QrCodeUri = result.QrCodeUri,
                    ManualEntryKey = result.ManualEntryKey
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating QR code for user {UserId}", request.UserId);
                return new GenerateQrCodeResponse
                {
                    Success = false,
                    Message = "An error occurred while generating QR code"
                };
            }
        }
    }

}
