using Core;
using Infra.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.DotNet.Scaffolding.Shared.Messaging;

namespace Web.Areas.AdminArea.Controllers
{
    [Area("AdminArea")]

   
    public class PaymentModeController : Controller
    {
        IPaymentModeRepo paymentModeRepo;
        public PaymentModeController(IPaymentModeRepo paymentModeRepo)
        {
            this.paymentModeRepo = paymentModeRepo;
        }

        public async Task<IActionResult> Index()
        {
            var paymentModes= await this.paymentModeRepo.GetAll();
            return View(paymentModes);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(PaymentMode rec)
        {
            TempData["Message"] = "";
            if (ModelState.IsValid)
            {
                var res=await this.paymentModeRepo.Create(rec);
                if (res.IsSuccess)
                {
                    TempData["Message"] = res.Message;
                    return RedirectToAction("Index");
                }
                else
                {
                    ModelState.AddModelError("",res.Message);
                    return View(rec );
                }
            }
            return View(rec);
        }
        [HttpGet]
        public async Task<IActionResult>Edit(Int64 id)
        {
            var rec =await this.paymentModeRepo.FindById(id);
            return View(rec);
        }
        [HttpPost]
        public async Task<IActionResult>Edit(PaymentMode rec)
        {
            TempData["Message"] = "";
                if (ModelState.IsValid)
            {
                var res=await this.paymentModeRepo.Update(rec);
                if (res.IsSuccess)
                {
                    TempData["Message"]=res.Message;
                    return RedirectToAction("Index");
                }
                else
                {
                    ModelState.AddModelError("", res. Message);
                         return View(rec);
                }

            }
                return View(rec );
        }
        [HttpGet]
        public async Task<IActionResult>Delete(Int64 id)
        {
            var res=await this.paymentModeRepo.Delete(id);
            TempData["Message"] = res.Message;
            return RedirectToAction("Index");
        }
    }
}
