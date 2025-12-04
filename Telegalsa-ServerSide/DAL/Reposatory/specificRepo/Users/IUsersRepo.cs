using DAL.Data.Models;
using DAL.Reposatory.GenericRepo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Reposatory.specificRepo.Users
{
    public interface IUsersRepo:IGenericRepo<User>
    {
        IEnumerable<ScheduleUser>? getUserSchedules(string id);
        Object getUserSchedules2(string id);
        User addByClassCode(string userId, string schId);
    }
}
