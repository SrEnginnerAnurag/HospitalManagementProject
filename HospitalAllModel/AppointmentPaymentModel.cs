using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalAllModel
{
    public class AppointmentPaymentModel
    {
        [Key]
        public int PaymentId { get; set; }

        public int AppointmentId { get; set; } // FK to Appointment
        [ForeignKey("AppointmentId")]
        public AppointmentModel Appointment { get; set; }

        public int ReceptionistId { get; set; } 
        public ReceptionistModel Receptionist { get; set; } 

        public int TotalAmount { get; set; }
        public string TransactionId { get; set; }
        public string PaymentStatus { get; set; }     // Paid, Unpaid, Partially Paid
        public string PaymentMode { get; set; }      // Cash, UPI, CreditCard, NetBanking
        public DateOnly PaidDate { get; set; }
    }
}
