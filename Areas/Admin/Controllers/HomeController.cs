using Microsoft.AspNetCore.Mvc;
using ServiceConnect.BL;
using ServiceConnect.Models;

namespace ServiceConnect.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class HomeController : Controller
    {
        
        public IActionResult Index()
        {
            TbCustomers customers = new TbCustomers();
            return View(customers);
        }
    }
}
