using System.Data;
using System.Data.Common;
using HealthcareService.Application;
using HealthcareService.Domain;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace HealthcareService.Infrastructure;

public sealed class SqlDrugSearch(IConfiguration configuration, ILogger<SqlDrugSearch> logger) : IDrugSearch
{
    public async Task<DrugSearchResponse> SearchAsync(
        DrugSearchRequest request, CancellationToken cancellationToken)
    {
        var connectionString = configuration.GetConnectionString("HealthcarePABen");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            logger.LogError("ConnectionStrings:HealthcarePABen is missing.");
            throw new DrugSearchUnavailableException();
        }

        try
        {
            await using var connection = new SqlConnection(connectionString);
            await using var command = CreateCommand(connection, request);
            await connection.OpenAsync(cancellationToken);
            await using var reader = await command.ExecuteReaderAsync(CommandBehavior.SingleResult, cancellationToken);
            var rows = new List<DrugSearchResult>(request.PageSize + 1);
            while (await reader.ReadAsync(cancellationToken))
                rows.Add(ReadRow(reader));

            return DrugSearchResponse.FromPage(rows, request);
        }
        catch (SqlException exception) when (!cancellationToken.IsCancellationRequested)
        {
            logger.LogError("Healthcare service search failed with SQL error {Number}.", exception.Number);
            throw new DrugSearchUnavailableException(exception);
        }
    }

    private static SqlCommand CreateCommand(SqlConnection connection, DrugSearchRequest request)
    {
        var command = new SqlCommand("dbo.usp_SearchHealthcareServices", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        var parameters = command.Parameters;
        parameters.Add("@HealthcareServiceName", SqlDbType.NVarChar, 255).Value = request.HealthcareServiceName;
        parameters.Add("@Ndc", SqlDbType.VarChar, 20).Value = request.Ndc;
        parameters.Add("@Gcn", SqlDbType.VarChar, 50).Value = request.Gcn;
        parameters.Add("@GcnSeqNo", SqlDbType.VarChar, 50).Value = request.GcnSeqNo;
        parameters.Add("@Gpi", SqlDbType.VarChar, 50).Value = request.Gpi;
        parameters.Add("@HcpcsCptCode", SqlDbType.NVarChar, 50).Value = request.HcpcsCptCode;
        parameters.Add("@IncludeRepackagedNdcs", SqlDbType.Bit).Value = request.IncludeRepackagedNdcs;
        parameters.Add("@PageNumber", SqlDbType.Int).Value = request.PageNumber;
        parameters.Add("@PageSize", SqlDbType.Int).Value = request.PageSize;
        // Dispense as Written is a selection preference returned by DrugSearchResponse.
        return command;
    }

    private static DrugSearchResult ReadRow(DbDataReader row) => new()
    {
        DrugId = row.GetString("DrugId"),
        DrugNdcId = row.GetString("DrugNdcId"),
        DrugCodeId = row["DrugCodeId"] as string,
        HcsId = row["HcsId"] as string,
        Product = row["Product"] as string,
        HealthcareServiceName = row.GetString("HealthcareServiceName"),
        DrugName = row.GetString("DrugName"),
        Strength = row["Strength"] as string,
        DrugClassName = row["DrugClassName"] as string,
        DosageFormName = row["DosageFormName"] as string,
        Ndc = row.GetString("Ndc"),
        CasePack = row["CasePack"] as int?,
        PackageSize = row["PackageSize"] as string,
        PackageDescription = row["PackageDescription"] as string,
        NdcStatus = row["NdcStatus"] as string,
        ObsoleteDate = ReadDate(row, "ObsoleteDate"),
        IsRepackaged = row["IsRepackaged"] as bool?,
        Gcn = row["Gcn"] as string,
        GcnSeqNo = row["GcnSeqNo"] as string,
        Gpi = row["Gpi"] as string,
        HcpcsOrCptCode = row["HcpcsOrCptCode"] as string,
        HcpcsCode = row["HcpcsCode"] as string,
        CptCode = row["CptCode"] as string,
        CodeStatus = row["CodeStatus"] as string,
        ActiveDate = ReadDate(row, "ActiveDate"),
        InactiveDate = ReadDate(row, "InactiveDate")
    };

    private static DateOnly? ReadDate(DbDataReader row, string column) =>
        row[column] is DateTime value ? DateOnly.FromDateTime(value) : null;
}
