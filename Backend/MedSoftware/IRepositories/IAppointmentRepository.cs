using MedSoftware.Dtos.AppointmentDtos;
using MedSoftware.Models;

namespace MedSoftware.IRepositories
{
    public interface IAppointmentRepository
    {
        Task<IEnumerable<Appointment>> GetAllAsync();
        Task<Appointment?> GetAppointmentAsync(Guid id);
        Task<Appointment> CreateAppointmentAsync(Appointment appointment);
        Task<Appointment?> UpdateAppointmentAsync(Guid id, UpdateAppointmentDto dto);
        Task DeleteAppointmentAsync(Guid id);
    }
}