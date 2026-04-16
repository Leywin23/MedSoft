using MedSoftware.Models;

namespace MedSoftware.IRepositories
{
    public interface IPaymentRepository
    {
        Task<IEnumerable<Payment>> GetAllAsync();
        Task<Payment?> GetByIdAsync(Guid id);
        Task<IEnumerable<Payment>> GetByPatientIdAsync(Guid patientId);
        Task<IEnumerable<Payment>> GetByAppointmentIdAsync(Guid appointmentId);
        Task<Payment> AddAsync(Payment payment);
    }
}
