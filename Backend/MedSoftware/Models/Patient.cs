using MedSoftware.Statuses;

namespace MedSoftware.Models
{
    public class Patient
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Pesel { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public PatientStatus Status { get; set; }   
    }
};

     
