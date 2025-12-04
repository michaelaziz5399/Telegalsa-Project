using DAL.Data.Models;
using DAL.Reposatory.GenericRepo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Reposatory.specificRepo.Schedules
{
    public interface IScheduleRepo : IGenericRepo<Schedule>
    {
        Schedule AddScheduleUser(string Email, Schedule entity);
    }
}
