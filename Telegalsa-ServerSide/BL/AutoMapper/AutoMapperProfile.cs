using AutoMapper;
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

namespace BL.AutoMapper
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<LoginDto, User>();
            CreateMap<RegisterDto, User>().ReverseMap();

            CreateMap<ScheduleUserDto, ScheduleUser>().ReverseMap();

            CreateMap<Schedule, ScheduleReadDto>().ReverseMap();
            CreateMap<ScheduleAddDto, Schedule>().ReverseMap();
            CreateMap<ScheduleUpdateDto, Schedule>().ReverseMap();


            CreateMap<ScheduleUser, ScheduleUserReadDto>().ReverseMap();

            CreateMap<User, UserReadDto>().ReverseMap();
        }
    }
}
