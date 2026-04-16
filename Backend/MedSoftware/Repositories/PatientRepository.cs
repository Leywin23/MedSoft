using MedSoftware.Data;
using MedSoftware.Dtos.PatientDtos;
using MedSoftware.Factories;
using MedSoftware.IRepositories;
using MedSoftware.Models;
using Microsoft.EntityFrameworkCore;

namespace MedSoftware.Repositories
{
    public class PatientRepository : IPatientRepository
    {
        private readonly MedSoftwareDbContext _context;

        public PatientRepository(MedSoftwareDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Patient>> GetAllAsync()
        {
            var rows = await _context.Patients
                .AsNoTracking()
                .Select(p => new
                {
                    Patient = p,
                    StatusString = EF.Property<string>(p, "StatusString")
                })
                .ToListAsync();

            foreach (var row in rows)
            {
                row.Patient.Status = PatientStatusFactory.CreatePatientStatus(row.StatusString ?? "Pending");
            }

            return rows.Select(x => x.Patient);
        }

        public async Task<Patient?> GetPatientAsync(Guid id)
        {
            var row = await _context.Patients
                .AsNoTracking()
                .Where(p => p.Id == id)
                .Select(p => new
                {
                    Patient = p,
                    StatusString = EF.Property<string>(p, "StatusString")
                })
                .FirstOrDefaultAsync();

            if (row != null)
            {
                row.Patient.Status = PatientStatusFactory.CreatePatientStatus(row.StatusString ?? "Pending");
            }

            return row?.Patient;
        }

        public async Task<Patient> AddPatientAsync(Patient patient)
        {
            _context.Patients.Add(patient);
            await _context.SaveChangesAsync();
            return patient;
        }

        public async Task<Patient?> UpdatePatientAsync(Guid id, UpdatePatientDto dto)
        {
            var patient = await _context.Patients.FirstOrDefaultAsync(p => p.Id == id);
            if (patient == null)
                return null;

            var statusString = _context.Entry(patient).Property<string>("StatusString").CurrentValue;
            patient.Status = PatientStatusFactory.CreatePatientStatus(statusString ?? "Pending");

            if (dto.FirstName != null)
                patient.FirstName = dto.FirstName;

            if (dto.LastName != null)
                patient.LastName = dto.LastName;

            if (dto.Pesel != null)
                patient.Pesel = dto.Pesel;

            if (dto.DateOfBirth.HasValue)
                patient.DateOfBirth = dto.DateOfBirth.Value;

            await _context.SaveChangesAsync();
            return patient;
        }

        public async Task DeletePatientAsync(Guid id)
        {
            var patient = await _context.Patients.FindAsync(id);
            if (patient != null)
            {
                _context.Patients.Remove(patient);
                await _context.SaveChangesAsync();
            }
        }
    }
}