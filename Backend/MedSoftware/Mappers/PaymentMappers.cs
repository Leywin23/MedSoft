using MedSoftware.Dtos.PaymentDtos;

namespace MedSoftware.Mappers
{
    public static class PaymentMappers
    {
        public static PaymentRequest ToPaymentRequest(this ProcessPaymentRequest dto)
        {
            return new PaymentRequest
            {
                AppointmentId = dto.AppointmentId,
                PatientId = dto.PatientId,
                TotalAmount = dto.Amount,
                CardNumber = dto.CardNumber,
                BlikCode = dto.BlikCode
            };
        }
    }
}