using MedSoftware.Common;
using MedSoftware.Models;
using MedSoftware.Statuses;

namespace MedSoftware.Builders
{
    public class AppointmentBuilder
    {
        private readonly Appointment _appointment = new Appointment();

        public AppointmentBuilder WithPatientId(Guid patientId)
        {
            _appointment.PatientId = patientId;
            return this;
        }

        public AppointmentBuilder WithDate(DateTime date)
        {
            _appointment.Date = date;
            return this;
        }

        public AppointmentBuilder WithPractitioner(string name)
        {
            _appointment.PractitionerName = name;
            return this;
        }

        public AppointmentBuilder AsOnline(string link)
        {
            _appointment.IsOnline = true;
            _appointment.OnlineLink = link;
            return this;
        }

        public AppointmentBuilder InRoom(string room)
        {
            _appointment.IsOnline = false;
            _appointment.RoomNumber = room;
            return this;
        }

        public AppointmentBuilder AsUrgent()
        {
            _appointment.IsUrgent = true;
            return this;
        }

        public AppointmentBuilder WithNotes(string notes)
        {
            _appointment.Notes = notes;
            return this;
        }

        public Result<Appointment> Build()
        {
            if (_appointment.PatientId == Guid.Empty)
                return Result<Appointment>.BadRequest("Patient ID is required.");

            if (_appointment.Date == default)
                return Result<Appointment>.BadRequest("Appointment date is required.");

            if (string.IsNullOrWhiteSpace(_appointment.PractitionerName))
                return Result<Appointment>.BadRequest("Practitioner name is required.");

            if (_appointment.IsOnline && string.IsNullOrWhiteSpace(_appointment.OnlineLink))
                return Result<Appointment>.BadRequest("Online appointment requires a valid meeting link.");

            if (!_appointment.IsOnline && string.IsNullOrWhiteSpace(_appointment.RoomNumber))
                return Result<Appointment>.BadRequest("In-person appointment requires a room number.");

            if (_appointment.Date <= DateTime.Now)
                return Result<Appointment>.BadRequest("Appointment date must be in the future.");

            _appointment.Id = Guid.NewGuid();
            _appointment.Status = new ScheduledStatus();

            return Result<Appointment>.Success(_appointment);
        }
    }
}