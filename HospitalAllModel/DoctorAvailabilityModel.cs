using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalAllModel
{
    public class DoctorAvailabilityModel
    {
        [Key]
        public int DrAvailabilityId { get; set; }

        [Required]
        public string DoctorId { get; set; }

        [ForeignKey("DoctorId")]
        public AuthUserModel Doctor { get; set; }

        [Required]
        public string Day { get; set; } // Enum: Monday, Tuesday, etc.

        public string  MorningStartTime { get; set; } 

        public string MorningEndTime { get; set; }
        
        public string  EveningStartTime { get; set; }

        public string EveningEndTime { get; set; }


    
    }
}
