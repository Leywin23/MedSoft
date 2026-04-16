namespace MedSoftware.Statuses
{
    public abstract class PatientStatus
    {
        public abstract string DisplayStatus { get; }
    }

    public class ActiveStatus : PatientStatus
    {
        public override string DisplayStatus => "Active";
    }

    public class InactiveStatus : PatientStatus
    {
        public override string DisplayStatus => "Inactive";
    }

    public class BlockedStatus : PatientStatus
    {
        public override string DisplayStatus => "Blocked";
    }

    public class PendingStatus : PatientStatus
    {
        public override string DisplayStatus => "Pending";
    }
}
