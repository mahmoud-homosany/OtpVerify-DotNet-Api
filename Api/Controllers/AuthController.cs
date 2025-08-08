using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Services.Dto;
using Services.Service;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _UserService;
        private readonly IWebHostEnvironment _env;

        public AuthController(IUserService UserService, IWebHostEnvironment env)
        {
            _UserService = UserService;
            _env = env;
        }

        [HttpPost("register")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Register([FromForm] UserCreateDTO registerDto)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    string? imagePath = null;
                    if (registerDto.ImageFile != null && registerDto.ImageFile.Length > 0)
                    {
                        var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads");
                        if (!Directory.Exists(uploadsFolder))
                            Directory.CreateDirectory(uploadsFolder);

                        var fileName = Guid.NewGuid().ToString() + Path.GetExtension(registerDto.ImageFile.FileName);
                        var filePath = Path.Combine(uploadsFolder, fileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await registerDto.ImageFile.CopyToAsync(stream);
                        }

                        imagePath = $"/uploads/{fileName}";
                    }

                    registerDto.ImagePath = imagePath;
                    var result = await _UserService.RegisterAsync(registerDto);
                    if (!result)
                        return BadRequest("Username already exists");

                    return Ok(new { message = "User registered successfully", imagePath = imagePath, companyName = registerDto.CompanyEnglishName });
                }
                return BadRequest(ModelState);


            }catch (Exception ex)
            {
              return BadRequest(ModelState);
            }
        }


        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto LoginDto)
        {
            try
            {
                if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var loginResult = await _UserService.LoginAsync(LoginDto);
            if (loginResult == null)
                return Unauthorized(new { message = "Invalid username or password" });

                return Ok(new
                {
                    token = loginResult.Token,
                    logoUrl = loginResult.LogoUrl,
                    companyName = loginResult.CompanyName
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("set-password")]
        public async Task<IActionResult> SetPassword([FromBody] SetPasswordDTO SetPass)
        {
            var result = await _UserService.SetPasswordAsync(SetPass);
            if (!result)
                return BadRequest("Invalid or expired OTP");

            return Ok(new {Message ="Password set successfully"});

        }




    }
}
