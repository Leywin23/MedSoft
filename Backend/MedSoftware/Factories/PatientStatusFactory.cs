using MedSoftware.Models;
using MedSoftware.Statuses;

namespace MedSoftware.Factories
{
    public static class PatientStatusFactory
    {
        public static PatientStatus CreatePatientStatus(string status)
        {
            return status.ToLower() switch
            {
                "active" => new ActiveStatus(),
                "inactive" => new InactiveStatus(),
                "blocked" => new BlockedStatus(),
                "pending" => new PendingStatus(),
                _ => throw new ArgumentException($"Invalid patient status: {status}")
            };
        }
    }
}
