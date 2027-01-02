using EOCService.Domain;

namespace EOCService.Application;

public interface IEocStatusBarRepository
{
    Task<Eoc?> GetEocAsync(int eocId, CancellationToken cancellationToken);
    Task<Patient?> GetPatientAsync(int patientId, CancellationToken cancellationToken);
    Task<Hcs?> GetHcsAsync(string hcsId, CancellationToken cancellationToken);
    Task<Pharmacy?> GetPharmacyAsync(string pharmacyId, CancellationToken cancellationToken);
    Task<Prescriber?> GetPrescriberAsync(string prescriberId, CancellationToken cancellationToken);
}
