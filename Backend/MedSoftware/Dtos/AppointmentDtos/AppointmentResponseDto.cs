using MedSoftware.Statuses;

namespace MedSoftware.Dtos.AppointmentDtos
{
    public class AppointmentResponseDto
    {
        public Guid Id { get; set; }
        public Guid PatientId { get; set; }
        public DateTime Date { get; set; }
        public string PractitionerName { get; set; } = string.Empty;
        
        public string Status { get; set; } = string.Empty;
        public string? Notes { get; set; }
        public bool IsUrgent { get; set; }
        public string? RoomNumber { get; set; }
        public string? OnlineLink { get; set; }
        public bool IsOnline { get; set; }
    }
}