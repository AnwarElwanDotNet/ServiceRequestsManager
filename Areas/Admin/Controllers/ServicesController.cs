using Microsoft.AspNetCore.Mvc;
using ServiceConnect.BL;
using ServiceConnect.Models;

namespace ServiceConnect.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ServicesController : Controller
    {
        IServices ClsServices;
        public ServicesController(IServices services)
        {
            ClsServices = services;
        }
        public IActionResult List()
        {
            return View(ClsServices.GetAllSevices());
        }

        public IActionResult AddAndEdit(int? id)
        {
            TbServices services = new TbServices();
            if(id != null)
            {
                services =  ClsServices.Edit(id);
            }
            return View(services);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Save(TbServices services)
        {
           if(!ModelState.IsValid)
            {
                return View("AddAndEdit", services);
            }
            ClsServices.Save(services);
            return RedirectToAction("List");
        }

        public IActionResult Delete(int? id)
        {
            if(id != null)
            {
                ClsServices.Delete(id);
            }
            return RedirectToAction("List");
        }
    }
}
