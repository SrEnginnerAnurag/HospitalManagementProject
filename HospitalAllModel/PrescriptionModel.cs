using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalAllModel
{
    public  class PrescriptionModel
    {
        [Key]
        public int PrescriptionId { get; set; }
        public int AppointmentId { get; set; }
        [ForeignKey("AppointmentId")]
        public AppointmentModel Appointment { get; set; }
        public string PatientId { get; set; }
        public string DoctorId { get; set; }
        public string Symptoms { get; set; }
        public string PrescribeDate { get; set; }
        public string Diagnosis { get; set; }
        public string note { get; set; }
        public string TestName { get; set; }
        public ICollection<PrescriptionDetailModel> PrescriptionDetails { get; set; }
    }
}
