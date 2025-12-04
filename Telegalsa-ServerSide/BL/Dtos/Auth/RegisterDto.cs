using BL.Dtos.ScheduleUser;
using DAL.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Dtos.Auth
{
    public class RegisterDto
    {
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string Email { get; set; } = "";
        public string password { get; set; } = "";
        public string Cpassword { get; set; } = "";
        public bool Is_Specialist { get; set; }
        public DateTime BirthDate { get; set; }
        public string JobTitle { get; set; } = "";
        public char Gender { get; set; }
        public string Address { get; set; } = "";
        public string PhoneNumber { get; set; } = "";
    }
}
