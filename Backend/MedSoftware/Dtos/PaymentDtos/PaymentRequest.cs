namespace MedSoftware.Dtos.PaymentDtos
{
    public class PaymentRequest
    {
        public Guid AppointmentId { get; set; }
        public Guid PatientId { get; set; }
        public decimal TotalAmount { get; set; }
        public string? CardNumber { get; set; }
        public string? BlikCode { get; set; }
    }
}