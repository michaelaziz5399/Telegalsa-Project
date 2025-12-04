using BL.Dtos.Schedule;
using BL.Dtos.ScheduleUser;
using DAL.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace BL.Managers.ScheduleManager
{
    public interface IScheduleManager
    {
        List<Schedule> getAllSchedules();
        Schedule? getScheduleById(string id);
        void deleteSchedule(Schedule entity);
        bool updateSchedule(string id, ScheduleUpdateDto entity);
        void addSchedule(ScheduleAddDto entity);
        ScheduleReadDto AddScheduleUser(string Email, ScheduleAddDto entity);

    }
}
