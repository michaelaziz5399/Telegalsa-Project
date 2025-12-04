using BL.Dtos.Schedule;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Dtos.ScheduleUser
{
    public class ScheduleUserDto
    {
        public string ScheduleId { get; set; } = "";
        public string UserId { get; set; } = "";
        public string PDFs { get; set; } = "";

        public ScheduleReadDto? schedule { get; set; }

    }
}
