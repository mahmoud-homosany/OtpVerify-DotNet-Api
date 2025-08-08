using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Data.EContext;
using Data.Models;
using Microsoft.EntityFrameworkCore;
using static System.Net.WebRequestMethods;
namespace Repository
{
    public class OTPReposatiry: IOTPRepository
    {
        private readonly TContext _Context;
        private readonly DbSet<OTP> dbSet;
        public OTPReposatiry(TContext context)
        {
            _Context = context;
            dbSet = context.Set<OTP>();
        }
        public async Task<OTP> CreateAsync(OTP Entity)
        {
            return (await dbSet.AddAsync(Entity)).Entity;
        }

        public async Task<OTP> DeleteAsync(OTP Entity)
        {
            return await Task.FromResult(_Context.Remove(Entity).Entity);
        }

        public async Task<IQueryable<OTP>> GetAllAsync()
        {
            return await Task.FromResult(dbSet);
        }

        public async ValueTask<OTP> GetOneAsync(string Id)
        {
            return await dbSet.FirstOrDefaultAsync(p => p.AppUserId == Id);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _Context.SaveChangesAsync();
        }

        public async Task<OTP> UpdateAsync(OTP Entity)
        {
            return await Task.FromResult(dbSet.Update(Entity).Entity);
        }
        public async Task<OTP?> GetLastOTPByUserIdAsync(string appUserId)
        {
            return await dbSet
                .Where(x => x.Email == appUserId)
                .OrderByDescending(x => x.Email) 
                .FirstOrDefaultAsync();
        }
    }
}
