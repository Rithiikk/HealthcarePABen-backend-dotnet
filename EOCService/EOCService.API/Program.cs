using System.Data.Common;
using EOCService.Application;
using EOCService.Domain;
using EOCService.Infrastructure;
using Microsoft.Data.SqlClient;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = false);
builder.Services.AddScoped<DbConnection>(services =>
    new SqlConnection(services.GetRequiredService<IConfiguration>().GetConnectionString("EocDb")));
builder.Services.AddSingleton(builder.Configuration.GetSection("StoredProcedures").Get<StatusBarProcedures>()
    ?? throw new InvalidOperationException("Missing stored procedure configuration."));
builder.Services.AddScoped<IEocStatusBarRepository, EocStatusBarRepository>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseExceptionHandler(error => error.Run(context =>
    Results.Problem(title: "Unable to load the EOC status bar.").ExecuteAsync(context)));

var statusBar = app.MapGroup("/api/status-bar");
statusBar.AddEndpointFilter(async (context, next) =>
{
    context.HttpContext.Response.Headers.CacheControl = "no-store";
    return await next(context);
});

MapDropdown<Eoc>("/eoc/{EocId}", (int EocId, IEocStatusBarRepository repo, CancellationToken ct) =>
    GetRecordAsync(EocId, () => repo.GetEocAsync(EocId, ct)));

MapDropdown<Patient>("/patient/{PatientId}", (int PatientId, IEocStatusBarRepository repo, CancellationToken ct) =>
    GetRecordAsync(PatientId, () => repo.GetPatientAsync(PatientId, ct)));

MapDropdown<Hcs>("/hcs/{HcsId}", (string HcsId, IEocStatusBarRepository repo, CancellationToken ct) =>
    GetRecordAsync(HcsId, () => repo.GetHcsAsync(HcsId, ct)));

MapDropdown<Pharmacy>("/pharmacy/{PharmacyId}", (string PharmacyId, IEocStatusBarRepository repo, CancellationToken ct) =>
    GetRecordAsync(PharmacyId, () => repo.GetPharmacyAsync(PharmacyId, ct)));

MapDropdown<Prescriber>("/prescriber/{PrescriberId}", (string PrescriberId, IEocStatusBarRepository repo, CancellationToken ct) =>
    GetRecordAsync(PrescriberId, () => repo.GetPrescriberAsync(PrescriberId, ct)));

app.Run();

void MapDropdown<T>(string path, Delegate handler)
{
    statusBar.MapGet(path, handler)
        .WithName($"GetStatusBar{typeof(T).Name}")
        .Produces<T>()
        .ProducesProblem(400)
        .Produces(404)
        .ProducesProblem(500)
        .ProducesProblem(503);
}

async Task<IResult> GetRecordAsync<T>(object id, Func<Task<T?>> fetch) where T : class
{
    if (id is int number && number <= 0)
        return Results.Problem(statusCode: 400, title: "The ID must be a positive integer.");

    if (id is string text && (string.IsNullOrWhiteSpace(text) || text.Length > 100))
        return Results.Problem(statusCode: 400, title: "The ID must contain 1 to 100 characters.");

    if (string.IsNullOrWhiteSpace(app.Configuration.GetConnectionString("EocDb")))
        return Results.Problem(statusCode: 503, title: "The EOC database is not configured.");

    var record = await fetch();
    return record is null ? Results.NotFound() : Results.Ok(record);
}

public partial class Program { }
