using Core;
using Infra.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations.Schema;
using System.Threading.Tasks;

namespace Web.Areas.AdminArea.Controllers
{
    [Area("AdminArea")]
    public class DiagnosticCenterController : Controller
    {
       IDiagnosticCenterRepo diagnosticCenterRepo;
        IDiagnosticCompanyRepo diagnosticCompanyRepo;
        

        public DiagnosticCenterController(IDiagnosticCenterRepo diagnosticCenterRepo, IDiagnosticCompanyRepo diagnosticCompanyRepo )   
        {
            this.diagnosticCenterRepo = diagnosticCenterRepo;
            this.diagnosticCompanyRepo =  diagnosticCompanyRepo;
        }

        public async Task<IActionResult> Index()
        {
            var diagnosticCenters= await this. diagnosticCenterRepo.GetAll();
            return View(diagnosticCenters);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var dignocompany = await this.diagnosticCompanyRepo.GetAll();
            ViewBag.dignocompany = new SelectList(dignocompany , "DiagnosticComapanyID", "DiagnosticComapanyName");

            return View();

        }
        [HttpPost]
        public async Task<IActionResult> Create(DiagnosticCenter rec)
        {
            var dignocompany = await this.diagnosticCompanyRepo.GetAll();
            ViewBag.dignocompany = new SelectList(dignocompany, "DiagnosticComapanyID", "DiagnosticComapanyName");


            TempData["Message"] = "";
            if (ModelState.IsValid)
            {
                var res = await this.diagnosticCenterRepo.Create(rec);
                if (res.IsSuccess)
                {
                    TempData["Message"] = res.Message;
                    return RedirectToAction("Index");
                }
                else
                {
                    ModelState.AddModelError("", res.Message);
                    return View(rec);
                }
            }
            return View(rec);
        }


        [HttpGet]
        public async Task<IActionResult> Edit(Int64 id)
        {
            var rec = await this.diagnosticCenterRepo.FindById(id);

            var dignocompany = await this.diagnosticCompanyRepo.GetAll();
            ViewBag.dignocompany = new SelectList(dignocompany, "DiagnosticComapanyID", "DiagnosticComapanyName",rec.DiagnosticCompanyID);

            return View(rec);

        }

        [HttpPost]
        public async Task<IActionResult> Edit(DiagnosticCenter rec)
        {
            var dignocompany = await this.diagnosticCompanyRepo.GetAll();
            ViewBag.dignocompany = new SelectList(dignocompany, "DiagnosticComapanyID", "DiagnosticComapanyName",rec.DiagnosticCompanyID);

            TempData["Message"] = "";
            if (ModelState.IsValid)
            {
                var res = await this.diagnosticCenterRepo.Update(rec);
                if (res.IsSuccess)
                {
                    TempData["Message"] = res.Message;
                    return RedirectToAction("Index");
                }
                else
                {
                    ModelState.AddModelError("", res.Message);
                    return View(rec);
                }
            }
            return View(rec);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(Int64 id)
        {
            var res = await this.diagnosticCenterRepo.Delete(id);
            TempData["Message"] = res.Message;
            return RedirectToAction("Index");
        }
    }
}

