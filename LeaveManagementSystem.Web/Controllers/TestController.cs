using LeaveManagementSystem.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace LeaveManagementSystem.Web.Controllers
{
    public class TestController : Controller
    {
        public IActionResult Index()
        {
            var data = new TestViewModel
            {
                Name = "Amit Sharma ",
                DateOfBirth = new DateTime(1997, 09, 27)
            };
            return View(data);
        }
    }
}
