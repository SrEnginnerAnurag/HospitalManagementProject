using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HospitalDoctorAPIProject.Controllers
{
    ////[Authorize]
    //[Route("api/[controller]")]
    //[ApiController]
    //public class ApplicationController : ControllerBase
    //{
    //    //[Authorize(Roles ="Doctor")]
    //    //[Authorize(Roles ="Patient")]
    //    [HttpGet("Admin")]
    //    [Authorize(Roles = "Admin")]
    //    public IActionResult Details() 
    //    {
    //        return Ok("Admin Authurised.");
    //    }

    //    [HttpGet("Doctor")]
    //    [Authorize(Roles = "doctor")]
    //    public IActionResult Details2()
    //    {
    //        return Ok("Doctor Authurised.");
    //    }

    //    [HttpGet("Patient")]
    //    [Authorize(Roles = "patient , doctor")]
       
    //    public IActionResult Details3()
    //    {
    //        return Ok("Patient And Doctor Both Authurised. ");
    //    }

    //    [HttpGet("Nurse")]
    //    [Authorize(Roles = "nurse")]
    //    public IActionResult Details4()
    //    {
    //        return Ok("Nurse Authurised.");
    //    }


    //    //[HttpGet("servererror")]
    //    //public IActionResult ThrowServerError() => throw new Exception("Fatal error"); // 500 Error  Jab koi unknown ya unexpected fatal issue hota hai application mein.


    //}
}
