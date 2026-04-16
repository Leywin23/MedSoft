using MedSoftware.Common;
using MedSoftware.Models;
using MedSoftware.Statuses;

namespace MedSoftware.Factories
{
    public class PatientFactory
    {
        private const int AdultAge = 18;

        public static Result<Patient> CreatePatient(
            string firstName,
            string lastName,
            string pesel,
            DateOnly dateOfBirth,
            string? guardianName = null,
            string? guardianPhone = null)
        {
            if (string.IsNullOrWhiteSpace(firstName))
                return Result<Patient>.BadRequest("First name is required.");

            if (string.IsNullOrWhiteSpace(lastName))
                return Result<Patient>.BadRequest("Last name is required.");

            if (string.IsNullOrWhiteSpace(pesel))
                return Result<Patient>.BadRequest("PESEL is required.");

            int age = CalculateAge(dateOfBirth);

            if (age < AdultAge)
            {
                if (string.IsNullOrWhiteSpace(guardianName) || string.IsNullOrWhiteSpace(guardianPhone))
                {
                    return Result<Patient>.BadRequest(
                        "Guardian name and phone number are required for patients under 18.");
                }

                var childPatient = new ChildPatient
                {
                    Id = Guid.NewGuid(),
                    FirstName = firstName,
                    LastName = lastName,
                    Pesel = pesel,
                    DateOfBirth = dateOfBirth,
                    Status = new PendingStatus(),
                    GuardianName = guardianName,
                    GuardianPhone = guardianPhone
                };

                return Result<Patient>.Success(childPatient);
            }
            else
            {
                var adultPatient = new AdultPatient
                {
                    Id = Guid.NewGuid(),
                    FirstName = firstName,
                    LastName = lastName,
                    Pesel = pesel,
                    DateOfBirth = dateOfBirth,
                    Status = new PendingStatus()
                };

                return Result<Patient>.Success(adultPatient);
            }
        }

        private static int CalculateAge(DateOnly dob)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            var age = today.Year - dob.Year;

            if (dob > today.AddYears(-age))
                age--;

            return age;
        }
    }
}