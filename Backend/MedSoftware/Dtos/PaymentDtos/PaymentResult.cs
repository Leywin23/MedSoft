namespace MedSoftware.Dtos.PaymentDtos
{
    public class PaymentResult
    {
        public Guid PaymentId { get; set; }
        public decimal AmountPaid { get; set; }
        public decimal RemainingBalance { get; set; }
        public string TransactionId { get; set; } = string.Empty;
        public bool IsCompleted { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}