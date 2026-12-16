
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

using PAHub.Application.Interfaces;
using PAHub.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// --------------------------------------------------
// 1. Controllers
// --------------------------------------------------

builder.Services.AddControllers();

// --------------------------------------------------
// 2. Infrastructure (Database, Repositories, Services)
// --------------------------------------------------

builder.Services.AddInfrastructure(builder.Configuration);

// --------------------------------------------------
// 3. CORS Configuration
// --------------------------------------------------

builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularPolicy", policy =>
    {
        policy
            .WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// --------------------------------------------------
// 4. JWT Configuration
// --------------------------------------------------

var jwtSettings = builder.Configuration.GetSection("Jwt");

var jwtKey = jwtSettings["Key"];

if (string.IsNullOrWhiteSpace(jwtKey))
{
    throw new InvalidOperationException(
        "JWT Key is missing from configuration."
    );
}

var key = new SymmetricSecurityKey(
    Encoding.UTF8.GetBytes(jwtKey)
);

// --------------------------------------------------
// 5. Authentication
// --------------------------------------------------

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme =
            JwtBearerDefaults.AuthenticationScheme;

        options.DefaultChallengeScheme =
            JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,

                ValidIssuer = jwtSettings["Issuer"],
                ValidAudience = jwtSettings["Audience"],

                IssuerSigningKey = key,

                ClockSkew = TimeSpan.Zero
            };

        // Validate token version against the database.
        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = async context =>
            {
                var principal = context.Principal;

                var idValue = principal?
                    .FindFirst(ClaimTypes.NameIdentifier)?.Value;

                var versionValue = principal?
                    .FindFirst("token_version")?.Value;

                if (!int.TryParse(idValue, out var adminId) ||
                    !int.TryParse(versionValue, out var tokenVersion))
                {
                    context.Fail("Invalid token claims.");
                    return;
                }

                var repository = context.HttpContext.RequestServices
                    .GetRequiredService<IAdminRepository>();

                var admin = await repository.GetByIdAsync(adminId);

                if (admin == null ||
                    !admin.IsActive ||
                    admin.AccessTokenVersion != tokenVersion)
                {
                    context.Fail("Token is no longer valid.");
                }
            }
        };
    });

// --------------------------------------------------
// 6. Authorization
// --------------------------------------------------

builder.Services.AddAuthorization();

// --------------------------------------------------
// 7. Build Application
// --------------------------------------------------

var app = builder.Build();

// --------------------------------------------------
// 8. Middleware Pipeline
// --------------------------------------------------

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

// CORS must run before authentication and authorization.
app.UseRouting();

app.UseCors("AngularPolicy");

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

// --------------------------------------------------
// 9. Map Controllers
// --------------------------------------------------

app.MapControllers();

// --------------------------------------------------
// 10. Run Application
// --------------------------------------------------

app.Run();
