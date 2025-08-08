using Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository
{
    public interface IOTPRepository
    {
        Task<OTP> CreateAsync(OTP entity);
        Task<OTP> DeleteAsync(OTP entity);
        Task<IQueryable<OTP>> GetAllAsync();
        ValueTask<OTP> GetOneAsync(string id);
        Task<OTP> UpdateAsync(OTP entity);
        Task<OTP?> GetLastOTPByUserIdAsync(string appUserId);
        Task<int> SaveChangesAsync();
    }
}
