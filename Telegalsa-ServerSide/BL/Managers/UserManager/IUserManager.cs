using BL.Dtos.Auth;
using BL.Dtos.Schedule;
using BL.Dtos.ScheduleUser;
using BL.Dtos.User;
using DAL.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Managers.UserManager
{
    public interface IUserManager
    {
        IEnumerable<ScheduleUserReadDto>? getUserSchedules(string id);
        Object? getUserSchedules2(string id);
        UserReadDto addByClassCode(string userId, string schId);
    }
}
