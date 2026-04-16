namespace MedSoftware.Dtos.PatientDtos
{
    public class UpdatePatientDto
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Pesel { get; set; }
        public DateOnly? DateOfBirth { get; set; }
    }
}
