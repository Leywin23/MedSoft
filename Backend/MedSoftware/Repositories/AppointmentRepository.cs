using MedSoftware.Common;
using MedSoftware.Data;
using MedSoftware.Dtos.AppointmentDtos;
using MedSoftware.Factories;
using MedSoftware.IRepositories;
using MedSoftware.Models;
using Microsoft.EntityFrameworkCore;

namespace MedSoftware.Repositories
{
    public class AppointmentRepository : IAppointmentRepository
    {
        private readonly MedSoftwareDbContext _context;

        public AppointmentRepository(MedSoftwareDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Appointment>> GetAllAsync()
        {
            var rows = await _context.Appointments
                .AsNoTracking()         
                .Select(a => new
                {   
                    Appointment = a,
                    StatusString = EF.Property<string>(a, "StatusString")
                })
                .ToListAsync();

            foreach (var row in rows)
            {
                row.Appointment.Status = AppointmentStatusFactory.CreateAppointmentStatus(row.StatusString ?? "Scheduled");
            }

            return rows.Select(x => x.Appointment);
        }

        public async Task<Appointment?> GetAppointmentAsync(Guid id)
        {
            var row = await _context.Appointments
                .AsNoTracking()
                .Where(a => a.Id == id)
                .Select(a => new
                {
                    Appointment = a,
                    StatusString = EF.Property<string>(a, "StatusString")
                })
                .FirstOrDefaultAsync();

            if (row != null)
            {
                row.Appointment.Status = AppointmentStatusFactory.CreateAppointmentStatus(row.StatusString ?? "Scheduled");
            }

            return row?.Appointment;
        }

        public async Task<Appointment> CreateAppointmentAsync(Appointment appointment)
        {
            _context.Appointments.Add(appointment);
            await RetryHelper.RetryAsync(
                action: () => _context.SaveChangesAsync(),
                maxRetries: 3,
                delay: TimeSpan.FromMilliseconds(200),
                shouldRetry: ex => ex is DbUpdateException || ex is TimeoutException);
            return appointment;
        }

        public async Task<Appointment?> UpdateAppointmentAsync(Guid id, UpdateAppointmentDto dto)
        {
            var appointment = await _context.Appointments.FirstOrDefaultAsync(a => a.Id == id);
            if (appointment == null)
                return null;

            var statusString = _context.Entry(appointment).Property<string>("StatusString").CurrentValue;
            appointment.Status = AppointmentStatusFactory.CreateAppointmentStatus(statusString ?? "Scheduled");

            if (dto.Date != null)
                appointment.Date = dto.Date.Value;

            if (dto.PractitionerName != null)
                appointment.PractitionerName = dto.PractitionerName;

            if (dto.Status != null)
                appointment.Status = dto.Status;

            if (dto.Notes != null)
                appointment.Notes = dto.Notes;

            if (dto.IsUrgent.HasValue)
                appointment.IsUrgent = dto.IsUrgent.Value;

            if (dto.RoomNumber != null)
                appointment.RoomNumber = dto.RoomNumber;

            if (dto.OnlineLink != null)
                appointment.OnlineLink = dto.OnlineLink;

            if (dto.IsOnline.HasValue)
                appointment.IsOnline = dto.IsOnline.Value;

            await RetryHelper.RetryAsync(
                action: () => _context.SaveChangesAsync(),
                maxRetries: 3,
                delay: TimeSpan.FromMilliseconds(200),
                shouldRetry: ex => ex is DbUpdateException || ex is TimeoutException);

            return appointment;
        }

        public async Task DeleteAppointmentAsync(Guid id)
        {
            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment == null)
                return;

            _context.Appointments.Remove(appointment);

            await RetryHelper.RetryAsync(
                action: () => _context.SaveChangesAsync(),
                maxRetries: 3,
                delay: TimeSpan.FromMilliseconds(200),
                shouldRetry: ex => ex is DbUpdateException || ex is TimeoutException);
        }
    }
}