using MedSoftware.Common;
using MedSoftware.Context;
using MedSoftware.Dtos.PaymentDtos;
using MedSoftware.IRepositories;
using MedSoftware.IServices;
using MedSoftware.Projections.Payments;
using MedSoftware.Strategies;

namespace MedSoftware.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly ILogger<PaymentService> _logger;
        private readonly ILogger<PaymentContext> _contextLogger;
        private readonly IPaymentRepository _paymentRepository;
        private readonly IReadOnlyDictionary<string, PaymentStrategy> _strategies;
        private readonly PatientPaymentsProjectionStore _projectionStore;


        public PaymentService(
            ILogger<PaymentService> logger,
            ILogger<PaymentContext> contextLogger,
            IPaymentRepository paymentRepository,
            PatientPaymentsProjectionStore projectionStore,
            IEnumerable<PaymentStrategy> strategies)
        {
            _logger = logger;
            _contextLogger = contextLogger;
            _paymentRepository = paymentRepository;
            _projectionStore = projectionStore;


            _strategies = strategies
                .GroupBy(s => s.PaymentMethodName, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);
        }

        public async Task<Result<PaymentResult>> ProcessPaymentAsync(Guid appointmentId, string methodName, PaymentRequest request)
        {
            request.AppointmentId = appointmentId;

            var strategyResult = GetStrategy(methodName);
            if (!strategyResult.IsSuccess || strategyResult.Value is null)
                return Result<PaymentResult>.BadRequest(strategyResult.Error ?? "Invalid payment method.");

            var strategy = strategyResult.Value;
            var context = new PaymentContext(strategy, _contextLogger);
            var result = await context.ExecutePaymentAsync(request);

            if (result.IsSuccess && result.Value != null)
            {
                var payment = new Models.Payment
                {
                    Id = result.Value.PaymentId,
                    AppointmentId = request.AppointmentId,
                    PatientId = request.PatientId,
                    TotalAmount = request.TotalAmount,
                    AmountPaid = result.Value.AmountPaid,
                    RemainingBalance = result.Value.RemainingBalance,
                    PaymentMethod = strategy.PaymentMethodName,
                    TransactionId = result.Value.TransactionId,
                    PaymentDate = DateTime.Now,
                    IsCompleted = result.Value.IsCompleted,
                    CardNumberLast4 = request.CardNumber
                };

                await _paymentRepository.AddAsync(payment);

                _projectionStore.Apply(new PaymentSettledEvent(
                payment.Id,
                payment.PatientId,
                payment.AmountPaid,
                DateTimeOffset.UtcNow));
            }

            return result;
        }

        private Result<PaymentStrategy> GetStrategy(string methodName)
        {
            var availableMethods = string.Join(", ", _strategies.Keys.OrderBy(k => k));

            if (string.IsNullOrWhiteSpace(methodName))
                return Result<PaymentStrategy>.BadRequest(
                    $"Payment method is required. Available methods: {availableMethods}");

            if (_strategies.TryGetValue(methodName.Trim(), out var strategy))
                return Result<PaymentStrategy>.Success(strategy);

            return Result<PaymentStrategy>.BadRequest(
                $"Unknown payment method: '{methodName}'. Available methods: {availableMethods}");
        }
    }
}
