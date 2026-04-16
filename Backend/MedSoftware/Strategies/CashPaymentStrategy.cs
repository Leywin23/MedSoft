using MedSoftware.Common;
using MedSoftware.Dtos.PaymentDtos;

namespace MedSoftware.Strategies
{
    public class CashPaymentStrategy : PaymentStrategy
    {
        private readonly ILogger<CashPaymentStrategy> _logger;
        public CashPaymentStrategy(ILogger<CashPaymentStrategy> logger)
        {
            _logger = logger;
        }
        public override string PaymentMethodName => "Cash";

        public override async Task<Result<PaymentResult>> ProcessAsync(PaymentRequest request)
        {
            _logger.LogInformation("Processing cash payment: {Amount} PLN", request.TotalAmount);

            await Task.Delay(100);

            var result = new PaymentResult
            {
                PaymentId = Guid.NewGuid(),
                AmountPaid = request.TotalAmount,
                RemainingBalance = 0,
                TransactionId = $"CASH-{DateTime.Now:yyyyMMddHHmmss}",
                IsCompleted = true,
                Message = $"Cash payment of {request.TotalAmount} PLN received"
            };

            return Result<PaymentResult>.Success(result);
        }

    }
}
