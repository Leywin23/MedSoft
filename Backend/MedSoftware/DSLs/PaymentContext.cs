using MedSoftware.Models;

namespace MedSoftware.DSLs
{
    public sealed class PaymentContext
    {
        public Payment Payment { get; init; } = null!;
    }

    public class PaymentTest
    {
        public void Run()
        {
            var process = BuildProcess();

            var payments = new List<Payment>
            {
                // 1) Poprawna płatność Card - pełna
                new()
                {
                    Id = Guid.NewGuid(),
                    AppointmentId = Guid.NewGuid(),
                    PatientId = Guid.NewGuid(),
                    TotalAmount = 200m,
                    AmountPaid = 200m,
                    PaymentMethod = "Card",
                    CardNumberLast4 = "1234",
                    TransactionId = $"CARD-{DateTime.Now:yyyyMMddHHmmss}",
                    PaymentDate = DateTime.Now
                },

                // 2) Cash - częściowa
                new()
                {
                    Id = Guid.NewGuid(),
                    AppointmentId = Guid.NewGuid(),
                    PatientId = Guid.NewGuid(),
                    TotalAmount = 200m,
                    AmountPaid = 120m,
                    PaymentMethod = "Cash",
                    TransactionId = $"CASH-{DateTime.Now:yyyyMMddHHmmss}",
                    PaymentDate = DateTime.Now
                },

                // 3) Zła kwota całkowita
                new()
                {
                    Id = Guid.NewGuid(),
                    AppointmentId = Guid.NewGuid(),
                    PatientId = Guid.NewGuid(),
                    TotalAmount = 0m,
                    AmountPaid = 0m,
                    PaymentMethod = "Card",
                    CardNumberLast4 = "1234",
                    TransactionId = $"CARD-{DateTime.Now:yyyyMMddHHmmss}",
                    PaymentDate = DateTime.Now
                },

                // 4) Card bez końcówki karty
                new()
                {
                    Id = Guid.NewGuid(),
                    AppointmentId = Guid.NewGuid(),
                    PatientId = Guid.NewGuid(),
                    TotalAmount = 150m,
                    AmountPaid = 150m,
                    PaymentMethod = "Card",
                    CardNumberLast4 = null,
                    TransactionId = $"CARD-{DateTime.Now:yyyyMMddHHmmss}",
                    PaymentDate = DateTime.Now
                },

                // 5) Nieznana metoda
                new()
                {
                    Id = Guid.NewGuid(),
                    AppointmentId = Guid.NewGuid(),
                    PatientId = Guid.NewGuid(),
                    TotalAmount = 150m,
                    AmountPaid = 150m,
                    PaymentMethod = "Crypto",
                    TransactionId = $"X-{DateTime.Now:yyyyMMddHHmmss}",
                    PaymentDate = DateTime.Now
                },

                // 6) Ujemna wpłata
                new()
                {
                    Id = Guid.NewGuid(),
                    AppointmentId = Guid.NewGuid(),
                    PatientId = Guid.NewGuid(),
                    TotalAmount = 150m,
                    AmountPaid = -10m,
                    PaymentMethod = "Blik",
                    TransactionId = $"BLIK-{DateTime.Now:yyyyMMddHHmmss}",
                    PaymentDate = DateTime.Now
                },

                // 7) Brak TransactionId
                new()
                {
                    Id = Guid.NewGuid(),
                    AppointmentId = Guid.NewGuid(),
                    PatientId = Guid.NewGuid(),
                    TotalAmount = 150m,
                    AmountPaid = 150m,
                    PaymentMethod = "Blik",
                    TransactionId = "",
                    PaymentDate = DateTime.Now
                }
            };

            foreach (var payment in payments)
            {
                process.Execute(new PaymentContext { Payment = payment });

                Console.WriteLine("=== PAYMENT CASE ===");
                Console.WriteLine($"Method: {payment.PaymentMethod}");
                Console.WriteLine($"Total: {payment.TotalAmount}");
                Console.WriteLine($"Paid: {payment.AmountPaid}");
                Console.WriteLine($"Completed: {payment.IsCompleted}");
                Console.WriteLine($"Remaining: {payment.RemainingBalance}");
                Console.WriteLine($"Notes: {payment.Notes}");
                Console.WriteLine();
            }
        }

        private static DslProcess<PaymentContext> BuildProcess()
        {
            return DslProcess<PaymentContext>.For()
                // Walidacja total
                .If(ctx => ctx.Payment.TotalAmount <= 0)
                .Then(ctx =>
                {
                    ctx.Payment.IsCompleted = false;
                    ctx.Payment.RemainingBalance = ctx.Payment.TotalAmount;
                    ctx.Payment.Notes = "Invalid total amount.";
                })

                // Walidacja amount paid
                .If(ctx => string.IsNullOrWhiteSpace(ctx.Payment.Notes) && ctx.Payment.AmountPaid < 0)
                .Then(ctx =>
                {
                    ctx.Payment.IsCompleted = false;
                    ctx.Payment.Notes = "AmountPaid cannot be negative.";
                })

                // Walidacja metody
                .If(ctx => string.IsNullOrWhiteSpace(ctx.Payment.Notes)
                    && !string.Equals(ctx.Payment.PaymentMethod, "Card", StringComparison.OrdinalIgnoreCase)
                    && !string.Equals(ctx.Payment.PaymentMethod, "Cash", StringComparison.OrdinalIgnoreCase)
                    && !string.Equals(ctx.Payment.PaymentMethod, "Blik", StringComparison.OrdinalIgnoreCase))
                .Then(ctx =>
                {
                    ctx.Payment.IsCompleted = false;
                    ctx.Payment.Notes = "Unknown payment method.";
                })

                // Card wymaga last4
                .If(ctx => string.IsNullOrWhiteSpace(ctx.Payment.Notes)
                    && string.Equals(ctx.Payment.PaymentMethod, "Card", StringComparison.OrdinalIgnoreCase)
                    && string.IsNullOrWhiteSpace(ctx.Payment.CardNumberLast4))
                .Then(ctx =>
                {
                    ctx.Payment.IsCompleted = false;
                    ctx.Payment.Notes = "Card payment requires last 4 digits.";
                })

                // TransactionId wymagane
                .If(ctx => string.IsNullOrWhiteSpace(ctx.Payment.Notes)
                    && string.IsNullOrWhiteSpace(ctx.Payment.TransactionId))
                .Then(ctx =>
                {
                    ctx.Payment.IsCompleted = false;
                    ctx.Payment.Notes = "TransactionId is required.";
                })

                // Sukces pełny
                .If(ctx => string.IsNullOrWhiteSpace(ctx.Payment.Notes)
                    && ctx.Payment.AmountPaid >= ctx.Payment.TotalAmount
                    && ctx.Payment.TotalAmount > 0)
                .Then(ctx =>
                {
                    ctx.Payment.RemainingBalance = 0m;
                    ctx.Payment.IsCompleted = true;
                    ctx.Payment.Notes = "Payment completed.";
                })

                // Częściowa
                .If(ctx => string.IsNullOrWhiteSpace(ctx.Payment.Notes)
                    && ctx.Payment.AmountPaid < ctx.Payment.TotalAmount
                    && ctx.Payment.TotalAmount > 0)
                .Then(ctx =>
                {
                    ctx.Payment.RemainingBalance = ctx.Payment.TotalAmount - ctx.Payment.AmountPaid;
                    ctx.Payment.IsCompleted = false;
                    ctx.Payment.Notes = "Partial payment.";
                });
        }
    }
}