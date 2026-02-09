using Microsoft.AspNetCore.Mvc;
using ServiceConnect.BL;
using ServiceConnect.Models;
using System.Linq;

namespace ServiceConnect.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class RequestsController : Controller
    {
        IProviders ClsProviders;
        IServices ClsServices;
        IRequest Clsrequest;
        ServiceConnectContext _Dbcontext;
        public RequestsController(IProviders providers, IServices services, IRequest clsrequest, 
            ServiceConnectContext serviceConnectContext)
        {
            ClsProviders = providers;
            ClsServices = services;
            Clsrequest = clsrequest;
            _Dbcontext = serviceConnectContext;
        }
        public IActionResult List()
        {
            return View(Clsrequest.GetAllRequests());
        }

        public IActionResult AddRequest()
        {
            
            ViewBag.listServices = ClsServices.GetAllSevices().Select(
                s => new
                {
                    s.Id,
                    s.Name,
                }).ToList();
            ViewBag.listProviders = ClsProviders.GetAllProviders().Select(
                p => new
                {
                    p.Id,
                    p.Name,
                }).ToList();
            return View(Clsrequest.GetAllRequests());
        }

        public IActionResult GetProvidersByServiceId(int? id)
        {
            var providerIds = _Dbcontext.
                TbServiesProviders.
                Where(s => s.ServiesId == id).Select(p => p.ProvideId).ToList();

            var providers = _Dbcontext.TbProvides.
                Where(p => providerIds.Contains(p.Id))
                .Select(p => new
                {
                    p.Id,
                    p.Name,
                }).ToList();
            ViewBag.listServices = ClsServices.GetAllSevices().Select(
                s => new
                {
                    s.Id,
                    s.Name,
                }).ToList();

            ViewBag.serviceId = id;
            ViewBag.listProviders = providers.Count > 0 ? providers : ClsProviders.GetAllProviders().Select(
                       p => new
                       {
                        p.Id,
                          p.Name,
                        }).ToList();

            return View("AddRequest");

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Save(int? serviceId,int? provideId)
        {
            if(serviceId == null || provideId == null )
            {

                ViewBag.listServices = ClsServices.GetAllSevices().Select(
                    s => new
                    {
                        s.Id,
                        s.Name,
                    }).ToList();
                ViewBag.listProviders = ClsProviders.GetAllProviders().Select(
                    p => new
                    {
                        p.Id,
                        p.Name,
                    }).ToList();
                return View("AddRequest");
            }
            Clsrequest.Save(serviceId, provideId);
            return RedirectToAction("Index","Home");

        }

        public IActionResult Delete(int? id)
        {
            if(id != null)
            {
                Clsrequest.Delete(id);
            }

            return RedirectToAction("List");
        }
    }
}
