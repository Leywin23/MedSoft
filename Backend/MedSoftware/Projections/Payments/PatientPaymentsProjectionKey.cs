namespace MedSoftware.Projections.Payments
{
    public readonly record struct PatientPaymentsProjectionKey(Guid PatientId)
    {
        public static implicit operator string(PatientPaymentsProjectionKey key) => key.PatientId.ToString();
    }
}