using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    public class AppUserSignUp : IdentityUser
    {
        [Required]
        [MinLength(2)]
        public string CompanyArabicName { get; set; }
        [Required]
        [MinLength(2)]
        public string CompanyEnglishName { get; set; }
        public string? WebsiteUrl { get; set; }
        public string? ImagePath { get; set; }
        public ICollection<OTP> OtpCodes { get; set; }
    }
}
