using Core;
using Infra.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Web.Areas.DiagnosticCenterArea.Controllers
{
    [Area("DiagnosticCenterArea")]
    public class DoctorController : Controller
    {
        IDoctorRepo doctorRepo;
        IDiagnosticCenterRepo diagnosticCenterRepo;
        public DoctorController(IDoctorRepo doctorRepo, IDiagnosticCenterRepo diagnosticCenterRepo)
        {
            this.doctorRepo = doctorRepo;
            this.diagnosticCenterRepo = diagnosticCenterRepo;
        }
        public async Task<IActionResult> Index()
        {
            var doctors = await this.doctorRepo.GetAll();
            return View(doctors);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var diagnocenter = await this.diagnosticCenterRepo.GetAll();
            ViewBag.diagnocenter = new SelectList(diagnocenter, "DiagnoCenterID", "CenterName");

            return View();

        }
        [HttpPost]
        public async Task<IActionResult> Create(Doctor rec)
        {
            var diagnocenter = await this.diagnosticCenterRepo.GetAll();
            ViewBag.diagnocenter = new SelectList(diagnocenter, "DiagnoCenterID", "CenterName");


            TempData["Message"] = "";
            if (ModelState.IsValid)
            {
                var res = await this.doctorRepo.Create(rec);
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
            var rec = await this.doctorRepo.FindById(id);

            var diagnocenter = await this.diagnosticCenterRepo.GetAll();
            ViewBag.diagnocenter = new SelectList(diagnocenter, "DiagnoCenterID", "CenterName",rec.DiagnoCenterID);

            return View(rec);

        }

        [HttpPost]
        public async Task<IActionResult> Edit(Doctor rec)
        {

            var diagnocenter = await this.diagnosticCenterRepo.GetAll();
            ViewBag.diagnocenter = new SelectList(diagnocenter, "DiagnoCenterID", "CenterName", rec.DiagnoCenterID);

            TempData["Message"] = "";
            if (ModelState.IsValid)
            {
                var res = await this.doctorRepo.Update(rec);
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
            var res = await this.doctorRepo.Delete(id);
            TempData["Message"] = res.Message;
            return RedirectToAction("Index");
        }
    }
}