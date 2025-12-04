using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Data.Models
{
    public class ScheduleUser
    {
        [ForeignKey("schedule")]
        public string ScheduleId { get; set; } = "";
        [ForeignKey("user")]
        public string UserId { get; set; } = "";
        public string PDFs { get; set; } = "";

        public User user { get; set; } = new User();
        public Schedule schedule { get; set; } = new Schedule();
    }
}
