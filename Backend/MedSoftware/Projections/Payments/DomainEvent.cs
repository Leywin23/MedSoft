namespace MedSoftware.Projections.Payments
{
    public abstract record DomainEvent;

    public sealed record PaymentSettledEvent(
        Guid PaymentId,
        Guid PatientId,
        decimal GrossAmount,
        DateTimeOffset SettledAt) : DomainEvent;
}
