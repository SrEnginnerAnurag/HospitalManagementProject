using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalAllModel
{
    public class AppointmentModel
    {
        [Key]
        public int AppointmentId { get; set; }
        public string DoctorId { get; set; }
        [ForeignKey("DoctorId")]
        public AuthUserModel Doctor { get; set; }

        public string PatientId { get; set; }
        [ForeignKey("PatientId")]
        public AuthUserModel Patient { get; set; }

        public int ReceptionistId { get; set; }
        [ForeignKey("ReceptionistId")]
        public ReceptionistModel Receptionist { get; set; } // Navigation property to ReceptionistModel

        public DateOnly AppointmentDate { get; set; }
        public string AppointmentTime { get; set; } // Use TimeOnly for time representation

        public string Status { get; set; } // Current status of appointment, e.g., "Pending", "Confirmed", "Completed", "Cancelled".
        //public string Remarks { get; set; }  //Any additional notes or feedback related to the appointment.
        public string ModeOfAppointment { get; set; } // Example: "Online", "In-Person", "Call"  
    }
}
