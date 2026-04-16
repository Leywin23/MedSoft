using MedSoftware.Common;
using MedSoftware.Dtos.PaymentDtos;

namespace MedSoftware.IServices
{
    public interface IPaymentService
    {
        Task<Result<PaymentResult>> ProcessPaymentAsync(Guid appointmentId, string methodName, PaymentRequest request);
    }
}
