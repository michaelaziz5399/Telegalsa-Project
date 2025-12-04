using AutoMapper;
using BL.Dtos.Schedule;
using DAL.Data.Models;
using DAL.Reposatory.specificRepo.Schedules;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Managers.ScheduleManager
{
    public class ScheduleManager : IScheduleManager
    {
        private readonly IScheduleRepo _scheduleRepo;
        private readonly IMapper _mapper;

        public ScheduleManager(IScheduleRepo scheduleRepo, IMapper mapper)
        {
            _scheduleRepo = scheduleRepo;
            _mapper = mapper;
        }

        public List<Schedule> getAllSchedules()
        {
            return _scheduleRepo.GetAll();
        }

        public Schedule? getScheduleById(string id)
        {
            return _scheduleRepo.GetById(id);
        }

        public bool updateSchedule(string id,ScheduleUpdateDto entity)
        {
            var sch = _scheduleRepo.GetById(id);

            if (sch == null) 
                return false;

            sch.startDate = entity.startDate;
            sch.sessionTitle= entity.sessionTitle;

            _scheduleRepo.Update(sch);
            _scheduleRepo.SaveChanges();

            return true;
        }

        public void addSchedule(ScheduleAddDto entity)
        {
            var sch = _mapper.Map<Schedule>(entity);

            _scheduleRepo.Add(sch);
      
            _scheduleRepo.SaveChanges();


        }

        public void deleteSchedule(Schedule entity)
        {
            _scheduleRepo.Delete(entity);
            _scheduleRepo.SaveChanges();
        }

        public ScheduleReadDto AddScheduleUser(string Email, ScheduleAddDto entity)
        {
            var oldSchedule= _mapper.Map<Schedule>(entity);
            var schedule= _scheduleRepo.AddScheduleUser(Email, oldSchedule);
            _scheduleRepo.SaveChanges();
            return _mapper.Map<ScheduleReadDto>(schedule);

        }
    }
}
