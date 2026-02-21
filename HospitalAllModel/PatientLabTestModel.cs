using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalAllModel
{
    public class PatientLabTestModel
    {
        [Key]
        public int P_L_T_Id { get; set; }
        public string PatientId { get; set; }
        [ForeignKey("PatientId")]
        public AuthUserModel AuthUser { get; set; }

        public string DoctorId { get; set; }
        [ForeignKey("DoctorId")]
        public AuthUserModel AuthUserModel { get; set; }

        public int LabTestId { get; set; }
        [ForeignKey("LabTestId")]
        public LabTestModel LabTestModel { get; set; }

        public Guid Lab_T_Id { get; set; }
        [ForeignKey("Lab_T_Id")]
        public LabTechnicianModel technicianModel { get; set; }

        public DateOnly TestDate {  get; set; } 
        public string Result { get; set; }
        public string Status { get; set; }

    }
}
