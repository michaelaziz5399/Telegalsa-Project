using BL.Dtos.Auth;
using DAL.Data.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace BL.Managers.AuthManager
{
    public interface IAuthManager
    {
        Task<User> FindByEmail(String loginDto);
        Task<bool> CheckPassword(User user , String Password);
        Task<IList<Claim>> GetClaims(User user);
        String GenerateToken(IList<Claim> claims);
        Task<User> CreateUser(RegisterDto addDto);
        Task<bool> CreateClaims(User user);
    }
}
