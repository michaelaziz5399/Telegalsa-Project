using BL.Dtos.ScheduleUser;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Dtos.Schedule
{
    public class ScheduleAddDto
    {
        public string Id { get; set; } = "";
        public DateTime startDate { get; set; }
        public string sessionTitle { get; set; } = "";

    }
}
