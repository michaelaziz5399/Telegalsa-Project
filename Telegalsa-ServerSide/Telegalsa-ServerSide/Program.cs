using BL.AutoMapper;
using BL.Managers.AuthManager;
using BL.Managers.ScheduleManager;
using BL.Managers.UserManager;
using DAL.Data.Context;
using DAL.Data.Models;
using DAL.Reposatory.specificRepo.Schedules;
using DAL.Reposatory.specificRepo.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Security.Cryptography.X509Certificates;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddAutoMapper(typeof(AutoMapperProfile).Assembly);
builder.Services.AddScoped<IUsersRepo, UsersRepo>();
builder.Services.AddScoped<IAuthManager, AuthManager>();
builder.Services.AddScoped<IScheduleRepo, ScheduleRepo>();
builder.Services.AddScoped<IScheduleManager, ScheduleManager>();
builder.Services.AddScoped<IUserManager, UserManager>();

#region Cors
string CoreName = "Mycore";

builder.Services.AddCors(options =>
{
    options.AddPolicy(CoreName, policy =>
    {
        policy.AllowAnyHeader()
        .AllowAnyMethod()
        .AllowAnyOrigin();
    });
});
#endregion

#region DataBase

var myContecation = builder.Configuration.GetConnectionString("Telegalsa");

builder.Services.AddDbContext<ApplicationDbContext>(option => { option.UseSqlServer(myContecation); });
#endregion

#region Identity Managers

builder.Services.AddIdentity<User, IdentityRole>(options =>
{
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequiredLength = 6;

    options.User.RequireUniqueEmail = false;

    options.Lockout.MaxFailedAccessAttempts = 3;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";
})
    .AddEntityFrameworkStores<ApplicationDbContext>();

#endregion

#region Authntication
builder.Services.AddAuthentication(
    options =>
    {
        options.DefaultAuthenticateScheme = "Default";
        options.DefaultChallengeScheme = "Default";
    })
    .AddJwtBearer("Default", options =>
    {
        var keyString = builder.Configuration.GetValue<String>("SecertKey");
        var KeyInBytes = Encoding.ASCII.GetBytes(keyString);
        var key = new SymmetricSecurityKey(KeyInBytes);

        options.TokenValidationParameters = new TokenValidationParameters
        {
            IssuerSigningKey = key,
            ValidateIssuer = false,
            ValidateAudience = false,

        };
    });
#endregion

#region Authorization 

builder.Services.AddAuthorization(options =>
{
    // both user can access
    //options.AddPolicy("Both",
    //    p => p.RequireClaim(ClaimTypes.Role, "Teacher", "Student"));
    // only teacher access
    //options.AddPolicy("Teacher",
    //    p => p.RequireClaim(ClaimTypes.Role, "Teacher"));
    // only student access
    options.AddPolicy("Specialist",
        p => p.RequireClaim(ClaimTypes.Role, "Specialist"));
});

#endregion

var app = builder.Build();

#region MiddleWare
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors(CoreName);

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
#endregion

