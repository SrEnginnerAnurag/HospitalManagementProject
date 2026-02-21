using HospitalApplicationAPIProject.AppDtosFolder.AppointmentPaymentFolder;
using HospitalApplicationAPIProject.AppDtosFolder.AppointmentPaymentFolder.PayEnumFolder;
using HospitalApplicationAPIProject.ApplicationRepoFolder.AppointmentPaymentRepo.IserviceFolder;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HospitalApplicationAPIProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentPaymentController : ControllerBase
    {
        private readonly IAppointmentPaymentService _appointmentPaymentService;
        public AppointmentPaymentController(IAppointmentPaymentService appointmentPaymentService)
        {
            _appointmentPaymentService = appointmentPaymentService;
        }


        [Authorize(Roles ="Receptionist")] // Only Receptionist can take payment    
        [HttpPost("TakePaymentByReceptionist")]
        public async Task<IActionResult> payment(AppointmentPaymentCreateDto appointmentPaymentCreateDto)
        {
            var result = await _appointmentPaymentService.AddpaymentAsync(appointmentPaymentCreateDto);
            return Ok(result);
        }

        [Authorize (Roles ="Receptionist")]  // Only Receptionist can update payment status
        [HttpPut("Payment Status")]
        public async Task<IActionResult> Updatestatus(int payement_id,string Patient_id,string receptionist_id, PaymentStatus paymentStatus)
        {
            var result = await _appointmentPaymentService.UpdateStatusAsync(payement_id, Patient_id , receptionist_id, paymentStatus);
            return Ok(result);
        }


        [HttpGet("GiveResponseToPatient")] 
        public async Task<IActionResult> GetPayementResponse()
        {
            var res = await  _appointmentPaymentService.GetAllPaymenAsync();
            return Ok(res);
        }

    }
}
