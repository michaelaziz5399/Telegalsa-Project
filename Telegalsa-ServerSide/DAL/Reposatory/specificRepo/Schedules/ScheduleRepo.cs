using DAL.Data.Context;
using DAL.Data.Models;
using DAL.Reposatory.GenericRepo;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Reposatory.specificRepo.Schedules
{
    public class ScheduleRepo: GenericRepo<Schedule>, IScheduleRepo
    {
        private readonly ApplicationDbContext db;

        public ScheduleRepo(ApplicationDbContext _db):base(_db)
        {
            db = _db;
        }
        public Schedule AddScheduleUser(string Email, Schedule entity)
        {
            var entitySch = db.schedules.Include(s => s.ScheduleUser).FirstOrDefault(s=>s.id==entity.id)!;
            var newuser= db.Users.FirstOrDefault(x => x.UserName == Email)!;

            var newScheduleUser = new ScheduleUser
            {
                ScheduleId= entitySch.id,
                UserId= newuser.Id,
                schedule= entitySch,
                user=newuser,
            };

            entitySch.ScheduleUser.Add(newScheduleUser);

            return entitySch;
        }
    }
}
