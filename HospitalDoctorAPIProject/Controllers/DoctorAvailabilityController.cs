using HospitalApplicationAPIProject.AppDtosFolder.DoctorAvailabilityFolder;
using HospitalApplicationAPIProject.ApplicationRepoFolder.DoctorAvailabilityRepo.IServiceFolder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HospitalApplicationAPIProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorAvailabilityController : ControllerBase
    {
        private readonly IDoctorAvailabilityService _doctorAvailabilityService;
        public DoctorAvailabilityController(IDoctorAvailabilityService doctorAvailabilityService)
        {
            _doctorAvailabilityService = doctorAvailabilityService;
        }

        [HttpPost("CreateAvailability")]
        public async Task<IActionResult> createAvalability(DoctorAvailabilityCreateDto doctorAvailabilityCreateDto)
        {
            var result = await _doctorAvailabilityService.AddDrAvailabilityAsync(doctorAvailabilityCreateDto);
            return Ok(result);
        }

        [HttpGet("GetAvailabilityByDr.Id")]
        public async Task<IActionResult> GetAvailability(string Doctor__id)
        {
            var result = await _doctorAvailabilityService.GetDoctorAvailabilityAsync(Doctor__id);
            return Ok(result);
        }

        [HttpGet("GetAllDoctorAvailability")]
        public async Task<IActionResult> GetAllDoctorAvailability()
        {
            var result = await _doctorAvailabilityService.GETAllDoctorAvailability();
            return Ok(result);
        }
    }
}
