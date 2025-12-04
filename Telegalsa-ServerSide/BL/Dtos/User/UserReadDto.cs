using BL.Dtos.Schedule;
using BL.Dtos.ScheduleUser;
using DAL.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Dtos.User;

public class UserReadDto
{
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public char Gender { get; set; }
    public DateTime BirthDate { get; set; }
    public string JobTitle { get; set; } = "";
    public string Address { get; set; } = "";
    public bool IsSpecialist { get; set; }
    public string PhoneNumber { get; set; } = "";
    public string UserName { get; set; } = "";


    public ICollection<ScheduleUserDto> ScheduleUser { get; set; } = new HashSet<ScheduleUserDto>();
}
