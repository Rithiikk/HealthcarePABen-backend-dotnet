
using PatientService.Application.PatientDetails.DTOs;

namespace PatientService.Application.PatientDetails.Interfaces;

public interface IPatientSummaryService
{
    Task<PatientSummaryDto?> GetPatientSummaryAsync(string memberId);
}
