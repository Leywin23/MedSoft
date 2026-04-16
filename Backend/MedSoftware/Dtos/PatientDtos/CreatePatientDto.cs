namespace MedSoftware.Dtos.PatientDtos
{
    public class CreatePatientDto
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Pesel { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public string? GuardianName { get; set; }
        public string? GuardianPhone { get; set; }
    }
}
