using MedSoftware.Common;
using MedSoftware.IRepositories;

namespace MedSoftware.Pipelines.Appointments
{
    public class DateInFutureFilter : IAppointmentCreateFilter
    {
        private readonly IAppointmentRepository _appointmentRepository;

        public DateInFutureFilter(IAppointmentRepository appointmentRepository)
        {
            _appointmentRepository = appointmentRepository;
        }

        public Task<Result> ExecuteAsync(AppointmentCreatePipelineContext context, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(context.Dto.Date <= DateTime.Now
                ? Result.BadRequest("Appointment date must be in the future.")
                : Result.Success());
        }
    }
}
