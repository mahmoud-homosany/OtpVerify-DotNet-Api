using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Dto
{
    public class OTPCreatDto
    {
        public int Id { get; set; }
        public string? Email { get; set; }
        public long OTPCode { get; set; }
        public string AppUserId { get; set; }
        public DateTime? ExpireAt { get; set; } 
        public bool IsUsed {  get; set; } = false;
    }
}
