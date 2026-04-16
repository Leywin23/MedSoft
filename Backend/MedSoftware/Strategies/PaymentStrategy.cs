using MedSoftware.Common;
using MedSoftware.Dtos.PaymentDtos;

namespace MedSoftware.Strategies
{
    public abstract class PaymentStrategy
    {
        public abstract string PaymentMethodName { get; }
        public abstract Task<Result<PaymentResult>> ProcessAsync(PaymentRequest request);
        public virtual bool CanProcess(decimal amount) => amount > 0;
    }
}
