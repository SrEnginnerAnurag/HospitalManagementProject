using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalAllModel
{
    public class PatientModel
    {
        [Key]
        public int p_id { get; set; }
        public string EmergencyContact { get; set; }
        public string BloodGroup { get; set; }
        public string MedicalHistory { get; set; }

        public int DoctorId { get; set; }
        [ForeignKey("DoctorId")]
        public DoctorModel Doctor { get; set; }

        public string AuthUserId { get; set; }
        [ForeignKey("AuthUserId")]
        public AuthUserModel authuserModel { get; set; }
    }
}
