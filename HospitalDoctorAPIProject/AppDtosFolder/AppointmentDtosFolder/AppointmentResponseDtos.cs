using System.Text.Json.Serialization;
using HospitalApplicationAPIProject.AppDtosFolder.AppointmentDtosFolder.EnumFolder;

namespace HospitalApplicationAPIProject.AppDtosFolder.AppointmentDtosFolder
{
    public class AppointmentResponseDtos
    {
        public int AppointmentId { get; set; }

        public string DoctorId { get; set; }
        public string DoctorName { get; set; }

        public string PatientId { get; set; }
        public string PatientName { get; set; }

        public int ReceptionistId { get; set; } 
        public string ReceptionistName { get; set; } 

        public DateOnly AppointmentDate { get; set; }
       public string AppointmentTime { get; set; } // Use TimeOnly for time representation
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public AppointmentStatus status { get; set; }          // Pending, Confirmed, Cancelled, etc.
        //public string Remarks { get; set; }
        public string ModeOfAppointment { get; set; } // Online, In-Person, Call
    }
}
