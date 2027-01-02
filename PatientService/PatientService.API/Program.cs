using PatientService.Infrastructure.PatientDetails;
using PatientService.Application.PatientDetails.Interfaces;


var builder = WebApplication.CreateBuilder(args);

Console.WriteLine("Content Root: " + builder.Environment.ContentRootPath);

Console.WriteLine(
    "Appsettings exists: " +
    File.Exists(Path.Combine(builder.Environment.ContentRootPath, "appsettings.json"))
);

Console.WriteLine(
    "Connection String Loaded: " +
    !string.IsNullOrWhiteSpace(
        builder.Configuration.GetConnectionString("HealthcarePABenDB")
    )
);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddScoped<IPatientSummaryService, PatientSummaryService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
