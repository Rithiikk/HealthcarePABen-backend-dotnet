
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using PatientService.Application.PatientDetails.DTOs;
using PatientService.Application.PatientDetails.Interfaces;
using System.Data;

namespace PatientService.Infrastructure.PatientDetails;

public class PatientSummaryService : IPatientSummaryService
{
    private readonly IConfiguration _configuration;

    public PatientSummaryService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task<PatientSummaryDto?> GetPatientSummaryAsync(string memberId)
    {
        var connectionString =
     _configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "HealthcarePABenDB connection string is missing from configuration.");
        }

        using var connection = new SqlConnection(connectionString);

        var parameters = new DynamicParameters();
        parameters.Add("@MemberId", memberId);

        var result = await connection.QueryFirstOrDefaultAsync<PatientSummaryDto>(
            "dbo.usp_GetPatientSummary_BL12",
            parameters,
            commandType: CommandType.StoredProcedure
        );

        return result;
    }
}
