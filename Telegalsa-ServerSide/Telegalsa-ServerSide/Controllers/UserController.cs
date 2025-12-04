using BL.Dtos.Schedule;
using BL.Dtos.ScheduleUser;
using BL.Dtos.User;
using BL.Managers.AuthManager;
using BL.Managers.UserManager;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Telegalsa_ServerSide.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UserController : ControllerBase
    { 
        private readonly IUserManager _userManger;

        public UserController(IUserManager userManager)
        {
            _userManger = userManager;
        }


        [HttpGet("UserSchedules")]
        public ActionResult<IEnumerable<ScheduleUserReadDto>> getUserSchedules(string id)
        {
            var user = _userManger.getUserSchedules(id);
            if (user != null)
                return Ok(user);

            return NotFound();
        }


        [HttpGet("UserSchedules2")]
        public ActionResult<Object> getUserSchedules2(string id)
        {
            var user = _userManger.getUserSchedules2(id);
            if (user != null)
                return Ok(user);

            return NotFound();
        }

        // GET: api/<UserController>
        [HttpPost("AddByClassCode")]
        public ActionResult<UserReadDto> AddByClassCode( string userId,string schId)
        {

            var user = _userManger.addByClassCode(userId, schId);
            if (user != null)
                return Ok(user);

            return NotFound();
        }
        /*
        // GET api/<UserController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<UserController>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<UserController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<UserController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }*/
    }
}
