using Data.Models;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Services.Dto;
using AutoMapper;
using System.Security.Claims;
using Microsoft.Extensions.Configuration;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
namespace Services.Service
{
    public class UserService:IUserService
    {
        private readonly UserManager<AppUserSignUp> _UserMagnger;
        private readonly IMapper _Map;
        private readonly IOTPService _IOTSer;
        private readonly IConfiguration _Configuration;
        private readonly IEmailService _mailService;

        public UserService(UserManager<AppUserSignUp> UserMagnger,IMapper Map,IOTPService IOTSer, IConfiguration Configuration,IEmailService mailService)
        {
            _UserMagnger = UserMagnger;
            _Map = Map;
            _IOTSer = IOTSer;
            _Configuration = Configuration;
            _mailService = mailService;
        }

        public async Task<bool> SetPasswordAsync(SetPasswordDTO dto)
        {


            var user = await _UserMagnger.FindByIdAsync(dto.AppUserId.ToString());
            if (user == null)
                return false;

            var hasPassword = await _UserMagnger.HasPasswordAsync(user);
            if (hasPassword)
                return false; 

            var result = await _UserMagnger.AddPasswordAsync(user, dto.NewPassword);
            return result.Succeeded;
        }

        public async Task<bool> RegisterAsync(UserCreateDTO Register)
        {
            var existingUser = await _UserMagnger.FindByEmailAsync(Register.Email);
            if (existingUser != null)
                return false;

            var user = _Map.Map<AppUserSignUp>(Register);

            user.UserName = Register.Email;
            var result = await _UserMagnger.CreateAsync(user);

            if (!result.Succeeded)
                return false;


            OTPCreatDto GenerateOTP = new OTPCreatDto()
            {
                Email = Register.Email,
                AppUserId = user.Id

            };

           var otpData= await _IOTSer.CreateOTPAsync(GenerateOTP);


            SendMail send = new SendMail
            {
                ToMail = Register.Email,
                Subject = "Your OTP Code",
                Body = $"<h3>Your OTP Code is: <strong>{otpData.OTPCode}</strong></h3>" +
       $"<p>This code will expire in 30 minutes. </p>"
            };



          await _mailService.SendEmailAsync(send);


            return result.Succeeded;
        }

        public async Task<LoginResponseDto> LoginAsync(LoginDto log)
        {
            var existUser = await _UserMagnger.FindByEmailAsync(log.Email);

            if (existUser == null || string.IsNullOrWhiteSpace(log.Password))
                return null;

            var isPasswordValid = await _UserMagnger.CheckPasswordAsync(existUser, log.Password);
            if (!isPasswordValid)
                return null;

            // Claims
            var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, existUser.Id),
            new Claim(ClaimTypes.Email, existUser.Email),
            new Claim("CompanyName", existUser.CompanyEnglishName ?? "")
        };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_Configuration["JWT:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // Create token
            var token = new JwtSecurityToken(
                issuer: _Configuration["JWT:Issuer"],
                audience: _Configuration["JWT:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: creds
            );
            var tokenHandler = new JwtSecurityTokenHandler();
            return new LoginResponseDto
            {
                Token = tokenHandler.WriteToken(token),
                CompanyName = existUser.CompanyEnglishName ?? "",
                LogoUrl = existUser.ImagePath
            };
        }
    }
}
