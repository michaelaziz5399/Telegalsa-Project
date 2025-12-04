using DAL.Data.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Data.Context
{
    public class ApplicationDbContext:IdentityDbContext<User>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> option):base(option){ }

        public DbSet<Payement> payements => Set<Payement>();
        public DbSet<Schedule> schedules => Set<Schedule>();
        public DbSet<ScheduleUser> ScheduleUser => Set<ScheduleUser>();
        protected override void OnModelCreating(ModelBuilder builder)
        {

            builder.Entity<Payement>()
                .HasKey(Pkay => new { Pkay.Id, Pkay.userId });

            builder.Entity<ScheduleUser>()
                .HasKey(Pkay => new { Pkay.UserId, Pkay.ScheduleId,Pkay.PDFs });

            base.OnModelCreating(builder);

            builder.Entity<User>().ToTable("Users");
        }
    }
}
