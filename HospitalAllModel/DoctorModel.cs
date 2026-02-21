using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalAllModel
{
    public class DoctorModel
    {
        [Key]
        public int D_id { get; set; }
        public string Qualification { get; set; }
        public string Department { get; set; }
        public string Availability { get; set; }

        public string AuthUserId { get; set; }
        [ForeignKey("AuthUserId")]

        public AuthUserModel authuserModel { get; set; }

        public ICollection<PatientModel> patients { get; set; }
    }
}
