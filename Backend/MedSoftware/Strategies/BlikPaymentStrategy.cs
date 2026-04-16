using MedSoftware.Common;
using MedSoftware.Dtos.PaymentDtos;
using Microsoft.Extensions.Logging;

namespace MedSoftware.Strategies
{
    public class BlikPaymentStrategy : PaymentStrategy
    {
        private readonly ILogger<BlikPaymentStrategy> _logger;
        private const decimal MaxBlikAmount = 5000m;

        public BlikPaymentStrategy(ILogger<BlikPaymentStrategy> logger)
        {
            _logger = logger;
        }

        public override string PaymentMethodName => "BLIK";

        public override bool CanProcess(decimal amount) => amount > 0 && amount <= MaxBlikAmount;

        public override async Task<Result<PaymentResult>> ProcessAsync(PaymentRequest request)
        {
            if (string.IsNullOrEmpty(request.BlikCode))
                return Result<PaymentResult>.BadRequest("BLIK code is required");

            if (request.BlikCode.Length != 6 || !request.BlikCode.All(char.IsDigit))
                return Result<PaymentResult>.BadRequest("BLIK code must be exactly 6 digits");

            if (!CanProcess(request.TotalAmount))
                return Result<PaymentResult>.BadRequest($"Amount exceeds BLIK limit of {MaxBlikAmount} PLN");

            _logger.LogInformation("Processing BLIK payment: {Amount} PLN", request.TotalAmount);

            await Task.Delay(150);

            var isSuccessful = new Random().Next(100) < 97;

            if (!isSuccessful)
            {
                _logger.LogWarning("BLIK payment failed - code expired or rejected");
                return Result<PaymentResult>.BadRequest("BLIK code expired or payment rejected. Please generate a new code.");
            }

            var result = new PaymentResult
            {
                PaymentId = Guid.NewGuid(),
                AmountPaid = request.TotalAmount,
                RemainingBalance = 0,
                TransactionId = $"BLIK-{DateTime.Now:yyyyMMddHHmmss}",
                IsCompleted = true,
                Message = $"BLIK payment of {request.TotalAmount} PLN processed successfully"
            };

            _logger.LogInformation("BLIK payment completed: {TransactionId}", result.TransactionId);

            return Result<PaymentResult>.Success(result);
        }
    }
}