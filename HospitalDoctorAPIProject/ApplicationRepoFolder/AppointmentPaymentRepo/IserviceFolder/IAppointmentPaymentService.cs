using HospitalApplicationAPIProject.AppDtosFolder.AppointmentDtosFolder.EnumFolder;
using HospitalApplicationAPIProject.AppDtosFolder.AppointmentPaymentFolder;
using HospitalApplicationAPIProject.AppDtosFolder.AppointmentPaymentFolder.PayEnumFolder;

namespace HospitalApplicationAPIProject.ApplicationRepoFolder.AppointmentPaymentRepo.IserviceFolder
{
    public interface IAppointmentPaymentService
    {
        Task<AppointmentPaymentDto> AddpaymentAsync( AppointmentPaymentCreateDto  appointmentPaymentCreateDto);
        Task<List<AppointmentPaymentDto>> GetAllPaymenAsync();
        Task<string> UpdateStatusAsync(int PaymentId , string Patient_Id ,string Receptionist_Id, PaymentStatus paymentStatus);

    }
}
