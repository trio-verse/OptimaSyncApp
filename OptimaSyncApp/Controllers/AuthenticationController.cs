using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using OptimaSyncApp.Core.Services;
using OptimaSyncApp.Dtos.Authentication;
using OptimaSyncApp.Entityframework.Authentication;
using OptimaSyncApp.Entityframework.Services;
using OptimaSyncApp.Services;

namespace OptimaSyncApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticationController : ControllerBase
    {
        private readonly UserManager<OptimaUser> _userManager;
        private readonly ITokenService _tokenService;
        private readonly IEmailService _emailService;
        private readonly IOtpService _otpService;

        public AuthenticationController(UserManager<OptimaUser> userManager, ITokenService tokenService, IEmailService emailService, IOtpService otpService)
        {
            _userManager = userManager;
            _tokenService = tokenService;
            _emailService = emailService;
            _otpService = otpService;
        }

        [HttpPost("request-otp")]
        public async Task<IActionResult> RequestOtp([FromBody] EmailRequest dto, CancellationToken ct)
        {
            var email = dto.Email.Trim().ToLowerInvariant();
            var otpEntry = await _otpService.GenerateAsync(email, ct);

            await _emailService.SendEmailAsync(
                email,
                "Your Verification Code",
                $"<p>Your code is: <strong>{otpEntry.Code}</strong></p>");

            return Ok(new { Message = "Email sent successfully" });
        }

        [HttpPost("verify-otp")]
        public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpRequest dto, CancellationToken ct)
        {
            var email = dto.Email.Trim().ToLowerInvariant();
            var isValid = await _otpService.VerifyAsync(email, dto.Otp, ct);

            if (!isValid)
                return Unauthorized(new { Message = "Invalid or expired OTP" });

            var user = await _userManager.FindByEmailAsync(email);
            if (user is null)
            {
                user = new OptimaUser
                {
                    Email = email,
                    UserName = email,
                    EmailConfirmed = true,
                    CreatedAt = DateTime.UtcNow,
                    LastLoginAt = DateTime.UtcNow
                };

                var createResult = await _userManager.CreateAsync(user);
                if (!createResult.Succeeded)
                    return BadRequest(createResult.Errors);

                if (await _userManager.IsInRoleAsync(user, "User") is false)
                    await _userManager.AddToRoleAsync(user, "User");
            }
            else
            {
                user.LastLoginAt = DateTime.UtcNow;
                if (!user.EmailConfirmed)
                    user.EmailConfirmed = true;

                await _userManager.UpdateAsync(user);
            }

            var roles = await _userManager.GetRolesAsync(user);
            var tokenResult = _tokenService.GenerateToken(user, roles);

            Response.Cookies.Append("auth", tokenResult.Token, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
                Expires = tokenResult.ExpiresAt,
                Path = "/"
            });

            return Ok(tokenResult);
        }

        [Authorize]
        [HttpPost("logout")]
        public IActionResult Logout()
        {
            Response.Cookies.Delete("auth", new CookieOptions
            {
                Path = "/",
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None
            });

            return Ok(new { Message = "Logged out successfully" });
        }
    }
}
