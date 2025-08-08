using AutoMapper;
using Data.Models;
using Repository;
using Services.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Service
{
    public class OTPService:IOTPService
    {
        private readonly IMapper _mapper;
        private readonly IOTPRepository _IOTPRepo;

        public OTPService(IMapper mapper, IOTPRepository IOTPRepo)
        {
            _mapper = mapper;
            _IOTPRepo = IOTPRepo;
        }

        public async Task<OTPCreatDto> CreateOTPAsync(OTPCreatDto dto)
        {
            try
            {
                var exist = await _IOTPRepo.GetOneAsync(dto.AppUserId);
                var now = DateTime.UtcNow;

                var otpCode = Random.Shared.Next(10000, 99999);
                dto.OTPCode = otpCode;
                dto.ExpireAt = now.AddMinutes(30);

                var otpEntity = _mapper.Map<OTP>(dto);

                if (exist == null || (exist.IsUsed == false && exist.ExpireAt < now))
                {
                   
                    await _IOTPRepo.CreateAsync(otpEntity);
                    await _IOTPRepo.SaveChangesAsync();
                    return _mapper.Map<OTPCreatDto>(otpEntity);
                }
                else if (exist.IsUsed == false && exist.ExpireAt >= now)
                {
                    return _mapper.Map<OTPCreatDto>(exist);
                }
                else
                {
                    await _IOTPRepo.CreateAsync(otpEntity);
                    await _IOTPRepo.SaveChangesAsync();
                    return _mapper.Map<OTPCreatDto>(otpEntity);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error creating OTP", ex);
            }


        }

        public async Task<bool> VerifyOTPAsync(OTPVerifyDTO dto)
        {
            {
                try
                {
                    var otpEntity = await _IOTPRepo.GetLastOTPByUserIdAsync(dto.Email);

                    if (otpEntity == null)
                        return false;

                    if (otpEntity.OTPCode != dto.OTPCode)
                        return false;

                    if (otpEntity.ExpireAt < DateTime.UtcNow)
                        return false;

                    otpEntity.IsUsed = true;
                    await _IOTPRepo.UpdateAsync(otpEntity);
                    await _IOTPRepo.SaveChangesAsync();

                    return true;
                }
                catch (Exception ex)
                {
                    throw new Exception("Error verifying OTP", ex);
                }
            }
        }

       
    }
}
