using System.Security.Claims;
using HospitalApplicationAPIProject.AppDtosFolder.AppointmentDtosFolder;
using HospitalApplicationAPIProject.AppDtosFolder.AppointmentDtosFolder.EnumFolder;
using HospitalApplicationAPIProject.ApplicationRepoFolder.AppointmentRepo.AppIServiceFolder;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HospitalApplicationAPIProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentController : ControllerBase
    {
        private readonly IAppointmentService _appointmentService;

        public AppointmentController(IAppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }

        [Authorize(Roles = "Receptionist")]  // Only Receptionist can take appointment
        [HttpPost("TakeAppointmentByReceptionist")]
        public async Task<IActionResult> CreateApointment(AppointmentDtos appointmentDtos)
        {
           var res = await _appointmentService.CreateAppointmentAsync(appointmentDtos);

            return Ok(res);
        }



        [HttpGet("GetAllAppointment")]
        public async Task<IActionResult> GetAllAppointment()
        {
            var result = await _appointmentService.GetAllAppointmentsAsync();
            return Ok(result);
        }



        [HttpGet("GetAppointmentById/{doctorId}")] // doctor apna is danlakar ceck karea ki uska kitana hai appointment.
        public async Task<IActionResult> GetByDoctor(string doctorId)
        {
            var result = await _appointmentService.GetAppointmentByIdAsync(doctorId);
            return Ok(result);
        }



        [Authorize(Roles ="Doctor")]   // Only Doctor can update appointment status
        [HttpPut("update-AppointmentStatusByDoctor")]
        public async Task<IActionResult> UpdateStatus(int appointmentId, string Patient_Id, string doctor_Id, AppointmentStatus appointmentStatus)
        {
            var result = await _appointmentService.updatestatusAppointment(appointmentId,Patient_Id,doctor_Id,appointmentStatus);
            return Ok(result);
        }




        [Authorize(Roles ="Receptionist")] // Only Receptionist can delete appointment
        [HttpDelete("AppointmentDelete By Receptionist")]
        public async Task<IActionResult> DeleteAppointment(int id)
        {
            var result = await _appointmentService.DeleteAppointmentAsync(id);
            return Ok(result);

        }
    }
}
