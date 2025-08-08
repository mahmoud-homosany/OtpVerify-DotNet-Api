using AutoMapper;
using Data.Models;
using Services.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Mapper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            
            CreateMap<OTP, OTPCreatDto>().ReverseMap();
            CreateMap<OTP, OTPVerifyDTO>().ReverseMap();
            CreateMap<OTP, OTPGetDTO>().ReverseMap();

            CreateMap<UserCreateDTO, AppUserSignUp>()
                .ForMember(dest => dest.PasswordHash, opt => opt.Ignore());

            CreateMap<AppUserSignUp, UserCreateDTO>()
             .ForMember(dest => dest.Password, opt => opt.Ignore());


        }
    }
}
