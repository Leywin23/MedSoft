using MedSoftware.Common;
using MedSoftware.Dtos.PaymentDtos;
using MedSoftware.Strategies;

namespace MedSoftware.Context
{
    public class PaymentContext
    {
        private PaymentStrategy _strategy;
        private readonly ILogger<PaymentContext> _logger;

        public PaymentContext(PaymentStrategy strategy, ILogger<PaymentContext> logger)
        {
            _strategy = strategy;
            _logger = logger;
        }

        public void SetStrategy(PaymentStrategy strategy)
        {
            _strategy = strategy;
            _logger.LogInformation("Payment strategy set to {StrategyName}", strategy.GetType().Name);
        }

        public async Task<Result<PaymentResult>> ExecutePaymentAsync(PaymentRequest request)
        {
            if (!_strategy.CanProcess(request.TotalAmount))
                return Result<PaymentResult>.BadRequest($"{_strategy.PaymentMethodName} cannot process amount: {request.TotalAmount} PLN");

            return await _strategy.ProcessAsync(request);
        }
    }
}
