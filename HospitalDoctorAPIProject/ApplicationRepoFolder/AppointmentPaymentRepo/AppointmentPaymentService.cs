using ApplicationDbContextLib;
using AutoMapper;
using HospitalAllModel;
using HospitalApplicationAPIProject.AppDtosFolder.AppointmentDtosFolder.EnumFolder;
using HospitalApplicationAPIProject.AppDtosFolder.AppointmentPaymentFolder;
using HospitalApplicationAPIProject.AppDtosFolder.AppointmentPaymentFolder.PayEnumFolder;
using HospitalApplicationAPIProject.ApplicationRepoFolder.AppointmentPaymentRepo.IserviceFolder;
using HospitalApplicationAPIProject.ApplicationRepoFolder.AppointmentRepo.AppIServiceFolder;
using HospitalApplicationAPIProject.ApplicationRepoFolder.EmailNotificationFolder.ServiecFolder;
using Microsoft.EntityFrameworkCore;

namespace HospitalApplicationAPIProject.ApplicationRepoFolder.AppointmentPaymentRepo
{
    public class AppointmentPaymentService: IAppointmentPaymentService
    {
        private readonly HospitalDbContext _hospitalDbContext;
        private readonly IMapper _mapper;
        private readonly IEmailService _emailService;
        public AppointmentPaymentService( HospitalDbContext hospitalDbContext , IMapper mapper , IEmailService emailService)
        {
            _hospitalDbContext = hospitalDbContext; 
            _mapper = mapper;  
            _emailService = emailService;
        }

        public async Task<AppointmentPaymentDto> AddpaymentAsync(AppointmentPaymentCreateDto appointmentPaymentCreateDto)
        {
            try
            {
                if (appointmentPaymentCreateDto == null)
                {
                    throw new Exception("Appointment payment data cannot be null.");
                }
                // Check if the appointment exists
                var appointmentCheck = await _hospitalDbContext.AppointmentTable.FindAsync(appointmentPaymentCreateDto.AppointmentId);
                if (appointmentCheck == null)
                {
                    throw new Exception("Appointment not found.");
                }

                // Check if payment already exists for the appointment
                var AlreadyPayment = await _hospitalDbContext.AppointmentPaymentTable.FirstOrDefaultAsync(x => x.AppointmentId == appointmentPaymentCreateDto.AppointmentId);

                if (AlreadyPayment != null)
                {
                    throw new Exception("Payment already exists for this appointment.");
                }

                // Validate the payment amount
                if (appointmentPaymentCreateDto.Amount <=0)
                {
                    throw new Exception("Total amount must be greater than zero.");
                }


                // Validate the payment mode and transaction ID
                if (appointmentPaymentCreateDto.PaymentMode == PaymentMode.Cash)
                {
                    appointmentPaymentCreateDto.TransactionId = $"CASH-{Guid.NewGuid().ToString().Substring(0, 8)}";
                }

                if (appointmentPaymentCreateDto.PaymentMode == PaymentMode.OnlineUPI)
                {
                    appointmentPaymentCreateDto.TransactionId = $"UPI-{Guid.NewGuid().ToString().Substring(0, 8)}";
                }

                if (appointmentPaymentCreateDto.PaymentMode == PaymentMode.Card)
                {
                    appointmentPaymentCreateDto.TransactionId = $"Card-{Guid.NewGuid().ToString().Substring(0, 8)}";
                }


                var appointmentPayment = _mapper.Map<AppointmentPaymentModel>(appointmentPaymentCreateDto); // Map DTO to model
                //appointmentPayment.PaidDate = DateOnly.FromDateTime(DateTime.UtcNow);
                appointmentPayment.PaidDate = appointmentPaymentCreateDto.PaidDate;
                await _hospitalDbContext.AppointmentPaymentTable.AddAsync(appointmentPayment);
                await _hospitalDbContext.SaveChangesAsync();


                var result = _mapper.Map<AppointmentPaymentDto>(appointmentPayment);// Map model back to DTO for response
                return result;


            }
            catch (Exception ex)
            {
                throw new Exception("Error while adding payment", ex);
            }
        }

        public async Task<List<AppointmentPaymentDto>> GetAllPaymenAsync()
        {
            var CheckResponse = await _hospitalDbContext.AppointmentPaymentTable.ToListAsync();
            if (CheckResponse == null || CheckResponse.Count == 0)
            {
                throw new Exception("No payment records found.");
            }
            var result = _mapper.Map<List<AppointmentPaymentDto>>(CheckResponse); // Map model to DTO
             
            return result;
        }

        public async Task<string> UpdateStatusAsync(int PaymentId, string Patient_Id, string Receptionist_Id, PaymentStatus paymentStatus)
        {
            try
            {
               var paymentIdCheck = await _hospitalDbContext.AppointmentPaymentTable.FindAsync(PaymentId);
                if (paymentIdCheck == null)
                {
                  return "Payment record not found.";
                }
                paymentIdCheck.PaymentStatus = paymentStatus.ToString(); // Update the status
                await _hospitalDbContext.SaveChangesAsync(); // Save changes to the database

                if (paymentStatus == PaymentStatus.Paid)
                {
                    // abb yah se Email notification ka kaam hoga 
                    var patient = await _hospitalDbContext.Users.FindAsync(Patient_Id);
                    var receptionist = await _hospitalDbContext.Users.FindAsync(Receptionist_Id);

                    await _emailService.SendEmailAsync(
                         patient.Email,
                      "Payment Success",
                      $"Dear {patient.Name},Your Payment of ₹{paymentIdCheck.TotalAmount} has been received by {receptionist.Name}Thank you. Jain Hospital Varanasi."
                    );
                    return "Payment Paid Successfully.";
                }

                else if (paymentStatus == PaymentStatus.Pending)
                {
                    return "Payment is still pending. please Wait For Confirmation.";
                }

                else if (paymentStatus == PaymentStatus.Failed)
                {
                    var patient = await _hospitalDbContext.Users.FindAsync(Patient_Id);
                    var receptionist = await _hospitalDbContext.Users.FindAsync(Receptionist_Id);

                    await _emailService.SendEmailAsync(
                         patient.Email,
                      "Payment Failed",
                      $"Dear {patient.Name},Your Payment of ₹{paymentIdCheck.TotalAmount} has been Failed. Please try Again. Thank you. Jain Hospital Varanasi."
                    );
                    return "Payment Failed.";

                }
                
                return "Payment status updated successfully.";

            }
            catch (Exception ex)
            {
                throw new Exception("Error while updating payment status", ex);
            }
        }
    }
}
