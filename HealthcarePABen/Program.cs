
using HomeService.Application.Interfaces;
using HomeService.Application.Services;
using HomeService.Infrastructure.Data;
using HomeService.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
//using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<HomeDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Register repository
builder.Services.AddScoped<IAdminRepository, AdminRepository>();

// Register application service
builder.Services.AddScoped<IPABenHomeService, PABenHomeService>();
//builder.Services
//    .AddAuthentication(
//        Microsoft.AspNetCore.Authentication.JwtBearer
//            .JwtBearerDefaults.AuthenticationScheme)
//    .AddJwtBearer(options =>
//    {
//        // Configure token validation here
//        // using the Authentication Service contract.
//    });

builder.Services.AddDbContext<HomeDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddAuthorization();

var app = builder.Build();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
