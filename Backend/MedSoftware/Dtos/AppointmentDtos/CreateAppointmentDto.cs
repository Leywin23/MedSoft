using System.ComponentModel.DataAnnotations;

namespace MedSoftware.Dtos.AppointmentDtos
{
    public class CreateAppointmentDto
    {
        [Required(ErrorMessage = "Appointment date is required.")]
        public DateTime Date { get; set; }

        [Required(ErrorMessage = "Patient ID is required.")]
        public Guid PatientId { get; set; }

        [Required(ErrorMessage = "Practitioner name is required.")]
        [StringLength(200, MinimumLength = 3, ErrorMessage = "Practitioner name must be between 3 and 200 characters.")]
        [RegularExpression(@"^[a-zA-ZąćęłńóśźżĄĆĘŁŃÓŚŹŻ\s.'-]+$", ErrorMessage = "Practitioner name can only contain letters, spaces, dots, hyphens and apostrophes.")]
        public string PractitionerName { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "Notes cannot exceed 1000 characters.")]
        public string? Notes { get; set; }

        public bool IsUrgent { get; set; }

        [StringLength(50, ErrorMessage = "Room number cannot exceed 50 characters.")]
        [RegularExpression(@"^[A-Z0-9\-\/]+$", ErrorMessage = "Room number must contain only uppercase letters, numbers, hyphens and slashes (e.g., A-101, B/2).")]
        public string? RoomNumber { get; set; }

        [Url(ErrorMessage = "Online link must be a valid URL.")]
        [StringLength(500, ErrorMessage = "Online link cannot exceed 500 characters.")]
        public string? OnlineLink { get; set; }

        public bool IsOnline { get; set; }
    }
}