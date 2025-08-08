using Services.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Service
{
    public interface IOTPService
    {
       public Task<OTPCreatDto> CreateOTPAsync(OTPCreatDto dto);
       public Task<bool> VerifyOTPAsync(OTPVerifyDTO dto);
    }
}
