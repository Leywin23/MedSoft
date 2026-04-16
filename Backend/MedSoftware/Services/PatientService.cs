using MedSoftware.Common;
using MedSoftware.Dtos.PatientDtos;
using MedSoftware.Factories;
using MedSoftware.IRepositories;
using MedSoftware.IServices;
using MedSoftware.Mappers;

namespace MedSoftware.Services
{
    public class PatientService : IPatientService
    {
        private readonly IPatientRepository _patientRepository;
        private readonly IAppointmentRepository _appointmentRepository;

        public PatientService(
            IPatientRepository patientRepository,
            IAppointmentRepository appointmentRepository)
        {
            _patientRepository = patientRepository;
            _appointmentRepository = appointmentRepository;
        }

        public async Task<Result<IEnumerable<PatientResponseDto>>> GetAllAsync()
        {
            var patients = await _patientRepository.GetAllAsync();
            var dtos = patients.Select(p => p.MapToResponseDto());

            return Result<IEnumerable<PatientResponseDto>>.Success(dtos);
        }

        public async Task<Result<PatientResponseDto>> GetPatientAsync(Guid id)
        {
            var patient = await _patientRepository.GetPatientAsync(id);

            if (patient == null)
                return Result<PatientResponseDto>.NotFound($"Patient with id {id} not found.");

            return Result<PatientResponseDto>.Success(patient.MapToResponseDto());
        }

        public async Task<Result<PatientResponseDto>> CreatePatientAsync(CreatePatientDto dto)
        {
            var allPatients = await _patientRepository.GetAllAsync();
            var peselExists = allPatients.Any(p => p.Pesel == dto.Pesel);

            if (peselExists)
                return Result<PatientResponseDto>.Conflict($"Patient with PESEL {dto.Pesel} already exists.");

            if (dto.DateOfBirth > DateOnly.FromDateTime(DateTime.Today))
                return Result<PatientResponseDto>.BadRequest("Date of birth cannot be in the future.");

            var patientResult = PatientFactory.CreatePatient(
                dto.FirstName,
                dto.LastName,
                dto.Pesel,
                dto.DateOfBirth,
                dto.GuardianName,
                dto.GuardianPhone
            );

            if (!patientResult.IsSuccess)
            {
                var errorMessage = patientResult.Error ?? "Failed to create patient.";
                return Result<PatientResponseDto>.BadRequest(errorMessage);
            }

            if (patientResult.Value == null)
            {
                return Result<PatientResponseDto>.Failure(
                    "Patient creation failed unexpectedly. Value is null despite success status.",
                    500
                );
            }

            var patient = patientResult.Value;
            await _patientRepository.AddPatientAsync(patient);

            return Result<PatientResponseDto>.Success(patient.MapToResponseDto());
        }

        public async Task<Result> DeletePatientAsync(Guid id)
        {
            var patient = await _patientRepository.GetPatientAsync(id);

            if (patient == null)
                return Result.NotFound($"Patient with id {id} not found.");

            var appointments = await _appointmentRepository.GetAllAsync();
            var hasFutureAppointments = appointments.Any(a => a.PatientId == id && a.Date > DateTime.Now);

            if (hasFutureAppointments)
            {
                return Result.BadRequest(
                    "Cannot delete patient with scheduled appointments. Please cancel or complete all appointments first.");
            }

            await _patientRepository.DeletePatientAsync(id);
            return Result.Success();
        }

        public async Task<Result<PatientResponseDto>> UpdatePatientAsync(Guid id, UpdatePatientDto dto)
        {
            var patient = await _patientRepository.GetPatientAsync(id);

            if (patient == null)
                return Result<PatientResponseDto>.NotFound($"Patient with id {id} not found.");

            if (dto.Pesel != null)
            {
                var allPatients = await _patientRepository.GetAllAsync();
                var peselExists = allPatients.Any(p => p.Pesel == dto.Pesel && p.Id != id);

                if (peselExists)
                    return Result<PatientResponseDto>.Conflict($"Patient with PESEL {dto.Pesel} already exists.");
            }

            if (dto.DateOfBirth.HasValue && dto.DateOfBirth > DateOnly.FromDateTime(DateTime.Today))
                return Result<PatientResponseDto>.BadRequest("Date of birth cannot be in the future.");

            var updatedPatient = await _patientRepository.UpdatePatientAsync(id, dto);

            if (updatedPatient == null)
            {
                return Result<PatientResponseDto>.NotFound(
                    $"Failed to update patient with id {id}. Patient may have been deleted."
                );
            }

            return Result<PatientResponseDto>.Success(updatedPatient.MapToResponseDto());
        }
    }
}