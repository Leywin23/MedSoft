using MedSoftware.Statuses;

namespace MedSoftware.Dtos.PatientDtos
{
    public class PatientResponseDto
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Pesel { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public string Status { get; set; } = string.Empty;
        public bool IsChild { get; set; }
        public string? GuardianName { get; set; }
        public string? GuardianPhone { get; set; }
    }
}
