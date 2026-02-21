using HospitalApplicationAPIProject.AppDtosFolder.PrescriptionDtosFolder;
using HospitalApplicationAPIProject.ApplicationRepoFolder.PrescriptionFolder.IserviceFolder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HospitalApplicationAPIProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PrescriptionController : ControllerBase
    {
        private readonly IPrescriptionService _prescriptionService;
        public PrescriptionController(IPrescriptionService prescriptionService)
        {
            _prescriptionService = prescriptionService;
        }


        [HttpPost("Patient Prescription")]
        public async Task<IActionResult> PrescriptionCreate(PrescriptionCreateDto prescriptionCreateDto)
        {
            var result =  await _prescriptionService.CreatePrescriptionAsync(prescriptionCreateDto);
            return Ok(result);
        }


        [HttpGet("Get Patient PrescriptionDetails")]
        public async Task<IActionResult> PatientPrescription(string Doctor_Id, string patient_Id)
        {
            var getprescription = await _prescriptionService.GetPrescriptionByDrIdAsync(Doctor_Id , patient_Id);
            return Ok(getprescription);
        }
    }
}
