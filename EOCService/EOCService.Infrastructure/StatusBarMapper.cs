using System.Data.Common;
using System.Globalization;
using EOCService.Domain;

namespace EOCService.Infrastructure;

internal static class StatusBarMapper
{
    internal static Eoc ReadEoc(DbDataReader row) => new()
    {
        EocId = Convert.ToInt32(row["EocId"]),
        EocNumber = Text(row["EocNumber"]),
        CreatedById = Text(row["CreatedById"]),
        Requestor = Text(row["Requestor"]),
        MemberId = Text(row["MemberId"]),
        HcsId = Text(row["HcsId"]),
        PharmacyId = Text(row["PharmacyId"]),
        PrescriberId = Text(row["PrescriberId"]),
        ProviderId = Text(row["ProviderId"]),
        Urgency = Text(row["Urgency"]),
        Description = Text(row["Description"]),
        Quantity = Amount(row["Quantity"]),
        DaysSupply = Number(row["DaysSupply"]),
        Dosage = Text(row["Dosage"]),
        Unit = Number(row["Unit"]),
        UntilDate = Date(row["UntilDate"]),
        DateOfService = Date(row["DateOfService"]),
        EndDateOfService = Date(row["EndDateOfService"]),
        PatientResidencyCode = Text(row["PatientResidencyCode"]),
        CreatedAt = Timestamp(row["CreatedAt"]),
        UpdatedAt = Timestamp(row["UpdatedAt"]),
        EocSource = Text(row["EocSource"]),
        BenefitType = Text(row["BenefitType"])
    };

    internal static Patient ReadPatient(DbDataReader row) => new()
    {
        PatientId = Convert.ToInt32(row["PatientId"]),
        MemberId = Text(row["MemberId"]),
        FirstName = Text(row["FirstName"]),
        LastName = Text(row["LastName"]),
        Dob = Date(row["Dob"]),
        Gender = Text(row["Gender"]),
        Address = Text(row["Address"]),
        Country = Text(row["Country"]),
        City = Text(row["City"]),
        State = Text(row["State"]),
        ZipCode = Text(row["ZipCode"]),
        DateOfService = Date(row["DateOfService"]),
        MobileNumber = Text(row["MobileNumber"]),
        Email = Text(row["Email"])
    };

    internal static Hcs ReadHcs(DbDataReader row) => new()
    {
        HcsId = Text(row["HcsId"]),
        DrugNdcId = Text(row["DrugNdcId"]),
        DrugName = Text(row["DrugName"]),
        HcpcsOrCptCode = Text(row["HcpcsOrCptCode"]),
        Product = Text(row["Product"])
    };

    internal static Pharmacy ReadPharmacy(DbDataReader row) => new()
    {
        PharmacyId = Text(row["PharmacyId"]),
        Npi = Text(row["Npi"]),
        PharmacyName = Text(row["PharmacyName"]),
        PhoneNumber = Text(row["PhoneNumber"]),
        FaxNumber = Text(row["FaxNumber"]),
        Address = Text(row["Address"]),
        City = Text(row["City"]),
        State = Text(row["State"]),
        ZipCode = Text(row["ZipCode"])
    };

    internal static Prescriber ReadPrescriber(DbDataReader row) => new()
    {
        PrescriberId = Text(row["PrescriberId"]),
        FirstName = Text(row["FirstName"]),
        LastName = Text(row["LastName"]),
        Gender = Text(row["Gender"]),
        Npi = Text(row["Npi"]),
        Dea = Text(row["Dea"]),
        Tin = Text(row["Tin"]),
        Address = Text(row["Address"]),
        City = Text(row["City"]),
        State = Text(row["State"]),
        ZipCode = Text(row["ZipCode"]),
        PhoneNumber = Text(row["PhoneNumber"]),
        FaxNumber = Text(row["FaxNumber"])
    };

    private static string? Text(object value) =>
        value is DBNull ? null : Convert.ToString(value, CultureInfo.InvariantCulture);

    private static int? Number(object value) =>
        value is DBNull ? null : Convert.ToInt32(value);

    private static decimal? Amount(object value) =>
        value is DBNull ? null : Convert.ToDecimal(value, CultureInfo.InvariantCulture);

    private static DateTime? Timestamp(object value) =>
        value is DBNull ? null : (DateTime)value;

    private static DateOnly? Date(object value) => value switch
    {
        DBNull => null,
        DateOnly date => date,
        _ => DateOnly.FromDateTime((DateTime)value)
    };
}
