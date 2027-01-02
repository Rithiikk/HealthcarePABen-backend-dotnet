# EOCService status bar

Each dropdown makes one GET request using the primary key of its own table. Each request calls one SQL Server stored procedure and returns one record. A patient, HCS, pharmacy or prescriber lookup can run before an EOC exists.

## Local API

The HTTP launch profile listens at `http://localhost:8080`. Replace the final segment in each example with the selected record's ID. No request body is needed.

| Dropdown | Path parameter | SQL type | Example GET URL |
| --- | --- | --- | --- |
| EOC | `EocId` | `INT` | `http://localhost:8080/api/status-bar/eoc/1` |
| Patient | `PatientId` | `INT` | `http://localhost:8080/api/status-bar/patient/2` |
| HCS | `HcsId` | `NVARCHAR(100)` | `http://localhost:8080/api/status-bar/hcs/HCS1001` |
| Pharmacy | `PharmacyId` | `NVARCHAR(100)` | `http://localhost:8080/api/status-bar/pharmacy/PHM1001` |
| Prescriber | `PrescriberId` | `NVARCHAR(100)` | `http://localhost:8080/api/status-bar/prescriber/PRS1001` |

**Patient lookup** uses the integer `dbo.Patient.PatientId`. The patient selection must supply this value. The EOC table stores `MemberId`, which links to the separate unique `dbo.Patient.MemberId` field. The EOC response alone does not provide `PatientId`. Never substitute `MemberId` or assume that patient and EOC identity values are equal.

The EOC lookup uses `EocId`. The display number `EocNumber` is a separate field. The three text keys should be sent exactly as stored, with the ID URL-encoded as a single path segment.

### Migrating callers

Replace the old `/api/eocs/{eocId}/status-bar/...` URLs with the routes in the table. If the user has not selected a record yet, skip the request for that dropdown. Use the new procedures below in place of the shared five-result-set procedure.

Responses contain one object with camel-case JSON fields. Dates use `yyyy-MM-dd`. Creation and update timestamps include the time. SQL nulls become JSON `null`.

The supplied `HealthcarePABen` script defines 23 EOC fields, 14 patient fields, 5 HCS fields, 9 pharmacy fields and 13 prescriber fields. The earlier patient fields `HomePhone`, `WorkPhone`, `Fax`, `MemberSignatureDate` and `MemberPrimaryCardholderName` are absent from this script and have been removed from the patient response.

| HTTP status | Meaning |
| --- | --- |
| 200 | The requested record was found. |
| 400 | The integer ID is invalid or nonpositive, or the text ID is blank or longer than 100 characters. |
| 404 | The ID does not match a record, or the route is missing. |
| 500 | The database call failed, the returned ID differs, or the procedure returned unexpected rows or result sets. |
| 503 | The EOC database connection string is missing. |

## How a request works

For `GET /api/status-bar/patient/2`, ASP.NET Core binds `PatientId` to the integer 2. The repository opens a request-scoped SQL connection and calls `dbo.usp_GetPatientDetails` with `@PatientId = 2`. The mapper reads the patient columns by name. The repository verifies that the returned patient ID is 2. The API returns the patient with `Cache-Control: no-store`. No EOC query or join is needed.

| File | Responsibility |
| --- | --- |
| [API/Program.cs](EOCService.API/Program.cs) | Registers dependencies and OpenAPI, declares the five paths, validates IDs and returns HTTP responses. |
| [API/appsettings.json](EOCService.API/appsettings.json) | Defines the connection string key and five procedure names. |
| [API/Properties/launchSettings.json](EOCService.API/Properties/launchSettings.json) | Sets the local HTTP port to 8080. |
| [API/EOCService.API.http](EOCService.API/EOCService.API.http) | Contains five independent example requests with named ID variables. |
| [Application/IEocStatusBarRepository.cs](EOCService.Application/IEocStatusBarRepository.cs) | Declares a typed lookup method for each dropdown. |
| [Domain](EOCService.Domain/) | Contains the Eoc, Patient, Hcs, Pharmacy and Prescriber response models. |
| [Infrastructure/StatusBarProcedures.cs](EOCService.Infrastructure/StatusBarProcedures.cs) | Holds the procedure names configured by the host. |
| [Infrastructure/EocStatusBarRepository.cs](EOCService.Infrastructure/EocStatusBarRepository.cs) | Uses ADO.NET and Microsoft.Data.SqlClient with one typed parameter per command. |
| [Infrastructure/StatusBarMapper.cs](EOCService.Infrastructure/StatusBarMapper.cs) | Converts SQL columns to model properties. |
| [Tests](EOCService.Tests/) | Tests HTTP requests, OpenAPI, SQL command parameters, mapping and validation with in-memory results. |

## Run locally

Use the .NET 11 SDK from the folder containing `EOCService.slnx`. The tests do not require SQL Server.

```powershell
dotnet test .\EOCService.slnx --configuration Release
```

For live reads, install the five stored procedures in the target database and grant the application identity permission to execute them. Supply `ConnectionStrings__EocDb` through the host environment or a secret store. Keep credentials out of source control. The following PowerShell example uses Windows authentication.

```powershell
$env:ConnectionStrings__EocDb = 'Server=YOUR_SERVER;Database=HealthcarePABen;Integrated Security=True;Encrypt=True;TrustServerCertificate=False'
dotnet run --project .\EOCService.API --launch-profile http
```

Open [the development OpenAPI document](http://localhost:8080/openapi/v1.json) or use the [HTTP requests](EOCService.API/EOCService.API.http). Use the local HTTP profile only for development. The API has no built-in authentication or record-level authorization. Enforce both and use encrypted transport before serving real patient records.

## SQL Server procedures

The table and column names below come from the supplied database script. The procedure names are the defaults configured in this project. To override a name, set the corresponding environment variable, for example `StoredProcedures__GetPatientDetails`.

Review the target database and existing definitions before running this script in SQL Server Management Studio. `CREATE OR ALTER` creates or updates these procedures. The API does not execute this deployment script. Each procedure should return one result set containing zero or one row.

```sql
USE [HealthcarePABen];
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_GetEocDetails]
    @EocId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        [EocId], [EocNumber], [CreatedById], [Requestor],
        [MemberId], [HcsId], [PharmacyId], [PrescriberId],
        [ProviderId], [Urgency], [Description], [Quantity],
        [DaysSupply], [Dosage], [Unit], [UntilDate],
        [DateOfService], [EndDateOfService], [PatientResidencyCode], [CreatedAt],
        [UpdatedAt], [EocSource], [BenefitType]
    FROM [dbo].[Eoc]
    WHERE [EocId] = @EocId;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_GetPatientDetails]
    @PatientId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        [PatientId], [MemberId], [FirstName], [LastName],
        [Dob], [Gender], [Address], [Country],
        [City], [State], [ZipCode], [DateOfService],
        [MobileNumber], [Email]
    FROM [dbo].[Patient]
    WHERE [PatientId] = @PatientId;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_GetHcsDetails]
    @HcsId NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        [HcsId], [DrugNdcId], [DrugName], [HcpcsOrCptCode],
        [Product]
    FROM [dbo].[Hcs]
    WHERE [HcsId] = @HcsId;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_GetPharmacyDetails]
    @PharmacyId NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        [PharmacyId], [Npi], [PharmacyName], [PhoneNumber],
        [FaxNumber], [Address], [City], [State],
        [ZipCode]
    FROM [dbo].[Pharmacy]
    WHERE [PharmacyId] = @PharmacyId;
END;
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_GetPrescriberDetails]
    @PrescriberId NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        [PrescriberId], [FirstName], [LastName], [Gender],
        [Npi], [Dea], [Tin], [Address],
        [City], [State], [ZipCode], [PhoneNumber],
        [FaxNumber]
    FROM [dbo].[Prescriber]
    WHERE [PrescriberId] = @PrescriberId;
END;
GO
```

### Example database calls

```sql
EXEC [dbo].[usp_GetEocDetails] @EocId = 1;
EXEC [dbo].[usp_GetPatientDetails] @PatientId = 2;
EXEC [dbo].[usp_GetHcsDetails] @HcsId = N'HCS1001';
EXEC [dbo].[usp_GetPharmacyDetails] @PharmacyId = N'PHM1001';
EXEC [dbo].[usp_GetPrescriberDetails] @PrescriberId = N'PRS1001';
```
