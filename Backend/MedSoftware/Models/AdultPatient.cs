namespace MedSoftware.Models
{
    public class AdultPatient : Patient
    {
        public bool GuardianRequired => false;
    }
}
