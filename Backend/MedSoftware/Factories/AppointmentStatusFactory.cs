using MedSoftware.Models;
using MedSoftware.Statuses;

namespace MedSoftware.Factories
{
    public static class AppointmentStatusFactory
    {
        public static AppointmentStatus CreateAppointmentStatus(string status)
        {
            return status switch
            {
                "Scheduled" => new ScheduledStatus(),
                "Completed" => new CompletedStatus(),
                "Canceled" => new CanceledStatus(),
                _ => throw new ArgumentException($"Invalid appointment status: {status}")
            };
        }
    }
}
