using MedSoftware.Dtos.PatientDtos;
using MedSoftware.Models;

namespace MedSoftware.Mappers
{
    public static class PatientMappers
    {
        public static PatientResponseDto MapToResponseDto(this Patient patient)
        {
            var dto =  new PatientResponseDto
            {
                Id = patient.Id,
                FirstName = patient.FirstName,
                LastName = patient.LastName,
                Pesel = patient.Pesel,
                DateOfBirth = patient.DateOfBirth,
                Status = patient.Status.DisplayStatus,
            };

            if (patient is ChildPatient child)
            {
                dto.IsChild = true;
                dto.GuardianName = child.GuardianName;
                dto.GuardianPhone = child.GuardianPhone;
            }
            return dto;
        }
    }
}
