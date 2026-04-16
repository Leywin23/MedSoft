using MedSoftware.Common;
using MedSoftware.Dtos.PatientDtos;

namespace MedSoftware.IServices
{
    public interface IPatientService
    {
        Task<Result<IEnumerable<PatientResponseDto>>> GetAllAsync();
        Task<Result<PatientResponseDto>> GetPatientAsync(Guid id);
        Task<Result<PatientResponseDto>> CreatePatientAsync(CreatePatientDto dto);
        Task<Result<PatientResponseDto>> UpdatePatientAsync(Guid id, UpdatePatientDto dto);
        Task<Result> DeletePatientAsync(Guid id);
    }
}