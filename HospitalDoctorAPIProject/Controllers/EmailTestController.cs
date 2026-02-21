using HospitalAllModel;
using HospitalApplicationAPIProject.ApplicationRepoFolder.EmailNotificationFolder.ServiecFolder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HospitalApplicationAPIProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmailTestController : ControllerBase
    {
        private readonly IEmailService _emailService;

        public EmailTestController(IEmailService emailService)
        {
            _emailService = emailService;
        }

        [HttpPost("send")]
        public async Task<IActionResult> SendEmail([FromQuery] string toEmail, [FromQuery] string patientName, [FromQuery] string doctorName, [FromQuery] DateOnly appointmentDate , [FromQuery] string AppoitmentTime)
        {
            var subject = "Appointment Confirmation";

            var body = $@"Dear {patientName},Your appointment with {doctorName}is confirmed for {appointmentDate} at{AppoitmentTime}. Hospital Care Team. ";
              
            await _emailService.SendEmailAsync(toEmail, subject, body);
            return Ok("Email sent successfully to " + toEmail);
        }
    }
}
