using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyBank.Application.TwoFactor.Commands.DisableTwoFactor;
using MyBank.Application.TwoFactor.Commands.EnableTwoFactor;
using MyBank.Application.TwoFactor.Commands.RegenerateBackup;
using MyBank.Application.TwoFactor.Commands.SendEmail;
using MyBank.Application.TwoFactor.Commands.SendSMS;
using MyBank.Application.TwoFactor.Commands.VerifyBackup;
using MyBank.Application.TwoFactor.Commands.VerifyEmail;
using MyBank.Application.TwoFactor.Commands.VerifySMS;
using MyBank.Application.TwoFactor.Commands.VerifyTwoFactor;
using MyBank.Application.TwoFactor.Queries;
using MyBank.Application.TwoFactor.Queries.GenerateQrCode;
using MyBank.Application.TwoFactor.Queries.GetBackupCode;

namespace MyBank.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TwoFactorAuthController : ControllerBase
    {
        private readonly IMediator _mediator;

        public TwoFactorAuthController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("enable")]
        [Authorize]
        public async Task<IActionResult> EnableTwoFactor([FromBody] EnableTwoFactorCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpPost("disable")]
        [Authorize]
        public async Task<IActionResult> DisableTwoFactor([FromBody] DisableTwoFactorCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpPost("generate-qr")]
        [Authorize]
        public async Task<IActionResult> GenerateQrCode([FromBody] GenerateQrCodeQuery query)
        {
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpPost("verify-setup")]
        [Authorize]
        public async Task<IActionResult> VerifySetup([FromBody] VerifyTwoFactorSetupCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        //[HttpPost("verify")]
        //public async Task<IActionResult> VerifyTwoFactor([FromBody] VerifyTwoFactorCommand command)
        //{
        //    var result = await _mediator.Send(command);
        //    return Ok(result);
        //}

        [HttpGet("backup-codes")]
        [Authorize]
        public async Task<IActionResult> GetBackupCodes([FromQuery] GetBackupCodesQuery query)
        {
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpPost("regenerate-backup-codes")]
        [Authorize]
        public async Task<IActionResult> RegenerateBackupCodes([FromBody] RegenerateBackupCodesCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpPost("verify-backup-code")]
        public async Task<IActionResult> VerifyBackupCode([FromBody] VerifyBackupCodeCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpGet("status")]
        [Authorize]
        public async Task<IActionResult> GetTwoFactorStatus([FromQuery] GetTwoFactorStatusQuery query)
        {
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpPost("send-sms")]
        public async Task<IActionResult> SendSmsCode([FromBody] SendSmsCodeCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpPost("verify-sms")]
        public async Task<IActionResult> VerifySmsCode([FromBody] VerifySmsCodeCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpPost("send-email")]
        public async Task<IActionResult> SendEmailCode([FromBody] SendEmailCodeCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpPost("verify-email")]
        public async Task<IActionResult> VerifyEmailCode([FromBody] VerifyEmailCodeCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }
    }
}
