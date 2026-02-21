namespace HospitalApplicationAPIProject.AppDtosFolder.AppointmentPaymentFolder.PayEnumFolder
{
    public enum PaymentStatus
    {
        Pending = 1,    // Payment is initiated but not yet completed
        Paid = 2,  // Payment has been successfully completed
        Failed = 3,     // Payment attempt failed
        
    }
}
