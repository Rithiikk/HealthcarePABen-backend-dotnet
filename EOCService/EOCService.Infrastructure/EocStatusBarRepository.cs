using System.Data;
using System.Data.Common;
using EOCService.Application;
using EOCService.Domain;
using Microsoft.Data.SqlClient;

namespace EOCService.Infrastructure;

public sealed class EocStatusBarRepository(DbConnection connection, StatusBarProcedures procedures)
    : IEocStatusBarRepository
{
    public Task<Eoc?> GetEocAsync(int eocId, CancellationToken cancellationToken) =>
        ReadAsync(procedures.GetEocDetails,
            new SqlParameter("@EocId", SqlDbType.Int) { Value = eocId },
            StatusBarMapper.ReadEoc, row => row.EocId == eocId, cancellationToken);

    public Task<Patient?> GetPatientAsync(int patientId, CancellationToken cancellationToken) =>
        ReadAsync(procedures.GetPatientDetails,
            new SqlParameter("@PatientId", SqlDbType.Int) { Value = patientId },
            StatusBarMapper.ReadPatient, row => row.PatientId == patientId, cancellationToken);

    public Task<Hcs?> GetHcsAsync(string hcsId, CancellationToken cancellationToken) =>
        ReadAsync(procedures.GetHcsDetails,
            new SqlParameter("@HcsId", SqlDbType.NVarChar, 100) { Value = hcsId },
            StatusBarMapper.ReadHcs, row => row.HcsId == hcsId, cancellationToken);

    public Task<Pharmacy?> GetPharmacyAsync(string pharmacyId, CancellationToken cancellationToken) =>
        ReadAsync(procedures.GetPharmacyDetails,
            new SqlParameter("@PharmacyId", SqlDbType.NVarChar, 100) { Value = pharmacyId },
            StatusBarMapper.ReadPharmacy, row => row.PharmacyId == pharmacyId, cancellationToken);

    public Task<Prescriber?> GetPrescriberAsync(string prescriberId, CancellationToken cancellationToken) =>
        ReadAsync(procedures.GetPrescriberDetails,
            new SqlParameter("@PrescriberId", SqlDbType.NVarChar, 100) { Value = prescriberId },
            StatusBarMapper.ReadPrescriber, row => row.PrescriberId == prescriberId, cancellationToken);

    private async Task<T?> ReadAsync<T>(string procedure, SqlParameter parameter,
        Func<DbDataReader, T> map, Func<T, bool> matchesId, CancellationToken cancellationToken)
        where T : class
    {
        if (connection.State != ConnectionState.Open)
            await connection.OpenAsync(cancellationToken);

        await using var command = connection.CreateCommand();
        command.CommandText = procedure;
        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.Add(parameter);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var record = await reader.ReadAsync(cancellationToken) ? map(reader) : null;

        if (record is not null && (!matchesId(record) || await reader.ReadAsync(cancellationToken)))
            throw new DataException($"Expected one matching {typeof(T).Name} record.");

        if (await reader.NextResultAsync(cancellationToken))
            throw new DataException("Unexpected additional result set.");

        return record;
    }
}
