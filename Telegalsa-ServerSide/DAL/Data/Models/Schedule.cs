using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Data.Models
{
    public class Schedule
    {
        [Key]
        public string id { get; set; } = "";
        public DateTime startDate { get; set; }
        public string sessionTitle { get; set; } = "";

        public ICollection<ScheduleUser> ScheduleUser { get; set; } = new HashSet<ScheduleUser>();
    }
}