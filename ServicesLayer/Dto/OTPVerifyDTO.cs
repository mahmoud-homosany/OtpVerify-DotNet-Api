using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Dto
{
    public class OTPVerifyDTO
    {
        public string Email { get; set; }
        public long OTPCode { get; set; }
        public bool IsUsed {  get; set; }
    }
}
