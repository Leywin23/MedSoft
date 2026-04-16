using MedSoftware.Dtos.AppointmentDtos;
using MedSoftware.Models;

namespace MedSoftware.Mappers
{
    public static class AppointmentMappers
    {
        public static AppointmentResponseDto ToResponseDto(this Appointment appointment)
        {
            return new AppointmentResponseDto
            {
                Id = appointment.Id,
                PatientId = appointment.PatientId,
                Date = appointment.Date,
                PractitionerName = appointment.PractitionerName,
                Status = appointment.Status.DisplayStatus,
                Notes = appointment.Notes,
                IsUrgent = appointment.IsUrgent,
                RoomNumber = appointment.RoomNumber,
                OnlineLink = appointment.OnlineLink,
                IsOnline = appointment.IsOnline
            };
        }
    }
}