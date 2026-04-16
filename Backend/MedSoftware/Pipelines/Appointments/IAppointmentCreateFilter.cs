using MedSoftware.Common;

namespace MedSoftware.Pipelines.Appointments
{
    public interface IAppointmentCreateFilter
    {
        Task<Result> ExecuteAsync(AppointmentCreatePipelineContext context, CancellationToken cancellationToken = default);
    }
}
