using Data.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.EContext
{
    public class TContext : IdentityDbContext<AppUserSignUp>
    {

        public TContext(DbContextOptions<TContext> dbcontext) : base(dbcontext)
        {

        }
    }
}
