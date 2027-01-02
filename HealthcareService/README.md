# BL-14 · Healthcare Service drug and service search

**FR-04** covers the Drug tab in Step 3 of Healthcare Service selection. The endpoint searches a SQL Server catalog and returns a page of matching packages and service details. It does not attach a result to a case, save a prescription, or change benefit routing.

**Database access** — The only catalog call is [dbo.usp_SearchHealthcareServices](#stored-procedure-definition). The API uses the ADO.NET SQL Server driver, `Microsoft.Data.SqlClient`, with `CommandType.StoredProcedure`. SQL Server handles all joins, filtering, ordering and paging. See [Procedure deployment](#procedure-deployment) before connecting the API to a catalog.

## Quick start

Run these PowerShell commands from the `HealthcareService` directory containing this README. Use a .NET SDK that supports `net10.0` and the .NET 10 ASP.NET Core runtime. Restore requires access to the project's NuGet dependencies or a populated package cache.

```powershell
dotnet restore .\HealthcareService.API\HealthcareService.API.csproj
dotnet build .\HealthcareService.API\HealthcareService.API.csproj --no-restore
dotnet run --project .\HealthcareService.API\HealthcareService.API.csproj --launch-profile http
```

| Local resource | Address |
| --- | --- |
| Search (POST) | `http://localhost:8080/api/healthcare-service/search` |
| Development OpenAPI document | `http://localhost:8080/openapi/v1.json` |

The [HTTP launch profile](HealthcareService.API/Properties/launchSettings.json) and [default application settings](HealthcareService.API/appsettings.json) use `http://localhost:8080`. The OpenAPI document is available in Development.

### Connecting to the catalog

The API reads `ConnectionStrings:HealthcarePABen` through ASP.NET Core configuration. The corresponding environment variable is `ConnectionStrings__HealthcarePABen`. Have your environment or secret manager supply the connection string before starting the API. Keep credentials out of source files and logs.

Deploy the procedure once in the configured database. That database must contain the catalog tables and records described below. The backend does not create tables, apply migrations, or seed the catalog.

Without a connection string, the API still starts and validates requests. A valid search returns HTTP 503 until a connection is available.

## Search API

Send `POST /api/healthcare-service/search` with `Content-Type: application/json`.

### Input rules

**All six search fields are mandatory.** The API trims each value and rejects omitted, null, empty or whitespace-only fields with HTTP 400. The service name must contain at least four characters after trimming. Both toggles and paging settings are optional.

| JSON property | Type | Rule and behavior |
| --- | --- | --- |
| `healthcareServiceName` | required string | 4–255 characters. Matches a substring of the service name or drug name. |
| `ndc` | required string | 1–20 characters. Matches the package NDC. |
| `gcn` | required string | 1–50 characters. Matches GCN. |
| `gcnSeqNo` | required string | 1–50 characters. Matches GCN sequence number. |
| `gpi` | required string | 1–50 characters. Matches GPI. |
| `hcpcsCptCode` | required string | 1–50 characters. Matches any of the combined HCS code, HCPCS code, or CPT code. |
| `dispenseAsWritten` | boolean | Defaults to `false`. Returned with the page as a selection preference. |
| `includeRepackagedNdcs` | boolean | Defaults to `false`. When enabled, also returns packages marked as repackaged. |
| `pageNumber` | integer | Defaults to 1. Accepted range is 1–21,474,836 to keep the row offset within a 32-bit integer. |
| `pageSize` | integer | Defaults to 25. Accepted range is 1–100. |

**Matching decisions.** All six criteria must match the same result. Codes use equality and retain leading zeros. Send them as JSON strings. The API does not strip hyphens or convert code formats. SQL Server collation determines case and accent sensitivity. FR-04 does not specify these matching details.

**Toggle behavior.** With repackaging disabled, only rows explicitly marked `IsRepackaged = true` are excluded. Unknown values remain eligible. The supplied schema has no Dispense as Written field or brand substitution rule. Changing that toggle leaves the matching rows unchanged. Neither flag is saved by search.

### Response fields

HTTP 200 returns an object containing `items`, `pageNumber`, `pageSize`, `hasMore`, `dispenseAsWritten` and `includeRepackagedNdcs`. Each item has the following fields.

| Group | JSON properties |
| --- | --- |
| Identifiers | `drugId`, `drugNdcId`, `drugCodeId`, `hcsId` |
| Service and drug | `product`, `healthcareServiceName`, `drugName`, `strength`, `drugClassName`, `dosageFormName` |
| Package | `ndc`, `casePack`, `packageSize`, `packageDescription`, `ndcStatus`, `obsoleteDate`, `isRepackaged` |
| Codes | `gcn`, `gcnSeqNo`, `gpi`, `hcpcsOrCptCode`, `hcpcsCode`, `cptCode` |
| Code history | `codeStatus`, `activeDate`, `inactiveDate` |

The required item fields are `drugId`, `drugNdcId`, `healthcareServiceName`, `drugName`, and `ndc`. Other fields can be null. Dates use `YYYY-MM-DD`. Package size is text and can include units. `casePack` is an integer. `isRepackaged` is a nullable boolean.

### Paging and result handling

- Results are ordered by healthcare service name, NDC, then HCS ID. The query asks for one extra row to detect another page. The API removes the extra row before responding.
- While `hasMore` is true, increment `pageNumber` and keep the same criteria and page size. Restart at page 1 when the criteria change. The response does not include a total count.
- A valid search with no matches returns HTTP 200 with `items: []` and `hasMore: false`.
- An obsolete package can appear in the results. Package status and code status describe different records. The search does not impose an active-only filter.
- Cancel leaves the search screen. A client may abort an outstanding HTTP request. The controller passes the cancellation token through the connection, command and reader operations. There is no separate cancel endpoint or saved search state.

### Errors

| HTTP status | Cause | Client action |
| --- | --- | --- |
| 400 | Missing criteria, invalid name or code length, invalid paging, or incompatible JSON types | Read the validation problem's `errors` object, correct the request and resubmit. |
| 503 | Missing catalog connection or a handled SQL Server exception | Treat the catalog as unavailable. Check configuration, SQL connectivity and permissions. |

The 503 problem title is `The healthcare service catalog is unavailable.` The SQL implementation logs a missing connection setting or the SQL error number. The controller does not return SQL exception details to the client.

## Code structure

This feature runs in the `HealthcareService.API` host. The separate `HealthcarePABen` host in the solution is outside this request path.

| File | Responsibility |
| --- | --- |
| [API startup](HealthcareService.API/Program.cs) | Registers controllers, OpenAPI and the scoped implementation of `IDrugSearch`. |
| [DrugSearchController.cs](HealthcareService.API/DrugSearchController.cs) | Receives the POST request, forwards cancellation, and returns success or a catalog problem. |
| [DrugSearchRequest.cs](HealthcareService.Application/DrugSearchRequest.cs) | Normalizes input and implements required-field, length and paging validation. |
| [DrugSearch.cs](HealthcareService.Application/DrugSearch.cs) | Defines the search interface, the unavailable error and the paged response with its look-ahead row removed. |
| [DrugSearchResult.cs](HealthcareService.Domain/DrugSearchResult.cs) | Defines the 26 fields in each result item and their nullability. |
| [stored procedure definition](#stored-procedure-definition) | Defines the stored procedure, validates search criteria and returns a page with one look-ahead row when available. |
| [SqlDrugSearch.cs](HealthcareService.Infrastructure/SqlDrugSearch.cs) | Checks configuration, binds typed parameters, calls the stored procedure asynchronously, maps the result and handles SQL errors. |

## Database access

1. ASP.NET Core validates the bound request. Invalid input stops at the API boundary.
2. `SqlDrugSearch.SearchAsync` reads the configured connection string and creates a SQL Server connection for this request.
3. `CreateCommand` selects `dbo.usp_SearchHealthcareServices` with `CommandType.StoredProcedure` and binds nine input parameters. All six required text fields are passed as trimmed strings.
4. The procedure searches the catalog and returns one result set containing up to `pageSize + 1` rows. It uses `CHARINDEX` for literal name matching, including names containing SQL wildcard characters.
5. `ReadRow` maps the named columns into `DrugSearchResult`. `DrugSearchResponse.FromPage` removes the extra row, sets `hasMore` and includes both request flags. The reader, command and connection are disposed after the operation.

The API issues no inline SQL and has no fallback to direct table queries. It does not deploy the procedure at startup.

### Procedure parameters

| SQL input | SQL type | API source or default |
| --- | --- | --- |
| `@HealthcareServiceName` | `nvarchar(255)` | `healthcareServiceName` (required) |
| `@Ndc` | `varchar(20)` | `ndc` (required) |
| `@Gcn` | `varchar(50)` | `gcn` (required) |
| `@GcnSeqNo` | `varchar(50)` | `gcnSeqNo` (required) |
| `@Gpi` | `varchar(50)` | `gpi` (required) |
| `@HcpcsCptCode` | `nvarchar(50)` | `hcpcsCptCode` (required) |
| `@IncludeRepackagedNdcs` | `bit` | `includeRepackagedNdcs`, default 0 |
| `@PageNumber` | `int` | `pageNumber`, default 1 |
| `@PageSize` | `int` | `pageSize`, default 25 |

`dispenseAsWritten` remains an API response preference because the schema provides no corresponding catalog filter. The procedure accepts only the values it uses.

### Table and field mapping

| SQL Server table | Join and returned data |
| --- | --- |
| `dbo.DrugNdc` | Starting table. Supplies `DrugNdcId`, `Ndc`, `CasePack`, `PackageSize`, `PackageDescription`, `NdcStatus`, `ObsoleteDate` and `IsRepackaged`. |
| `dbo.Drug` | Required match on `DrugId`. Supplies `DrugId`, `DrugName`, `Strength` and the class and dosage form references. |
| `dbo.Hcs` | Optional match on `DrugNdcId`. Supplies `HcsId`, `Product`, the service name from `DrugName` and the combined code from `HcpcsOrCptCode`. |
| `dbo.DrugCode` | Required match on both package `DrugCodeId` and drug `DrugId`. Supplies `DrugCodeId`, `Gcn`, `GcnSeqNo`, `Gpi`, `HcpcsCode` and `CptCode`. |
| `dbo.DrugClass` | Optional match through `Drug.DrugClassId`. Supplies `DrugClassName`. |
| `dbo.DosageForm` | Optional match through `Drug.DosageFormId`. Supplies `DosageFormName`. |
| `dbo.DrugCodeStatusHistory` | Selects at most one row for the package's drug code. Supplies `CodeStatus`, `ActiveDate` and `InactiveDate`. |

**Fallbacks and row identity**

- `healthcareServiceName` uses `Hcs.DrugName` when present and otherwise uses `Drug.DrugName`. The separate `drugName` always comes from `Drug`.
- `hcpcsOrCptCode` uses the first non-null value in this order — `Hcs.HcpcsOrCptCode`, `DrugCode.HcpcsCode`, `DrugCode.CptCode`. The individual code fields remain available even when the combined field displays a different value.
- An NDC without an HCS record remains searchable. Multiple HCS records for one NDC can produce multiple results. Use `drugNdcId` together with `hcsId` to distinguish them.
- Packages without a linked drug code cannot match all six criteria. The query does not borrow codes from another package.
- History selection uses descending `ActiveDate`, then descending `InactiveDate`, then descending `DrugCodeStatusHistoryId`. This is the most recent row by those sort keys. It does not calculate eligibility on a date of service.

## Procedure deployment

The database deployment step is separate from building and starting the backend.

1. Select the target SQL Server database that contains the seven catalog tables. In the supplied schema this is `HealthcarePABen`. Confirm the target before running any script.
2. Use the deployment account to run the [stored procedure definition](#stored-procedure-definition). The script uses `CREATE OR ALTER PROCEDURE`. It creates or updates only `dbo.usp_SearchHealthcareServices` in the selected database.
3. Give the API identity permission to execute this procedure. Have the database team verify the ownership chain using the application identity. The API itself never requests table reads directly.
4. Set the connection configuration and start the rebuilt API. An already running instance must be restarted to pick up the new code.

### Stored procedure definition

Copy this entire SQL block into SQL Server Management Studio and run it in the selected catalog database.

```sql
-- Deploy in the database containing dbo.DrugNdc and the related catalog tables.
CREATE OR ALTER PROCEDURE dbo.usp_SearchHealthcareServices
    @HealthcareServiceName nvarchar(255),
    @Ndc varchar(20),
    @Gcn varchar(50),
    @GcnSeqNo varchar(50),
    @Gpi varchar(50),
    @HcpcsCptCode nvarchar(50),
    @IncludeRepackagedNdcs bit = 0,
    @PageNumber int = 1,
    @PageSize int = 25
AS
BEGIN
    SET NOCOUNT ON;

    SET @HealthcareServiceName = NULLIF(LTRIM(RTRIM(@HealthcareServiceName)), N'');
    SET @Ndc = NULLIF(LTRIM(RTRIM(@Ndc)), '');
    SET @Gcn = NULLIF(LTRIM(RTRIM(@Gcn)), '');
    SET @GcnSeqNo = NULLIF(LTRIM(RTRIM(@GcnSeqNo)), '');
    SET @Gpi = NULLIF(LTRIM(RTRIM(@Gpi)), '');
    SET @HcpcsCptCode = NULLIF(LTRIM(RTRIM(@HcpcsCptCode)), N'');

    IF @HealthcareServiceName IS NULL OR @Ndc IS NULL OR @Gcn IS NULL
        OR @GcnSeqNo IS NULL OR @Gpi IS NULL OR @HcpcsCptCode IS NULL
        THROW 50001, 'All six search fields are required.', 1;

    IF LEN(@HealthcareServiceName) < 4
        THROW 50002, 'Healthcare Service Name must contain at least 4 characters.', 1;

    IF @PageNumber IS NULL OR @PageNumber NOT BETWEEN 1 AND 21474836
        OR @PageSize IS NULL OR @PageSize NOT BETWEEN 1 AND 100
        THROW 50003, 'Invalid page number or page size.', 1;

    -- Return one extra row so the API can report hasMore without a separate count.
    DECLARE @Offset bigint = (CONVERT(bigint, @PageNumber) - 1) * @PageSize;
    DECLARE @Fetch int = @PageSize + 1;

    SELECT d.DrugId, n.DrugNdcId, c.DrugCodeId, h.HcsId, h.Product,
           COALESCE(h.DrugName, d.DrugName) AS HealthcareServiceName,
           d.DrugName, d.Strength, dc.DrugClassName, f.DosageFormName,
           n.Ndc, n.CasePack, n.PackageSize, n.PackageDescription,
           n.NdcStatus, n.ObsoleteDate, n.IsRepackaged,
           c.Gcn, c.GcnSeqNo, c.Gpi,
           COALESCE(h.HcpcsOrCptCode, c.HcpcsCode, c.CptCode) AS HcpcsOrCptCode,
           c.HcpcsCode, c.CptCode, s.CodeStatus, s.ActiveDate, s.InactiveDate
    FROM dbo.DrugNdc AS n
    INNER JOIN dbo.Drug AS d ON d.DrugId = n.DrugId
    LEFT JOIN dbo.Hcs AS h ON h.DrugNdcId = n.DrugNdcId
    INNER JOIN dbo.DrugCode AS c ON c.DrugCodeId = n.DrugCodeId AND c.DrugId = d.DrugId
    LEFT JOIN dbo.DrugClass AS dc ON dc.DrugClassId = d.DrugClassId
    LEFT JOIN dbo.DosageForm AS f ON f.DosageFormId = d.DosageFormId
    OUTER APPLY (
        SELECT TOP (1) history.CodeStatus, history.ActiveDate, history.InactiveDate
        FROM dbo.DrugCodeStatusHistory AS history
        WHERE history.DrugCodeId = c.DrugCodeId
        ORDER BY history.ActiveDate DESC, history.InactiveDate DESC, history.DrugCodeStatusHistoryId DESC
    ) AS s
    WHERE (@IncludeRepackagedNdcs = 1 OR n.IsRepackaged = 0 OR n.IsRepackaged IS NULL)
      AND (CHARINDEX(@HealthcareServiceName, h.DrugName) > 0
           OR CHARINDEX(@HealthcareServiceName, d.DrugName) > 0)
      AND n.Ndc = @Ndc
      AND c.Gcn = @Gcn
      AND c.GcnSeqNo = @GcnSeqNo
      AND c.Gpi = @Gpi
      AND (h.HcpcsOrCptCode = @HcpcsCptCode
           OR c.HcpcsCode = @HcpcsCptCode OR c.CptCode = @HcpcsCptCode)
    ORDER BY HealthcareServiceName, n.Ndc, h.HcsId
    OFFSET @Offset ROWS FETCH NEXT @Fetch ROWS ONLY;
END;
GO
```

A direct procedure call can return one extra row for paging. The API removes that row and sets `hasMore`. The procedure raises error 50001 for a null or blank required value, 50002 for a short name and 50003 for invalid paging.
