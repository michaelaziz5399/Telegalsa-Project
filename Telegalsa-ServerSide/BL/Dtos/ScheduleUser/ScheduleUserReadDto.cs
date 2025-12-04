using BL.Dtos.Schedule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Dtos.ScheduleUser;

public class ScheduleUserReadDto
{
    public string ScheduleId { get; set; } = "";
    public string UserId { get; set; } = "";
    public string PDFs { get; set; } = "";

    public ScheduleReadDto schedule { get; set; } = new ScheduleReadDto();
}
