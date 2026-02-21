using JwtAuthenticationWebApi.DtosFolder;
using JwtAuthenticationWebApi.DtosRolsFolder;
using JwtAuthenticationWebApi.RepoFolder.ServiceFolder;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace JwtAuthenticationWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        protected ResponseDto _responseDto;

        public AuthController(IAuthService authService )
        {
            _authService = authService;
            _responseDto = new();
        }

        [HttpPost("DoctorRegistration")]
        public async Task<IActionResult> DoctorRegiter(DoctorDtos doctorDtos)
        {
            var res = await _authService.RegisterDoctorAsync(doctorDtos);

            if (res.Contains("successfully"))
            {
                return Ok(new { success = true, message = res });
            }

            return BadRequest(new { success = false, message = res });
        }

        [HttpPost("PatientRegistration")]
        public async Task<IActionResult> patientRegisration(PatientDtos patientDtos)
        {
            var res = await _authService.PatientRegistration(patientDtos);
            if (res.Contains("successfully"))
            {
                return Ok(new { success = true, message = res });
            }

            return BadRequest(new { success = false, message = res });
        }

        [HttpPost("NurseRegistration")]
        public async Task<IActionResult> nurcesResgitration(NurseDtos nurcesDtos)
        {
            var res = await _authService.NurseRegistration(nurcesDtos);
            if (res.Contains("successfully"))
            {
                return Ok(new { success = true, message = res });
            }

            return BadRequest(new { success = false, message = res });
        }

        [HttpPost("ReceptionistRegistration")]
        public async Task<IActionResult> receptionistRegistration(ReceptionistDtos receptionistDtos)
        {
            var res = await _authService.ReceptionistRegistration(receptionistDtos);
            if (res.Contains("successfully"))
            {
                return Ok(new { success = true, message = res });
            }

            return BadRequest(new { success = false, message = res });
        }

        [HttpPost("AdminRegistration")]
        public async Task<IActionResult> adminRegistration(AdminDtos adminDtos)
        {
            var res = await _authService.AdminRegistration(adminDtos);
            if (res.Contains("successfully"))
            {
                return Ok(new { success = true, message = res });
            }

            return BadRequest(new { success = false, message = res });
        }



        // Login API
        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginDtos loginDtos)
        {
            var result = await _authService.UserLogin(loginDtos);
            if (result.User == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "User Name or password not matched. Please Create Registration.";
                return BadRequest(_responseDto);
            }
            _responseDto.IsSuccess = true;
            _responseDto.Result = result;
            return Ok(result);
        }

        //  Forgot Password API
        [HttpPost("ForgotPassword")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDtos forgotPasswordDtos)
        {
            var res = await _authService.ForgotPassword(forgotPasswordDtos);
            if (res.Contains("OTP")) 
            {
               return Ok(new { success = true, message = res });
            }
            return BadRequest(new { success = false, message = res });
        }

        // Reset Password API
        [HttpPost("ResetPassword")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDtos resetPasswordDtos)
        {
            var res = await _authService.ResetPassword(resetPasswordDtos);

            if (res.Contains("successfully")) 
            {
              return Ok(new { success = true, message = res });
            }

            return BadRequest(new { success = false, message = res });
        }




        [HttpPost("assign-role")]
        public async Task<IActionResult> assignrole(string email, string roleName)
        {
            try
            {
                var success = await _authService.AssignRole(email, roleName);
                return Ok(new { Message = success ? "Role assigned." : "Role assignment failed." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
        }



        // Get All Registration
        [HttpGet("AllDrRegistration")]
        public async Task<IActionResult> GetAllDoctors()
        {
            var doctors = await _authService.GetAllDoctorRegistration();
            return Ok(doctors);
        }

        [HttpGet("AllPatientRegistration")]
        public async Task<IActionResult> GetAllPatient()
        {
            var patient = await _authService.GetAllPatientRegistration();
            return Ok(patient);
        }

        [HttpGet("AllAdminRegistration")]
        public async Task<IActionResult> GetAllAdmin()
        {
            var admin = await _authService.GetAllAdminRegistration();
            return Ok(admin);
        }

        [HttpGet("AllNurseRegistration")]
        public async Task<IActionResult> GetAllNurse()
        {
            var Nurse = await _authService.GetAllNurseRegistration();
            return Ok(Nurse);
        }

        [HttpGet("AllReceptionistRegistration")]
        public async Task<IActionResult> GetAllRecetionist()
        {
            var Receptionist = await _authService.GetAllReceptionistRegistration();
            return Ok(Receptionist);
        }
    }
}
