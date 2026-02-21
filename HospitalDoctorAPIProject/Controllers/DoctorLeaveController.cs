using HospitalApplicationAPIProject.AppDtosFolder.DoctorLeaveFolder;
using HospitalApplicationAPIProject.ApplicationRepoFolder.DoctorLeaveRepo.IserviceFolder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HospitalApplicationAPIProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorLeaveController : ControllerBase
    {
        private readonly IDoctorLeaveService _doctorLeaveService;
        public DoctorLeaveController(IDoctorLeaveService doctorLeaveService)
        {
            
            _doctorLeaveService = doctorLeaveService;
        }

        [HttpPost("Doctor Leave")]
        public async Task<IActionResult> LeaveDoctor(DoctorLeaveCreateDto doctorLeaveCreateDto)
        {
            var res = await _doctorLeaveService.AddDoctorLeaveAsync(doctorLeaveCreateDto);
            return Ok(res);
        }

        [HttpGet("Get Doctor Leave")]
        public async Task<IActionResult> GetDoctor(string Dr_Id)
        {
            var ShowData = await _doctorLeaveService.GetDoctorLeavesByDoctorIdAsync(Dr_Id);
            return Ok(ShowData);
        }
    }
}
