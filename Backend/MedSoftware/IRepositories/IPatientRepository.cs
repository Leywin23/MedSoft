using MedSoftware.Dtos.PatientDtos;
using MedSoftware.Models;

namespace MedSoftware.IRepositories
{
    public interface IPatientRepository
    {
        Task<IEnumerable<Patient>> GetAllAsync();
        Task<Patient?> GetPatientAsync(Guid id);
        Task<Patient> AddPatientAsync(Patient patient);
        Task<Patient?> UpdatePatientAsync(Guid id, UpdatePatientDto dto);
        Task DeletePatientAsync(Guid id);
    }
}