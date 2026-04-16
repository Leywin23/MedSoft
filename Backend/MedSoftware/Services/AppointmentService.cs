using MedSoftware.Builders;
using MedSoftware.Common;
using MedSoftware.Dtos.AppointmentDtos;
using MedSoftware.IRepositories;
using MedSoftware.IServices;
using MedSoftware.Mappers;
using MedSoftware.Pipelines.Appointments;

namespace MedSoftware.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IAppointmentRepository _appointmentRepository;
        private readonly AppointmentCreatePipeline _appointmentCreatePipeline;

        public AppointmentService(IAppointmentRepository appointmentRepository, AppointmentCreatePipeline appointmentCreatePipeline)
        {
            _appointmentRepository = appointmentRepository;
            _appointmentCreatePipeline = appointmentCreatePipeline;
        }

        public async Task<Result<IEnumerable<AppointmentResponseDto>>> GetAllAsync()
        {
            var appointments = await _appointmentRepository.GetAllAsync();
            var dtos = appointments.Select(a => a.ToResponseDto());
            return Result<IEnumerable<AppointmentResponseDto>>.Success(dtos);
        }

        public async Task<Result<AppointmentResponseDto>> GetAppointmentAsync(Guid id)
        {
            var appointment = await _appointmentRepository.GetAppointmentAsync(id);
            
            if (appointment == null)
                return Result<AppointmentResponseDto>.NotFound($"Appointment with id {id} not found.");

            return Result<AppointmentResponseDto>.Success(appointment.ToResponseDto());
        }

        public async Task<Result<AppointmentResponseDto>> CreateAppointmentAsync(CreateAppointmentDto dto)
        {
            var validation = await _appointmentCreatePipeline.ExecuteAsync(new AppointmentCreatePipelineContext
            {
                Dto = dto
            });

            if (!validation.IsSuccess)
                return Result<AppointmentResponseDto>.Failure(validation.Error ?? "Validation failed.", validation.StatusCode);

            var builder = new AppointmentBuilder()
                .WithPatientId(dto.PatientId)
                .WithDate(dto.Date)
                .WithPractitioner(dto.PractitionerName);

            if (!string.IsNullOrWhiteSpace(dto.Notes))
                builder.WithNotes(dto.Notes);

            if (dto.IsUrgent)
                builder.AsUrgent();

            if (dto.IsOnline && !string.IsNullOrWhiteSpace(dto.OnlineLink))
                builder.AsOnline(dto.OnlineLink);
            else if (!string.IsNullOrWhiteSpace(dto.RoomNumber))
                builder.InRoom(dto.RoomNumber);

            var appointmentResult = builder.Build();

            if (!appointmentResult.IsSuccess)
            {
                var errorMessage = appointmentResult.Error ?? "Failed to create appointment.";
                return Result<AppointmentResponseDto>.BadRequest(errorMessage);
            }

            if (appointmentResult.Value == null)
            {
                return Result<AppointmentResponseDto>.Failure(
                    "Appointment creation failed unexpectedly. Value is null despite success status.",
                    500
                );
            }

            var appointment = appointmentResult.Value;
            await _appointmentRepository.CreateAppointmentAsync(appointment);

            return Result<AppointmentResponseDto>.Success(appointment.ToResponseDto());
        }

        public async Task<Result<AppointmentResponseDto>> UpdateAppointmentAsync(Guid id, UpdateAppointmentDto dto)
        {
            var existingAppointment = await _appointmentRepository.GetAppointmentAsync(id);

            if (existingAppointment == null)
                return Result<AppointmentResponseDto>.NotFound($"Appointment with id {id} not found.");

            if (dto.Date.HasValue)
            {
                if (dto.Date.Value <= DateTime.Now)
                    return Result<AppointmentResponseDto>.BadRequest("Appointment date must be in the future.");

                var appointments = await _appointmentRepository.GetAllAsync();
                var conflict = appointments.Any(a => a.PatientId == existingAppointment.PatientId
                           && a.Id != id
                           && Math.Abs((a.Date - dto.Date.Value).TotalMinutes) < 30);

                if (conflict)
                    return Result<AppointmentResponseDto>.Conflict(
                        "Patient already has an appointment within 30 minutes of the requested time.");
            }

            var updatedAppointment = await _appointmentRepository.UpdateAppointmentAsync(id, dto);

            if (updatedAppointment == null)
            {
                return Result<AppointmentResponseDto>.NotFound(
                    $"Failed to update appointment with id {id}. Appointment may have been deleted.");
            }

            return Result<AppointmentResponseDto>.Success(updatedAppointment.ToResponseDto());
        }

        public async Task<Result> DeleteAppointmentAsync(Guid id)
        {
            var appointment = await _appointmentRepository.GetAppointmentAsync(id);

            if (appointment == null)
                return Result.NotFound($"Appointment with id {id} not found.");

            await _appointmentRepository.DeleteAppointmentAsync(id);
            return Result.Success();
        }
    }
}