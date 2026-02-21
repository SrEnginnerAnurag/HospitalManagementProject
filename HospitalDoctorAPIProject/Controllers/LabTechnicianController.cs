using HospitalApplicationAPIProject.AppDtosFolder.LabTechnicianFolder;
using HospitalApplicationAPIProject.ApplicationRepoFolder.LabTechnicianRepo.IserviceFolder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HospitalApplicationAPIProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LabTechnicianController : ControllerBase
    {
        private readonly ILabTechnicianService _labTechnicianService;
        public LabTechnicianController(ILabTechnicianService labTechnicianService)
        {
            _labTechnicianService = labTechnicianService;
        }

        [HttpPost("AddTechnician")]
        public async Task<IActionResult> AddTechnician(LabTechnicianDtos labTechnicianDtos)
        {
            await _labTechnicianService.AddTechnician(labTechnicianDtos);
            return Ok("Lab Technician added successfully.");
        }

        [HttpGet("GetTechnician")]
        public async Task<IActionResult> GetTechnician()
        {
            var technicians = await _labTechnicianService.GetAllTechnician();
            return Ok(technicians);
        }

        [HttpPut("UpdateTechnician")]
        public async Task<IActionResult> UpdateTechnician(Guid TechnicianId, LabTechnicianDtos labTechnicianDtos)
        {
            await _labTechnicianService.UpdateTechnician(TechnicianId, labTechnicianDtos);
            return Ok("Lab Technician updated successfully.");
        }

        [HttpDelete("DeleteTechnician")]
        public async Task<IActionResult> DeleteTechnician(Guid TechnicianId)
        {
            await _labTechnicianService.DeleteTechnician(TechnicianId);
            return Ok("Lab Technician deleted successfully.");
        }

    }
}
