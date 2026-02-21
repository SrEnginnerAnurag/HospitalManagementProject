using HospitalApplicationAPIProject.AppDtosFolder.LabTestFolder;
using HospitalApplicationAPIProject.ApplicationRepoFolder.LabTestRepo.ServiceFolder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HospitalApplicationAPIProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LabTestController : ControllerBase
    {
        private readonly ILabTestService _labTestService;
        public LabTestController(ILabTestService labTestService)
        {
            _labTestService = labTestService;
        }

        [HttpPost("PostLabTest")]
        public async Task<IActionResult> AddLabTest(LabTestCreateDtos labTestCreateDtos)
        {
            await _labTestService.AddLabTest(labTestCreateDtos);
            return Ok("Lab Test added successfully.");
        }

        [HttpGet("GetAllLabTests")]
        public async Task<IActionResult> GetAllLabTests()
        {
            var labTests = await _labTestService.GetAllLabTests();
            return Ok(labTests);
        }

        [HttpGet("GetLabTestsByTechnicianId")]
        public async Task<IActionResult> GetLabTestsByTechnicianId(Guid technicianId)
        {
            var labTests = await _labTestService.GetLabTestsByTechnicianId(technicianId);
            return Ok(labTests);
        }

        [HttpPut("UpdateLabTest")]
        public async Task<IActionResult> UpdateLabTest(int Testid, LabTestCreateDtos labTestCreateDtos)
        {
            await _labTestService.UpdateLabTest(Testid, labTestCreateDtos);
            return Ok("Lab Test updated successfully.");
        }

        [HttpDelete("DeleteLabTest")]
        public async Task<IActionResult> DeleteLabTest(int id)
        {
            await _labTestService.DeleteLabTest(id);
            return Ok("Lab Test deleted successfully.");
        }
    }
}
