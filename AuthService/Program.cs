using AuthService.Data;
using AuthService.Entities;
using AuthService.Interfaces;
using AuthService.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Jump 1 level up from the project root to find the solution-level file
var sharedFile = Path.Combine(Directory.GetCurrentDirectory(), "..", "jwtsettings.json");
builder.Configuration.AddJsonFile(sharedFile, optional: false, reloadOnChange: true);

builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer("Bearer", options =>
    {
        options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["JWT:Issuer"],
            ValidAudience = builder.Configuration["JWT:Audience"],
            IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JWT:Key"]))
        };

        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = async context =>
            {
             
             var userIdClaim = context.Principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                // Validate claim exists
                if (!int.TryParse(userIdClaim, out var userId))
                {
                    context.Fail("Invalid token: missing or invalid userId");
                    return;
                }

                // Check user exists in DB
                var db = context.HttpContext.RequestServices.GetRequiredService<AuthDbContext>();

                var user = await db.Users.FindAsync(userId);

                if (user == null)
                {
                    context.Fail("User no longer exists");
                    return;
                }
            }
        };
    });

builder.Services.AddAuthorization();

// Add services to the container.
builder.Services.AddDbContext<AuthDbContext>(options => 
options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();
builder.Services.AddScoped<IAuthService, AuthService.Services.AuthService>();

builder.Services.AddOpenApi();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AuthDbContext>();

    if (!context.Users.Any(u => u.Role == "Admin"))
    {
        context.Users.Add(new User
        {
            Name = "Admin",
            Email = builder.Configuration["Admin:Email"],
            Password = BCrypt.Net.BCrypt.HashPassword(builder.Configuration["Admin:Password"]),
            Role = "Admin",
            CreatedDate = DateTime.UtcNow
        });

        context.SaveChanges();
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
