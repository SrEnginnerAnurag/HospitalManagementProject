using System.Text.Json.Serialization;
using HospitalApplicationAPIProject.AppDtosFolder.AppointmentDtosFolder.EnumFolder;

namespace HospitalApplicationAPIProject.AppDtosFolder.AppointmentDtosFolder
{
    public class AppointmentDtos
    {
        public string DoctorId { get; set; }                // Kis doctor ke saath appointment chahiye
        public string PatientId { get; set; }
        public int ReceptionistId { get; set; }          // Kis receptionist ne appointment book kiya
        public DateOnly AppointmentDate { get; set; }       // Patient ne kis date ka slot chuna
       
        public string AppointmentTime { get; set; }
        //public string Remarks { get; set; }                 // Optional note (e.g., "for headache")
        public string ModeOfAppointment { get; set; }
    }
}
