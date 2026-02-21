using HospitalApplicationAPIProject.AppDtosFolder.PatientLabTestFolder;
using HospitalApplicationAPIProject.ApplicationRepoFolder.PatientLabTestRepo.ServiceFolder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HospitalApplicationAPIProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientLabTestController : ControllerBase
    {
        private readonly IPatientLabTestService _patientLabTestService;
        public PatientLabTestController(IPatientLabTestService patientLabTestService)
        {
            _patientLabTestService = patientLabTestService; 
        }

        [HttpPost("PatientLabTestCreate")]
        public async Task<IActionResult> PostTest(PatientLabtTestCreateDtos patientLabtTestCreateDtos)
        {
            var data = await _patientLabTestService.CreatePatientLabTest(patientLabtTestCreateDtos);
            return Ok (data);
        }

        [HttpGet("GetAllTestOfPatient")]
        public async Task<IActionResult> GetallData()
        {
            var result = await _patientLabTestService.GetAllPatientLabTests();
            return Ok (result);
        }

        [HttpGet("GetDatByPAtientId")]
        public async Task<IActionResult> getByPatientId(string patient__id)
        {
            var res = await _patientLabTestService.GetPatientLabTestById(patient__id);
            return Ok(res);
        }
    }
}
