using System.ComponentModel.DataAnnotations;

namespace MedSoftware.Dtos.PaymentDtos
{
    public class ProcessPaymentRequest
    {
        [Required]
        public Guid AppointmentId { get; set; }

        [Required]
        public Guid PatientId { get; set; }

        [Required]
        [Range(0.01, 100000, ErrorMessage = "Amount must be between 0.01 and 100000 PLN")]
        public decimal Amount { get; set; }

        [Required]
        [StringLength(50)]
        public string Method { get; set; } = string.Empty;

        [StringLength(20)]
        public string? CardNumber { get; set; }

        [StringLength(6, MinimumLength = 6, ErrorMessage = "BLIK code must be exactly 6 digits")]
        [RegularExpression(@"^\d{6}$", ErrorMessage = "BLIK code must contain only digits")]
        public string? BlikCode { get; set; }
    }
}