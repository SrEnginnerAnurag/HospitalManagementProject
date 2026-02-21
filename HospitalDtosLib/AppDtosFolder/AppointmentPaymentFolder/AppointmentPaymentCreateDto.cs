using System.Text.Json.Serialization;
using HospitalApplicationAPIProject.AppDtosFolder.AppointmentPaymentFolder.PayEnumFolder;

namespace HospitalApplicationAPIProject.AppDtosFolder.AppointmentPaymentFolder
{
    public class AppointmentPaymentCreateDto
    {
        // Client only input deta hai,
        public int AppointmentId { get; set; }
        public int ReceptionistId { get; set; } 
        public int Amount { get; set; }

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public PaymentMode PaymentMode { get; set; }


        [JsonConverter(typeof(JsonStringEnumConverter))] // isse swagger  per dropdown me string show karega
        public PaymentStatus PaymentStatus { get; set; }
        public DateOnly PaidDate { get; set; }
        public string TransactionId { get; set; }

    }
}
