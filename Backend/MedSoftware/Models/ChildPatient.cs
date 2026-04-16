namespace MedSoftware.Models
{
    public class ChildPatient: Patient
    {
        public bool GuardianRequired => true;
        public string? GuardianName { get; set; }
        public string? GuardianPhone { get; set; }

    }
}
