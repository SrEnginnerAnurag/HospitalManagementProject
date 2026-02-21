using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalAllModel
{
    public class DoctorLeaveModel
    {
        [Key]
        public int LeaveId { get; set; }

        [Required]
        public string DoctorId { get; set; }

        [ForeignKey("DoctorId")]
        public AuthUserModel Doctor { get; set; }

        [Required]
        public DateOnly LeaveDate { get; set; }
        public string Reason { get; set; }
    }
}
