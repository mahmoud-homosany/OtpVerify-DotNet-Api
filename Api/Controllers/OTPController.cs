using Data.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Services.Dto;
using Services.Service;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OTPController : ControllerBase
    {
        private readonly IOTPService _OtpService;
        private readonly UserManager<AppUserSignUp> _userManager;

        public OTPController(IOTPService OtpService, UserManager<AppUserSignUp> userManager)
        {
            _OtpService = OtpService;
            _userManager = userManager;
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateOTP(OTPCreatDto result)
        {
            try
            {
                if (ModelState.IsValid)
                {
                var Create = await _OtpService.CreateOTPAsync(result);
                    if (Create == null)
                        return BadRequest(ModelState);

                    return Ok("Generated Sucsufully");

                }
                return BadRequest(ModelState);
            }
            catch (Exception ex)
            {
                return BadRequest(ModelState);
            }


        }

        [HttpPost("verify")]
        public async Task<IActionResult> VerifyOTP([FromBody] OTPVerifyDTO dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var isValid = await _OtpService.VerifyOTPAsync(dto);

                if (!isValid)
                    return BadRequest("Invalid or expired OTP.");

                var user = await _userManager.FindByEmailAsync(dto.Email);
                if (user == null)
                    return NotFound("User not found");

                return Ok(new { userId = user.Id });
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An error occurred while verifying the OTP.");
            }
        }


    }
}
