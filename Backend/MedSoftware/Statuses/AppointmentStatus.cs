namespace MedSoftware.Statuses
{
    public abstract class AppointmentStatus
    {
        public abstract string DisplayStatus { get; }
    }

    public class ScheduledStatus : AppointmentStatus
    {
        public override string DisplayStatus => "Scheduled";
    }

    public class CompletedStatus : AppointmentStatus
    {
        public override string DisplayStatus => "Completed";
    }

    public class CanceledStatus : AppointmentStatus
    {
        public override string DisplayStatus => "Canceled";
    }
}
