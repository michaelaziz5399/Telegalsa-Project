using BL.Dtos.Schedule;
using BL.Managers.ScheduleManager;
using DAL.Data.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Telegalsa_ServerSide.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ScheduleController : ControllerBase
    {
        private readonly IScheduleManager _scheduleManager;

        public ScheduleController(IScheduleManager scheduleManager)
        {
            _scheduleManager = scheduleManager;
        }

        // GET: api/<ScheduleController>
        [HttpGet]
        public ActionResult<IEnumerable<Schedule>> getAll()
        {
            return _scheduleManager.getAllSchedules();
        }

        // GET api/<ScheduleController>/5
        [HttpGet("{id}")]
        public ActionResult<Schedule> getById(string id)
        {
            var schedule = _scheduleManager.getScheduleById(id);
            if (schedule == null) 
            {
                return NotFound();
            }

            return schedule;
        }

        // POST api/<ScheduleController>
        [HttpPost("AddScheduleByEmail")]
        [Authorize(Policy = "Specialist")]
        public ActionResult<ScheduleReadDto> add(string Email, ScheduleAddDto sch)
        {
            _scheduleManager.addSchedule(sch);

            var schedule= _scheduleManager.AddScheduleUser(Email, sch);

            return Ok(schedule);

        }

        // PUT api/<ScheduleController>/5
        [HttpPut]
        public IActionResult Update(string id, ScheduleUpdateDto sch)
        {
            var result = _scheduleManager.updateSchedule(id, sch);
            if (result) 
            {
                return NoContent();
            }
            return NotFound();
        }

        // DELETE api/<ScheduleController>/5
        [HttpDelete("{id}")]
        public IActionResult Delete(string id)
        {
            var sch = _scheduleManager.getScheduleById(id);
            if (sch == null) 
            {
                return NotFound();
            }

            _scheduleManager.deleteSchedule(sch);

            return NoContent();
        }
    }
}
