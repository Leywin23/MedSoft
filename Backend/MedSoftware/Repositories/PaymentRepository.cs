using MedSoftware.Common;
using MedSoftware.Data;
using MedSoftware.IRepositories;
using MedSoftware.Models;
using Microsoft.EntityFrameworkCore;

namespace MedSoftware.Repositories
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly MedSoftwareDbContext _context;

        public PaymentRepository(MedSoftwareDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Payment>> GetAllAsync()
        {
            return await _context.Payments
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Payment?> GetByIdAsync(Guid id)
        {
            return await _context.Payments
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<Payment>> GetByPatientIdAsync(Guid patientId)
        {
            return await _context.Payments
                .AsNoTracking()
                .Where(p => p.PatientId == patientId)
                .OrderByDescending(p => p.PaymentDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Payment>> GetByAppointmentIdAsync(Guid appointmentId)
        {
            return await _context.Payments
                .AsNoTracking()
                .Where(p => p.AppointmentId == appointmentId)
                .ToListAsync();
        }

        public async Task<Payment> AddAsync(Payment payment)
        {
            _context.Payments.Add(payment);

            await RetryHelper.RetryAsync(
                action: () => _context.SaveChangesAsync(),
                maxRetries: 3,
                delay: TimeSpan.FromMilliseconds(200),
                shouldRetry: ex => ex is DbUpdateException || ex is TimeoutException);

            return payment;
        }
    }
}