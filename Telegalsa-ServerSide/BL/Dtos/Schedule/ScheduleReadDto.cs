using BL.Dtos.ScheduleUser;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Dtos.Schedule
{
    public class ScheduleReadDto
    {
        public string id { get; set; } = "";
        public DateTime startDate { get; set; }
        public string sessionTitle { get; set; } = "";

       // public ICollection<ScheduleUserDto> ScheduleUser { get; set; } = new HashSet<ScheduleUserDto>();
    }
}
