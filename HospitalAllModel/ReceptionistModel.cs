using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalAllModel
{
    public class ReceptionistModel
    {
        [Key]
        public int R_Id { get; set; }
        public string Gender { get; set; }
        public string Qualification { get; set; }
        public DateOnly JoiningDate { get; set; }
        public string Worktime { get; set; }
       
        public string AuthUserId { get; set; } // Foreign key to AuthUserModel
        [ForeignKey("AuthUserId")]
        public AuthUserModel AuthUser { get; set; } // Navigation property to AuthUserModel
        public ICollection<AppointmentModel> Appointments { get; set; }
    }
}
