using MedSoftware.Statuses;

namespace MedSoftware.Models
{
    public class Appointment
    {
        public Guid Id { get; set; }
        public Guid PatientId { get; set; }
        public DateTime Date { get; set; }
        public string PractitionerName { get; set; }
        public AppointmentStatus Status { get; set; }

        public string? Notes { get; set; }
        public bool IsUrgent { get; set; }
        public string? RoomNumber { get; set; }
        public string? OnlineLink { get; set; }

        public bool IsOnline { get; set; }
    }
}
