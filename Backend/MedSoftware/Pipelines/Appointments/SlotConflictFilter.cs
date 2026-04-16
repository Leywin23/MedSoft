using MedSoftware.Common;
using MedSoftware.IRepositories;

namespace MedSoftware.Pipelines.Appointments
{
    public class SlotConflictFilter : IAppointmentCreateFilter
    {
        private readonly IAppointmentRepository _appointmentRepository;

        public SlotConflictFilter(IAppointmentRepository appointmentRepository)
        {
            _appointmentRepository = appointmentRepository;
        }

        public async Task<Result> ExecuteAsync(AppointmentCreatePipelineContext context, CancellationToken cancellationToken = default)
        {
            var appointments = await _appointmentRepository.GetAllAsync();

            var conflict = appointments.Any(a =>
                a.PatientId == context.Dto.PatientId &&
                Math.Abs((a.Date - context.Dto.Date).TotalMinutes) < 30);

            return conflict
                ? Result.Conflict("Patient already has an appointment within 30 minutes of the requested time.")
                : Result.Success();
        }
    }
}
