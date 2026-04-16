using MedSoftware.Common;
using MedSoftware.Dtos.AppointmentDtos;

namespace MedSoftware.IServices
{
    public interface IAppointmentService
    {
        Task<Result<IEnumerable<AppointmentResponseDto>>> GetAllAsync();
        Task<Result<AppointmentResponseDto>> GetAppointmentAsync(Guid id);
        Task<Result<AppointmentResponseDto>> CreateAppointmentAsync(CreateAppointmentDto dto);
        Task<Result<AppointmentResponseDto>> UpdateAppointmentAsync(Guid id, UpdateAppointmentDto dto);
        Task<Result> DeleteAppointmentAsync(Guid id);
    }
}