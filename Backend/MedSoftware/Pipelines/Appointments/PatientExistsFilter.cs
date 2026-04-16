using MedSoftware.Common;
using MedSoftware.IRepositories;

namespace MedSoftware.Pipelines.Appointments
{
    public class PatientExistsFilter : IAppointmentCreateFilter
    {
        private readonly IPatientRepository _patientRepository;

        public PatientExistsFilter(IPatientRepository patientRepository)
        {
            _patientRepository = patientRepository;
        }

        public async Task<Result> ExecuteAsync(AppointmentCreatePipelineContext context, CancellationToken cancellationToken = default)
        {
            var patient = await _patientRepository.GetPatientAsync(context.Dto.PatientId);
            return patient is null
                ? Result.NotFound($"Patient with id {context.Dto.PatientId} not found.")
                : Result.Success();
        }
    }
}
