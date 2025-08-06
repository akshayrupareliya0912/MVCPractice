using Microsoft.AspNetCore.Mvc;

namespace Garage.Controllers
{
    public class TCCController : Controller
    {
        public IActionResult Training()
        {
            return View();
            //return Ok();
            //return NoContent();


            //return BadRequest();
            //return BadRequest("Invalid data");
            //return Unauthorized();
            //return Forbid();
            //return NotFound();
            //return NotFound(new { message = "Resource not found" });
            //return Conflict();
            //return Conflict("Conflict occurred");
        }

        public IActionResult Contact()
        {
         //   return Ok(new { message = "Success" });
            return View();
        }

        public IActionResult More()
        {
            //return Created("https://www.ssminfotech.biz/career", More);
            return View();
        }

    }
}
