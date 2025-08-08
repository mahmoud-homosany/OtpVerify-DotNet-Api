using Services.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Service
{
    public interface IUserService
    {
        Task<bool> RegisterAsync(UserCreateDTO Register);
        Task<bool> SetPasswordAsync(SetPasswordDTO dto);
        Task<LoginResponseDto> LoginAsync(LoginDto Log);
    }
}
