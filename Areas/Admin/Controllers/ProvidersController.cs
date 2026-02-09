using Microsoft.AspNetCore.Mvc;
using ServiceConnect.BL;
using ServiceConnect.Models;

namespace ServiceConnect.Areas.Admin.Controllers
{

    [Area("Admin")]
    public class ProvidersController : Controller
    {
        IProviders ClsProviders;
        IServices  ClsServices;
        IServiceProviders ClsServiceProviders;
        public ProvidersController(IProviders providers, IServices services, IServiceProviders serviceProviders)
        {
            ClsProviders = providers;
            ClsServices = services;
            ClsServiceProviders = serviceProviders;
        }
        public IActionResult List()
        {
            return View(ClsProviders.GetAllProviders());
        }

        public IActionResult AddAndEdit(int? id)
        {
            TbProvides Provides = new TbProvides();
            ViewBag.listServices = ClsServices.GetAllSevices().Select(
                s=>new
                {
                    s.Id,
                    s.Name,
                }).ToList();

            if (id != null)
            {
                Provides = ClsProviders.Edit(id);
            }
            return View(Provides);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Save(TbProvides tbProvides,int[] selectedServices,int Price)
        {
            if (!ModelState.IsValid)
            {
                return View("AddAndEdit", tbProvides);
            }
            ClsProviders.Save(tbProvides);
            ClsServiceProviders.Save(tbProvides.Id, selectedServices, Price);

            return RedirectToAction("List");

        }

        public IActionResult Delete(int? id)
        {
           if(id != null)
            {
                ClsProviders.Delete(id);
            }
            return RedirectToAction("List");
        }
    }
}
