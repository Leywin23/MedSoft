using MedSoftware.Models;
using Microsoft.EntityFrameworkCore;

namespace MedSoftware.Data
{
    public class MedSoftwareDbContext : DbContext
    {
        public MedSoftwareDbContext (DbContextOptions<MedSoftwareDbContext> options) : base(options)
        {
        }
        public DbSet<Models.Patient> Patients { get; set; }
        public DbSet<Models.Appointment> Appointments { get; set; }
        public DbSet<Payment> Payments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Patient>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.Property(p => p.FirstName).IsRequired().HasMaxLength(100);
                entity.Property(p => p.LastName).IsRequired().HasMaxLength(100);
                entity.Property(p => p.Pesel).IsRequired().HasMaxLength(11);
                entity.HasIndex(p => p.Pesel).IsUnique();

                entity.HasDiscriminator<string>("PatientType")
                    .HasValue<AdultPatient>("Adult")
                    .HasValue<ChildPatient>("Child");

                entity.Ignore(p => p.Status);
                entity.Property<string>("StatusString").HasMaxLength(50);
            });

            modelBuilder.Entity<ChildPatient>(entity =>
            {
                entity.Property(c => c.GuardianName).HasMaxLength(200);
                entity.Property(c => c.GuardianPhone).HasMaxLength(15);
            });

            modelBuilder.Entity<Appointment>(entity =>
            {
                entity.HasKey(a => a.Id);
                entity.Property(a => a.PractitionerName).IsRequired().HasMaxLength(200);
                entity.Property(a => a.Notes).HasMaxLength(1000);
                entity.Property(a => a.RoomNumber).HasMaxLength(50);
                entity.Property(a => a.OnlineLink).HasMaxLength(500);
                entity.Ignore(a => a.Status);
                entity.Property<string>("StatusString").HasMaxLength(50);

                entity.HasIndex(a => a.PatientId);
            });

            modelBuilder.Entity<Payment>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.Property(p => p.PaymentMethod).IsRequired().HasMaxLength(50);
                entity.Property(p => p.TransactionId).IsRequired().HasMaxLength(100);
                entity.Property(p => p.CardNumberLast4).HasMaxLength(4);
                entity.Property(p => p.Notes).HasMaxLength(500);

                entity.HasIndex(p => p.AppointmentId);
                entity.HasIndex(p => p.PatientId);
                entity.HasIndex(p => p.TransactionId).IsUnique();
            });

            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            var patient1Id = Guid.Parse("11111111-1111-1111-1111-111111111111");
            var patient2Id = Guid.Parse("22222222-2222-2222-2222-222222222222");
            var patient3Id = Guid.Parse("33333333-3333-3333-3333-333333333333");

            modelBuilder.Entity<AdultPatient>().HasData(
                new
                {
                    Id = patient1Id,
                    FirstName = "John",
                    LastName = "Doe",
                    Pesel = "12345678901",
                    DateOfBirth = new DateOnly(1990, 1, 1),
                    StatusString = "Pending"
                },
                new
                {
                    Id = patient2Id,
                    FirstName = "Jane",
                    LastName = "Smith",
                    Pesel = "10987654321",
                    DateOfBirth = new DateOnly(1985, 5, 15),
                    StatusString = "Pending"
                },
                new
                {
                    Id = patient3Id,
                    FirstName = "Alice",
                    LastName = "Johnson",
                    Pesel = "11122233344",
                    DateOfBirth = new DateOnly(1975, 3, 20),
                    StatusString = "Pending"
                }
            );

            var childId = Guid.Parse("44444444-4444-4444-4444-444444444444");
            modelBuilder.Entity<ChildPatient>().HasData(
                new
                {
                    Id = childId,
                    FirstName = "Tommy",
                    LastName = "Wilson",
                    Pesel = "12345678912",
                    DateOfBirth = new DateOnly(2015, 6, 10),
                    StatusString = "Pending",
                    GuardianName = "Michael Wilson",
                    GuardianPhone = "+48123456789"
                }
            );

            var appointment1Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
            var appointment2Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");
            var appointment3Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc");


            modelBuilder.Entity<Appointment>().HasData(
                new
                {
                    Id = appointment1Id,
                    PatientId = patient1Id,
                    Date = new DateTime(2026, 5, 15, 10, 0, 0), 
                    PractitionerName = "Dr. John Smith",
                    IsUrgent = false,
                    IsOnline = false,
                    RoomNumber = "A-101",
                    StatusString = "Scheduled"
                },
                new
                {
                    Id = appointment2Id,
                    PatientId = patient2Id,
                    Date = new DateTime(2026, 5, 20, 14, 30, 0), 
                    PractitionerName = "Dr. Anna Kowalski",
                    IsUrgent = false,
                    IsOnline = true,
                    OnlineLink = "https://meet.google.com/abc-defg-hij",
                    StatusString = "Scheduled"
                },
                new
                {
                    Id = appointment3Id,
                    PatientId = patient3Id,
                    Date = new DateTime(2026, 4, 10, 9, 0, 0),  
                    PractitionerName = "Dr. Mark Johnson",
                    IsUrgent = false,
                    IsOnline = false,
                    RoomNumber = "B-205",
                    StatusString = "Completed"
                }
            );
        }
        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            ConvertStatusToString();
            return await base.SaveChangesAsync(cancellationToken);
        }

        private void ConvertStatusToString()
        {
            foreach (var entry in ChangeTracker.Entries<Patient>())
            {
                if (entry.State == EntityState.Added || entry.State == EntityState.Modified)
                {
                    entry.Property("StatusString").CurrentValue = entry.Entity.Status.DisplayStatus;
                }
            }

            foreach (var entry in ChangeTracker.Entries<Appointment>())
            {
                if (entry.State == EntityState.Added || entry.State == EntityState.Modified)
                {
                    entry.Property("StatusString").CurrentValue = entry.Entity.Status.DisplayStatus;
                }
            }
        }
    }
}
