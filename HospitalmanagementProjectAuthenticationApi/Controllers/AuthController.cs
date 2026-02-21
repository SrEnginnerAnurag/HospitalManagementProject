using HospitalmanagementProjectAuthenticationApi.ModelFolder.DtosFolder;
using HospitalmanagementProjectAuthenticationApi.RepoFolder.ServiceFolder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HospitalmanagementProjectAuthenticationApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }


        [HttpPost("Register")]
        public async Task<IActionResult> data(RagistrationDtos ragistrationDtos) 
        {
            await _authService.CreateResistrationUSer(ragistrationDtos);
            return Ok("Register Successfully.");
        }


        [HttpPost("Login")]
        public async Task<IActionResult> UserLogin(LoginDtos loginDtos)
        {
            var result =  await _authService.UserLogin(loginDtos);
            return Ok($"Congratulation! Login Successfully.  --> token is : {result}");
        }
    }
}
