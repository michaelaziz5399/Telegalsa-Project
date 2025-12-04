using DAL.Data.Context;
using DAL.Data.Models;
using DAL.Reposatory.GenericRepo;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Reposatory.specificRepo.Users
{
    public class UsersRepo: GenericRepo<User> ,IUsersRepo
    {
        private readonly ApplicationDbContext db;

        public UsersRepo(ApplicationDbContext _db):base(_db)
        {
            db = _db;
        }
        public IEnumerable<ScheduleUser>? getUserSchedules(string id)
        {
            //db.Users.Include(a => a.ScheduleUser).FirstOrDefault(s=>s.Id==id);
            return db.Set<ScheduleUser>().Include(s => s.schedule).Select(s => s).Where(s => s.UserId == id);
        }

        public Object getUserSchedules2(string id)
        {
            var result = (from a in db.Users
                          join h in db.ScheduleUser on a.Id equals h.UserId
                          join c in db.schedules on h.ScheduleId equals c.id
                          where a.Id == id
                          orderby c.startDate
                          select new
                          {
                              c.id,
                              c.startDate,
                              c.sessionTitle,
                          }).ToList();

            return result;
            //return db.Users.Include(a => a.ScheduleUser).FirstOrDefault(s => s.Id == id);
        }

        public User addByClassCode(string userId, string schId)
        {
            Schedule schedule = db.schedules.FirstOrDefault(a => a.id == schId)!;
            User user = db.Users.Include(u => u.ScheduleUser).FirstOrDefault(a => a.Id == userId)!;

            var NewScheduleUser = new ScheduleUser
            {
                ScheduleId = schedule.id,
                UserId = user.Id,
                user = user,
                schedule = schedule,
            };

            user.ScheduleUser.Add(NewScheduleUser);

            return user;

        }
    }
}
