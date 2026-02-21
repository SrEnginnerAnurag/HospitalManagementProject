using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalAllModel
{
    public class PrescriptionDetailModel
    {
        [Key]
        public int Pd_Id { get; set; }

        public int PrescriptionId { get; set; } 
        [ForeignKey("PrescriptionId")]

        public PrescriptionModel Prescription { get; set; }

        public string MedicineName { get; set; }
        public string Dosage { get; set; }  // Dosage of the medicine, e.g., "500 mg", "10 ml".
        public string Frequency { get; set; } // Frequency of intake, e.g., "Twice a day", "Once a day", "Every 8 hours".
        public string Duration { get; set; } // Duration for which the medicine should be taken, e.g., "5 days", "2 weeks".
        //public string TestName { get; set; }   
    }
}
