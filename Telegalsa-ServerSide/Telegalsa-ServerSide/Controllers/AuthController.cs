using BL.Dtos.Auth;
using BL.Dtos.User;
using BL.Managers.AuthManager;
using BL.Managers.UserManager;
using DAL.Data.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Security.Claims;

namespace Telegalsa_ServerSide.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthManager _Auth;
        private readonly IConfiguration _Configuration;

        public AuthController(IAuthManager Auth , IConfiguration con)
        {
            _Auth = Auth;
            _Configuration = con;
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginDto loginDto)
        {
            var User = await _Auth.FindByEmail(loginDto.Email);

            if (User == null)
            {
                return Unauthorized();
            }

            var Check = await _Auth.CheckPassword(User, loginDto.Password);

            if (!Check)
            {
                return Unauthorized();
            }

            var Claims = await _Auth.GetClaims(User);
            var TokenString = _Auth.GenerateToken(Claims);

            return Ok(new {
                 Token = TokenString,
                 Expiry = DateTime.Now.AddMinutes(_Configuration.GetValue<int>("TokenDuration")),
                 user = User
            });
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto registerDto)
        {
            var User = await _Auth.CreateUser(registerDto);

            var Claim = await _Auth.CreateClaims(User);

            if (!Claim)
            {
              return  BadRequest();
            }

            return Ok("Done");
        }

    }
}
