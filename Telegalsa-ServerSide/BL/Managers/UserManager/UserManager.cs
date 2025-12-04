using AutoMapper;
using BL.Dtos.ScheduleUser;
using BL.Dtos.User;
using DAL.Data.Models;
using DAL.Reposatory.specificRepo.Schedules;
using DAL.Reposatory.specificRepo.Users;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Managers.UserManager
{
    public class UserManager : IUserManager
    {
        private readonly IUsersRepo _usersRepo;
        private readonly IMapper _mapper;

        public UserManager(IUsersRepo usersRepo, IMapper mapper)
        {
            _usersRepo = usersRepo;
            _mapper = mapper;
        }


        public IEnumerable<ScheduleUserReadDto>? getUserSchedules(string id)
        {
             var user = _usersRepo.getUserSchedules(id);
             return _mapper.Map<IEnumerable<ScheduleUserReadDto>>(user);
        }

        public Object? getUserSchedules2(string id)
        {
            var user = _usersRepo.getUserSchedules2(id);
            return user;
            // return _mapper.Map<UserReadDto>(user);
        }

        public UserReadDto addByClassCode(string userId, string schId)
        {
            var user = _usersRepo.addByClassCode(userId, schId);
            _usersRepo.SaveChanges();
            return _mapper.Map<UserReadDto>(user);
        }

    }
}
