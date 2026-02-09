using Microsoft.AspNetCore.Mvc;
using ServiceConnect.BL;
using ServiceConnect.Models;

namespace ServiceConnect.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CustomersController : Controller
    {
        ICustomers _ClsCustomer;
        public CustomersController(ICustomers customers)
        {
            _ClsCustomer = customers;
        }
        public IActionResult List()
        {
            return View(_ClsCustomer.GetAllCustomers());
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Save(TbCustomers customers)
        {
            if(!ModelState.IsValid)
            {
                return RedirectToAction("Index","Home");
            }
            _ClsCustomer.Save(customers);
            return RedirectToRoute(new
            {
                area="Admin",
                controller= "Requests",
                action = "AddRequest"
            });
        }
        public IActionResult Delete(int? id)
        {
            if(id != null)
            {
                _ClsCustomer.Delete(id);
            }
            return RedirectToAction("List");
        }

    }
}
