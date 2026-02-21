using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalAllModel
{
    public class NurseModel
    {
        [Key]
        public int N_id { get; set; }
        public int D_id { get; set; }
        [ForeignKey("D_id")]
        public DoctorModel Doctor { get; set; }
        public string AssignedWard { get; set; }  // e.g. ICU, General, Maternity

        public string ShiftTime { get; set; }     // e.g. Morning, Evening, Night

        public string NurseType { get; set; }     // e.g. Registered Nurse, Assistant Nurse

        public int ExperienceInYears { get; set; }

        public string AuthUserId { get; set; }
        [ForeignKey("AuthUserId")]
        public AuthUserModel authuserModel { get; set; }
    }
}
