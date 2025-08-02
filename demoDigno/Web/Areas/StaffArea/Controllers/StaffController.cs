using Core;
using Infra.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Web.Areas.StaffArea.Controllers
{
    [Area("StaffArea")]
    public class StaffController : Controller
    {
        IStaffRepo staffRepo;
        IDiagnosticCenterRepo diagnosticCenterRepo;
        public StaffController (IStaffRepo staffRepo, IDiagnosticCenterRepo diagnosticCenterRepo)
        {
            this.staffRepo = staffRepo;
            this.diagnosticCenterRepo = diagnosticCenterRepo;
        }
        public async Task<IActionResult> Index()
        {
            var staff = await this.staffRepo.GetAll();
            return View(staff);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var diagnocenter = await this.diagnosticCenterRepo.GetAll();
            ViewBag.diagnocenter = new SelectList(diagnocenter, "DiagnoCenterID", "CenterName");

            return View();

        }
        [HttpPost]
        public async Task<IActionResult> Create(Staff rec)
        {
            var diagnocenter = await this.diagnosticCenterRepo.GetAll();
            ViewBag.diagnocenter = new SelectList(diagnocenter, "DiagnoCenterID", "CenterName");


            TempData["Message"] = "";
            if (ModelState.IsValid)
            {
                var res = await this.staffRepo.Create(rec);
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
            var rec = await this.staffRepo.FindById(id);

            var diagnocenter = await this.diagnosticCenterRepo.GetAll();
            ViewBag.diagnocenter = new SelectList(diagnocenter, "DiagnoCenterID", "CenterName", rec.DiagnoCenterID);



            return View(rec);

        }

        [HttpPost]
        public async Task<IActionResult> Edit(Staff rec)
        {
            var diagnocenter = await this.diagnosticCenterRepo.GetAll();
            ViewBag.diagnocenter = new SelectList(diagnocenter, "DiagnoCenterID", "CenterName", rec.DiagnoCenterID);

            TempData["Message"] = "";
            if (ModelState.IsValid)
            {
                var res = await this.staffRepo.Update(rec);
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
            var res = await this.staffRepo.Delete(id);
            TempData["Message"] = res.Message;
            return RedirectToAction("Index");
        }
    }
}


