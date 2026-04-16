namespace MedSoftware.Projections.Payments
{
    public sealed class PatientPaymentsProjectionStore
    {
        private readonly Dictionary<PatientPaymentsProjectionKey, PatientPaymentsProjection> _projections = [];

        public void Apply(PaymentSettledEvent @event)
        {
            var key = new PatientPaymentsProjectionKey(@event.PatientId);

            if(!_projections.TryGetValue(key, out var projection))
            {
                projection = PatientPaymentsProjection.CreateEmpty(@event.PatientId);
                _projections[key] = projection;
            }

            projection.Apply(@event);
        }

        public PatientPaymentsProjection? GetByPatientId(Guid patientId)
        {
            var key = new PatientPaymentsProjectionKey(patientId);
            return _projections.TryGetValue(key, out var projection)
                ? projection
                : null;
        }
    }
}
