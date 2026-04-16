using MedSoftware.Common;
using MedSoftware.Dtos.PaymentDtos;

namespace MedSoftware.Strategies
{
    public class CardPaymentStrategy : PaymentStrategy
    {
        private readonly ILogger<CardPaymentStrategy> _logger;
        private const decimal MaxCardAmount = 10000m;

        public CardPaymentStrategy(ILogger<CardPaymentStrategy> logger)
        {
            _logger = logger;
        }

        public override string PaymentMethodName => "Card";

        public override bool CanProcess(decimal amount) => amount > 0 && amount <= MaxCardAmount;

        public override async Task<Result<PaymentResult>> ProcessAsync(PaymentRequest request)
        {
            if (string.IsNullOrEmpty(request.CardNumber))
                return Result<PaymentResult>.BadRequest("Card number is required");

            if (!CanProcess(request.TotalAmount))
                return Result<PaymentResult>.BadRequest($"Amount exceeds card limit of {MaxCardAmount} PLN");

            _logger.LogInformation("Processing card payment: {Amount} PLN", request.TotalAmount);

            await Task.Delay(200);

            var isSuccessful = new Random().Next(100) < 95;

            if (!isSuccessful)
            {
                _logger.LogWarning("Card payment declined");
                return Result<PaymentResult>.BadRequest("Card payment declined");
            }

            var result = new PaymentResult
            {
                PaymentId = Guid.NewGuid(),
                AmountPaid = request.TotalAmount,
                RemainingBalance = 0,
                TransactionId = $"CARD-{DateTime.Now:yyyyMMddHHmmss}",
                IsCompleted = true,
                Message = $"Card payment of {request.TotalAmount} PLN processed"
            };

            return Result<PaymentResult>.Success(result);
        }
    }
}
