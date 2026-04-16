

using MedSoftware.Models;
using MedSoftware.Statuses;

namespace MedSoftware.DSLs
{
    public sealed class AppointmentContext
    {
        public Appointment Appointment { get; init; } = null!;
        public IReadOnlyCollection<Appointment> ExistingAppointments { get; init; } = [];
        public bool CanCreate { get; set; } = true;
        public string? Error { get; set; }
    }

    public class AppointmentTest
    {
        private sealed record Scenario(
            string Name,
            Appointment Appointment,
            bool ExpectedCanCreate,
            string? ExpectedErrorContains);

        public void Run()
        {
            var process = BuildProcess();

            var appointments = new List<Appointment>
            {
                // 1) Poprawna wizyta stacjonarna w przyszłości
                new()
                {
                    Id = Guid.NewGuid(),
                    PatientId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                    Date = DateTime.Now.AddDays(3),
                    PractitionerName = "Dr. Kowalski",
                    Status = new ScheduledStatus(),
                    IsOnline = false,
                    RoomNumber = "A-101",
                    Notes = "Standard checkup",
                    IsUrgent = false
                },

                // 2) Poprawna wizyta online w przyszłości
                new()
                {
                    Id = Guid.NewGuid(),
                    PatientId = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                    Date = DateTime.Now.AddDays(2),
                    PractitionerName = "Dr. Nowak",
                    Status = new ScheduledStatus(),
                    IsOnline = true,
                    OnlineLink = "https://meet.example.com/visit-2",
                    Notes = "Online consult",
                    IsUrgent = false
                },

                // 3) Konflikt 30 min (ten sam pacjent co #1, bardzo blisko czasu)
                new()
                {
                    Id = Guid.NewGuid(),
                    PatientId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                    Date = DateTime.Now.AddDays(3).AddMinutes(20),
                    PractitionerName = "Dr. Lis",
                    Status = new ScheduledStatus(),
                    IsOnline = false,
                    RoomNumber = "A-102",
                    Notes = "Potential conflict",
                    IsUrgent = false
                },

                // 4) Wizyta w przeszłości, ale dalej Scheduled (błędny case)
                new()
                {
                    Id = Guid.NewGuid(),
                    PatientId = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                    Date = DateTime.Now.AddDays(-1),
                    PractitionerName = "Dr. Smith",
                    Status = new ScheduledStatus(),
                    IsOnline = false,
                    RoomNumber = "B-205",
                    Notes = "Past but still scheduled",
                    IsUrgent = false
                },

                // 5) Wizyta historyczna poprawnie Completed
                new()
                {
                    Id = Guid.NewGuid(),
                    PatientId = Guid.Parse("44444444-4444-4444-4444-444444444444"),
                    Date = DateTime.Now.AddDays(-2),
                    PractitionerName = "Dr. Adams",
                    Status = new CompletedStatus(),
                    IsOnline = false,
                    RoomNumber = "C-301",
                    Notes = "Completed visit",
                    IsUrgent = false
                },

                // 6) Online bez linku (błędny case)
                new()
                {
                    Id = Guid.NewGuid(),
                    PatientId = Guid.Parse("55555555-5555-5555-5555-555555555555"),
                    Date = DateTime.Now.AddHours(10),
                    PractitionerName = "Dr. Online",
                    Status = new ScheduledStatus(),
                    IsOnline = true,
                    OnlineLink = null,
                    Notes = "Missing online link",
                    IsUrgent = false
                },

                // 7) Stacjonarna bez RoomNumber (błędny case)
                new()
                {
                    Id = Guid.NewGuid(),
                    PatientId = Guid.Parse("66666666-6666-6666-6666-666666666666"),
                    Date = DateTime.Now.AddHours(8),
                    PractitionerName = "Dr. Room",
                    Status = new ScheduledStatus(),
                    IsOnline = false,
                    RoomNumber = null,
                    Notes = "Missing room",
                    IsUrgent = false
                },

                // 8) Pilna poprawna wizyta
                new()
                {
                    Id = Guid.NewGuid(),
                    PatientId = Guid.Parse("77777777-7777-7777-7777-777777777777"),
                    Date = DateTime.Now.AddHours(6),
                    PractitionerName = "Dr. Emergency",
                    Status = new ScheduledStatus(),
                    IsOnline = false,
                    RoomNumber = "ER-1",
                    Notes = "Urgent case",
                    IsUrgent = true
                }
            };

            var scenarios = new List<Scenario>
            {
                new("1. Future offline valid", appointments[0], true, null),
                new("2. Future online valid", appointments[1], true, null),
                new("3. 30-minute conflict", appointments[2], false, "30 minutes"),
                new("4. Past scheduled", appointments[3], false, "future"),
                new("5. Past completed", appointments[4], false, "future"),
                new("6. Online missing link", appointments[5], false, "OnlineLink"),
                new("7. Offline missing room", appointments[6], false, "RoomNumber"),
                new("8. Urgent valid", appointments[7], true, null)
            };

            foreach (var scenario in scenarios)
            {
                var ctx = new AppointmentContext
                {
                    Appointment = scenario.Appointment,
                    ExistingAppointments = appointments.Where(a => a.Id != scenario.Appointment.Id).ToList()
                };

                process.Execute(ctx);

                var pass =
                    ctx.CanCreate == scenario.ExpectedCanCreate &&
                    (scenario.ExpectedErrorContains == null
                        ? string.IsNullOrWhiteSpace(ctx.Error)
                        : (ctx.Error?.Contains(scenario.ExpectedErrorContains, StringComparison.OrdinalIgnoreCase) ?? false));

                Console.WriteLine($"{(pass ? "PASS" : "FAIL")} | {scenario.Name}");
                Console.WriteLine($"CanCreate={ctx.CanCreate}, Error={ctx.Error}");
                Console.WriteLine();
            }
        }

        private static DslProcess<AppointmentContext> BuildProcess()
        {
            return DslProcess<AppointmentContext>.For()
                // data musi być w przyszłości
                .If(ctx => ctx.Appointment.Date <= DateTime.Now)
                .Then(ctx =>
                {
                    ctx.CanCreate = false;
                    ctx.Error = "Appointment date must be in the future.";
                })

                // online wymaga linku
                .If(ctx => ctx.CanCreate
                    && ctx.Appointment.IsOnline
                    && string.IsNullOrWhiteSpace(ctx.Appointment.OnlineLink))
                .Then(ctx =>
                {
                    ctx.CanCreate = false;
                    ctx.Error = "Online appointment requires OnlineLink.";
                })

                // stacjonarna wymaga sali
                .If(ctx => ctx.CanCreate
                    && !ctx.Appointment.IsOnline
                    && string.IsNullOrWhiteSpace(ctx.Appointment.RoomNumber))
                .Then(ctx =>
                {
                    ctx.CanCreate = false;
                    ctx.Error = "Offline appointment requires RoomNumber.";
                })

                // konflikt 30 minut dla tego samego pacjenta
                .If(ctx => ctx.CanCreate && ctx.ExistingAppointments.Any(a =>
                    a.PatientId == ctx.Appointment.PatientId &&
                    Math.Abs((a.Date - ctx.Appointment.Date).TotalMinutes) < 30))
                .Then(ctx =>
                {
                    ctx.CanCreate = false;
                    ctx.Error = "Patient already has an appointment within 30 minutes.";
                });
        }
    }
}