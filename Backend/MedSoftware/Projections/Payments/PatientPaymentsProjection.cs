namespace MedSoftware.Projections.Payments
{
    public sealed class PatientPaymentsProjection
    {
        public required Guid PatientId { get; init; }
        public int SettledPaymentsCount { get; private set; }
        public decimal TotalGrossAmount { get; private set; }
        public DateTimeOffset LastSettledAt { get; private set; }

        public static PatientPaymentsProjection CreateEmpty(Guid patientId) => new()
        {
            PatientId = patientId,
            SettledPaymentsCount = 0,
            TotalGrossAmount = 0m,
            LastSettledAt = DateTimeOffset.MinValue
        };

        public void Apply(PaymentSettledEvent @event)
        {
            if (@event.PatientId != PatientId)
                throw new InvalidOperationException("Event patient ID does not match projection patient ID.");

            SettledPaymentsCount++;
            TotalGrossAmount += @event.GrossAmount;
            LastSettledAt = @event.SettledAt;
        }
    }
}
