
using System.Data;
using EOCService.Application.DTOs;
using EOCService.Application.Interfaces;
using EOCService.Infrastructure.Data;
using Microsoft.Data.SqlClient;

namespace EOCService.Infrastructure.Repositories;

public class EocRepository : IEocRepository
{
    private readonly SqlConnectionFactory _connectionFactory;

    public EocRepository(SqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    // 1. Search by EOC Number
    public async Task<List<EocDetailsDto>> SearchByEocNumberAsync(
        string eocNumber)
    {
        var results = new List<EocDetailsDto>();

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(
            "dbo.sp_SearchEocByNumber", connection);

        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.Add("@EocNumber", SqlDbType.NVarChar, 100)
            .Value = eocNumber;

        await connection.OpenAsync();

        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            results.Add(new EocDetailsDto
            {
                EocNumber = GetString(reader, "EocNumber"),
                PatientName = GetString(reader, "PatientName"),
                Dob = GetDateTime(reader, "Dob"),
                MemberId = GetString(reader, "MemberId"),
                Phone = GetString(reader, "Phone"),
                DrugServiceName = GetString(reader, "DrugServiceName"),
                ProductName = GetString(reader, "ProductName"),
                Outcome = GetString(reader, "Outcome"),
                OutcomePath = GetString(reader, "OutcomePath"),
                LegalEntity = GetString(reader, "LegalEntity"),
                CurrentEvent = GetString(reader, "CurrentEvent"),
                AbortReason = GetString(reader, "AbortReason"),
                Client = GetString(reader, "Client"),
                Group = GetString(reader, "Group"),
                Plan = GetString(reader, "Plan"),
                EocSource = GetString(reader, "EocSource"),
                AppSource = GetString(reader, "AppSource"),
                AuthorizationStartDate = GetDateTime(reader, "AuthorizationStartDate"),
                AuthorizationEndDate = GetDateTime(reader, "AuthorizationEndDate"),
                EventStartDate = GetDateTime(reader, "EventStartDate"),
                EventEndDate = GetDateTime(reader, "EventEndDate"),
                RequestDate = GetDateTime(reader, "RequestDate"),
                Prescriber = GetString(reader, "Prescriber"),
                Npi = GetString(reader, "Npi"),
                Urgency = GetString(reader, "Urgency"),
                ExternalAuthId = GetString(reader, "ExternalAuthId"),
                HeldBy = GetString(reader, "HeldBy"),
                BenefitType = GetString(reader, "BenefitType")
            });
        }

        return results;
    }

    // 2. Search by Patient
    public async Task<List<EocPatientSearchDto>> SearchByPatientAsync(
        string? memberId,
        string? mbiHicn,
        DateTime? dob,
        string? lastName,
        string? firstName)
    {
        var results = new List<EocPatientSearchDto>();

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(
            "dbo.sp_SearchEocByPatient", connection);

        command.CommandType = CommandType.StoredProcedure;

        AddNullableString(command, "@MemberId", memberId, 100);
        AddNullableString(command, "@MbiHicn", mbiHicn, 100);

        command.Parameters.Add("@Dob", SqlDbType.Date).Value =
            (object?)dob?.Date ?? DBNull.Value;

        AddNullableString(command, "@LastName", lastName, 100);
        AddNullableString(command, "@FirstName", firstName, 100);

        await connection.OpenAsync();

        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            results.Add(new EocPatientSearchDto
            {
                EocId = GetString(reader, "EocId"),
                PatientName = GetString(reader, "PatientName"),
                Dob = GetDateTime(reader, "Dob"),
                MemberId = GetString(reader, "MemberId"),
                DrugServiceName = GetString(reader, "DrugServiceName"),
                ProductName = GetString(reader, "ProductName"),
                PrescriberName = GetString(reader, "PrescriberName"),
                StartDate = GetDateTime(reader, "StartDate"),
                EndDate = GetDateTime(reader, "EndDate"),
                MbiHicn = GetString(reader, "MbiHicn"),
                Client = GetString(reader, "Client"),
                PlanCode = GetString(reader, "PlanCode"),
                EligibilityStatus = GetString(reader, "EligibilityStatus")
            });
        }

        return results;
    }

    // 3. Search by Client
    public async Task<List<EocClientSearchDto>> SearchByClientAsync(
        string? client,
        string? groupNumber,
        string? planCode)
    {
        var results = new List<EocClientSearchDto>();

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(
            "dbo.sp_SearchEocByClient", connection);

        command.CommandType = CommandType.StoredProcedure;

        AddNullableString(command, "@Client", client, 200);
        AddNullableString(command, "@GroupNumber", groupNumber, 100);
        AddNullableString(command, "@PlanCode", planCode, 100);

        await connection.OpenAsync();

        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            results.Add(new EocClientSearchDto
            {
                EocId = GetString(reader, "EocId"),
                PatientName = GetString(reader, "PatientName"),
                Dob = GetDateTime(reader, "Dob"),
                MemberId = GetString(reader, "MemberId"),
                DrugServiceName = GetString(reader, "DrugServiceName"),
                ProductName = GetString(reader, "ProductName"),
                PrescriberName = GetString(reader, "PrescriberName"),
                StartDate = GetDateTime(reader, "StartDate"),
                EndDate = GetDateTime(reader, "EndDate"),
                EventType = GetString(reader, "EventType"),
                AbortReason = GetString(reader, "AbortReason"),
                Outcome = GetString(reader, "Outcome"),
                OutcomePath = GetString(reader, "OutcomePath"),
                MbiHicn = GetString(reader, "MbiHicn"),
                Client = GetString(reader, "Client"),
                GroupNumber = GetString(reader, "GroupNumber"),
                PlanCode = GetString(reader, "PlanCode"),
                PlanType = GetString(reader, "PlanType"),
                EligibilityStatus = GetString(reader, "EligibilityStatus"),
                EligibilityEffectiveDate = GetDateTime(reader, "EligibilityEffectiveDate"),
                EligibilityStartDate = GetDateTime(reader, "EligibilityStartDate"),
                EligibilityEndDate = GetDateTime(reader, "EligibilityEndDate"),
                Source = GetString(reader, "Source")
            });
        }

        return results;
    }

    // 4. Search by Prescriber
    public async Task<List<EocPrescriberSearchDto>> SearchByPrescriberAsync(
        EocPrescriberSearchRequest request)
    {
        var results = new List<EocPrescriberSearchDto>();

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(
            "dbo.sp_SearchEocByPrescriber", connection);

        command.CommandType = CommandType.StoredProcedure;

        AddNullableString(command, "@Dea", request.Dea, 100);
        AddNullableString(command, "@Npi", request.Npi, 100);
        AddNullableString(command, "@FirstName", request.FirstName, 100);
        AddNullableString(command, "@LastName", request.LastName, 100);
        AddNullableString(command, "@Gender", request.Gender, 50);
        AddNullableString(command, "@Tin", request.Tin, 100);
        AddNullableString(command, "@Address", request.Address, 250);
        AddNullableString(command, "@City", request.City, 100);
        AddNullableString(command, "@State", request.State, 100);
        AddNullableString(command, "@ZipCode", request.ZipCode, 20);
        AddNullableString(command, "@PhoneNumber", request.PhoneNumber, 50);
        AddNullableString(command, "@FaxNumber", request.FaxNumber, 50);

        command.Parameters.Add("@StartDateFrom", SqlDbType.DateTime2).Value =
            (object?)request.StartDateFrom ?? DBNull.Value;

        command.Parameters.Add("@StartDateTo", SqlDbType.DateTime2).Value =
            (object?)request.StartDateTo ?? DBNull.Value;

        await connection.OpenAsync();

        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            results.Add(new EocPrescriberSearchDto
            {
                // FIX: PrescriberId is NVARCHAR in SQL Server.
                PrescriberId = GetString(reader, "PrescriberId"),

                DeaNumber = GetString(reader, "DeaNumber"),
                NpiNumber = GetString(reader, "NpiNumber"),
                StateLicenseId = GetString(reader, "StateLicenseId"),
                FirstName = GetString(reader, "FirstName"),
                LastName = GetString(reader, "LastName"),
                Gender = GetString(reader, "Gender"),
                Tin = GetString(reader, "Tin"),
                Address = GetString(reader, "Address"),
                City = GetString(reader, "City"),
                State = GetString(reader, "State"),
                ZipCode = GetString(reader, "ZipCode"),
                PhoneNumber = GetString(reader, "PhoneNumber"),
                FaxNumber = GetString(reader, "FaxNumber"),
                StartDate = GetDateTime(reader, "StartDate")
            });
        }

        return results;
    }

    // Helper methods
    private static string? GetString(SqlDataReader reader, string column)
    {
        int ordinal = reader.GetOrdinal(column);

        return reader.IsDBNull(ordinal)
            ? null
            : Convert.ToString(reader.GetValue(ordinal));
    }

    private static DateTime? GetDateTime(
        SqlDataReader reader,
        string column)
    {
        int ordinal = reader.GetOrdinal(column);

        return reader.IsDBNull(ordinal)
            ? null
            : reader.GetDateTime(ordinal);
    }

    private static void AddNullableString(
        SqlCommand command,
        string parameterName,
        string? value,
        int size)
    {
        command.Parameters.Add(
            parameterName,
            SqlDbType.NVarChar,
            size).Value = string.IsNullOrWhiteSpace(value)
                ? DBNull.Value
                : value.Trim();
    }
}
