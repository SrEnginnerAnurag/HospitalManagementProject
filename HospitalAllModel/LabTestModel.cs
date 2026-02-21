using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalAllModel
{
    public class LabTestModel
    {
        [Key]
        public int LabTestId { get; set; }
        public string TestName { get; set; }
        public string Cost { get; set; }
        public Guid Lab_T_Id { get; set; }
        [ForeignKey("Lab_T_Id")]
        public LabTechnicianModel LabTechnician { get; set; }
    }
}
