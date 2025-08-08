using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    public class OTP
    {
        public int Id { get; set; }
        public string? Email { get; set; }
        public long OTPCode { get; set; }
        public bool IsUsed { get; set; }
        public DateTime? ExpireAt { get; set; }
        [ForeignKey("AppUser")]
        public string AppUserId { get; set; }    
        public AppUserSignUp AppUser { get; set; }
    }
}
