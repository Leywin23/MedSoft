using MedSoftware.Dtos.AppointmentDtos;

namespace MedSoftware.Pipelines.Appointments
{
    public sealed class AppointmentCreatePipelineContext
    {
        public required CreateAppointmentDto Dto { get; init; }
    }
}
