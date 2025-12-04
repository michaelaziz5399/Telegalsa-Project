using AutoMapper;
using BL.Dtos.Auth;
using DAL.Data.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace BL.Managers.AuthManager;

public class AuthManager : IAuthManager
{
    private readonly UserManager<User> userManager;
    private readonly IConfiguration configuration;
    private readonly IMapper _Mapper;

    public AuthManager(UserManager<User> _userManager, IConfiguration _configuration, IMapper mapper)
    {
        userManager = _userManager;
        configuration = _configuration;
        _Mapper = mapper;
    }


    public async Task<User> FindByEmail(String loginDto)
    {
        var user = await userManager.FindByNameAsync(loginDto);
        return user;
    }

    public async Task<bool> CheckPassword(User user, string Password)
    {
        return await userManager.CheckPasswordAsync(user, Password);
    }

    public async Task<IList<Claim>> GetClaims(User user)
    {
        var claims = await userManager.GetClaimsAsync(user);
        return claims;
    }

    public string GenerateToken(IList<Claim> claims)
    {
        var keyString = configuration.GetValue<String>("SecertKey");
        var KeyInBytes = Encoding.ASCII.GetBytes(keyString);
        var key = new SymmetricSecurityKey(KeyInBytes);

        var SingingCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256Signature);

        var Jwt = new JwtSecurityToken(
                    claims: claims,
                    signingCredentials: SingingCredentials,
                    expires: DateTime.Now.AddMinutes(configuration.GetValue<int>("TokenDuration")),
                    notBefore: DateTime.Now
                );

        var tokenHandler = new JwtSecurityTokenHandler();
        var tokenString = tokenHandler.WriteToken(Jwt);

        return tokenString;
    }

    public async Task<User> CreateUser(RegisterDto addDto)
    {
        var newUser = new User()
        {
            UserName = addDto.Email,
            FirstName = addDto.FirstName,
            LastName = addDto.LastName,
            IsSpecialist = addDto.Is_Specialist,
            Gender = addDto.Gender,
            BirthDate = addDto.BirthDate,
            JobTitle = addDto.JobTitle,
            Address = addDto.Address,
            PhoneNumber=addDto.PhoneNumber,
        };

        var creationResult = await userManager.CreateAsync(newUser, addDto.password);

        return newUser;
    }

    public async Task<bool> CreateClaims(User user)
    {
        var IsSpec = "";

        if (user.IsSpecialist)
        {
            IsSpec = "Specialist";
        }
        else
        {
            IsSpec = "Client";
        }

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id),
            new Claim(ClaimTypes.Role, IsSpec),
            new Claim("UserName" , user.UserName),
            new Claim("FirstName" , user.FirstName),
            new Claim("LastName" , user.LastName),
        };

        var clainmsResult = await userManager.AddClaimsAsync(user, claims);

        return clainmsResult.Succeeded;
    }
}
