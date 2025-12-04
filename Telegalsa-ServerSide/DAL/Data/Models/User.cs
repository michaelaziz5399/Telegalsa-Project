using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Data.Models
{
    public class User: IdentityUser
    {
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public char Gender { get; set; }
        public DateTime BirthDate { get; set; }
        public string JobTitle { get; set; } = "";
        public string Address { get; set; } = "";
        public bool IsSpecialist { get; set; }

        public ICollection<Payement> payements { get; set; } = new HashSet<Payement>();
        public ICollection<ScheduleUser> ScheduleUser { get; set; } = new HashSet<ScheduleUser>();
    }
}
