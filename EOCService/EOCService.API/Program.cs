
using EOCService.Application.Interfaces;
using EOCService.Application.Services;
using EOCService.Infrastructure.Data;
using EOCService.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Register services
builder.Services.AddControllers();

builder.Services.AddScoped<IEocService, EocService>();
builder.Services.AddScoped<IEocRepository, EocRepository>();
builder.Services.AddSingleton<SqlConnectionFactory>();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularPolicy", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Temporary API health check
app.MapGet("/", () => "HealthcarePABen EOC API is running.");

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseCors("AngularPolicy");

app.UseAuthorization();

app.MapControllers();

app.Run();
