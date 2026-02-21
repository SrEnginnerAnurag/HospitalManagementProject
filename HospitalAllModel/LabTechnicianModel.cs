using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalAllModel
{
    public class LabTechnicianModel
    {
        [Key]
        public Guid Lab_T_Id { get; set; }
        public string Lab_T_Name { get; set; }
        public string Lab_T_Email { get; set; }
        public string Lab_T_Phone{ get; set; }
        public string Lab_T_Gender { get; set; }
        public string Lab_T_Experience { get; set; }
        public ICollection<LabTestModel> LabTests { get; set; }
        public ICollection<PatientLabTestModel> PatientLabTests { get; set; }
    }
}
