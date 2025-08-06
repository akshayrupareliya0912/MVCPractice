using Microsoft.AspNetCore.Mvc;

namespace Garage.Controllers
{
    public class ASMController : Controller
    {
        public IActionResult Aveva()
        {
            //return Redirect("https://www.ssminfotech.biz/aveva");
            return View();
        }
        public IActionResult Stratus()
        {
            //return RedirectToAction("Stratus", "ASM");
            var employees = new List<Dictionary<string, string>>
        {
            new Dictionary<string, string>
            {
                { "Name", "Akshay" },
                { "Gender", "Male" },
                { "City", "Surat" }
            },
            new Dictionary<string, string>
            {
                { "Name", "Siddhi" },
                { "Gender", "Female" },
                { "City", "Mumbai" }
            },
            new Dictionary<string, string>
            {
                { "Name", "Lucky" },
                { "Gender", "Male" },
                { "City", "Delhi" }
            }
        };

            ViewBag.Employees = employees;
            return View();
            
            
        }
        public IActionResult Matrikan()
        {
            //return RedirectToRoute("Matrikan");
            //return LocalRedirect("/ASM/Aveva");
            return View();
        }
        

            
    }
}
