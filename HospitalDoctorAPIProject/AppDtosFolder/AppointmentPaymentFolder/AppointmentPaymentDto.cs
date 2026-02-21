using System.Text.Json.Serialization;
using HospitalApplicationAPIProject.AppDtosFolder.AppointmentPaymentFolder.PayEnumFolder;

namespace HospitalApplicationAPIProject.AppDtosFolder.AppointmentPaymentFolder
{
    public class AppointmentPaymentDto
    {
        // Ye DTO server se client ko response me bhejne ke liye hota hai
        public int PaymentId { get; set; }
        public int AppointmentId { get; set; }
        public int ReceptionistId { get; set; } 
        public int Amount { get; set; }

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public PaymentMode PaymentMode { get; set; }


        [JsonConverter(typeof(JsonStringEnumConverter))]
        public PaymentStatus PaymentStatus { get; set; }
        public string TransactionId { get; set; }
        public DateOnly PaidDate { get; set; }
    }
}
