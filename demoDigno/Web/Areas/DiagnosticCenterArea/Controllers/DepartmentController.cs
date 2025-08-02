using Core;
using Infra.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Web.Areas.DiagnosticCenterArea.Controllers
{
    [Area("DiagnosticCenterArea")]
    public class DepartmentController : Controller
    {
       IDepartmentRepo departmentRepo;
        IDiagnosticCenterRepo diagnosticCenterRepo;
        public DepartmentController(IDepartmentRepo departmentRepo, IDiagnosticCenterRepo diagnosticCenterRepo)
        {
            this.departmentRepo = departmentRepo;
            this.diagnosticCenterRepo = diagnosticCenterRepo;
        }

        public async Task<IActionResult> Index()
        {
            var departments = await this.departmentRepo.GetAll();
            return View(departments);
        }

        [HttpGet]
        public async Task< IActionResult> Create()
        {

            var diagnocenter = await this.diagnosticCenterRepo.GetAll();
            ViewBag.diagnocenter = new SelectList(diagnocenter, "DiagnoCenterID", "CenterName");

            return View();

        }
        [HttpPost]
        public async Task<IActionResult> Create(Department rec)
        {

            var diagnocenter = await this.diagnosticCenterRepo.GetAll();
            ViewBag.diagnocenter = new SelectList(diagnocenter, "DiagnoCenterID", "CenterName");

            TempData["Message"] = "";
            if (ModelState.IsValid)
            {
                var res = await this.departmentRepo.Create(rec);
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
            var rec = await this.departmentRepo.FindById(id);

            var diagnocenter = await this.diagnosticCenterRepo.GetAll();
            ViewBag.diagnocenter = new SelectList(diagnocenter, "DiagnoCenterID", "CenterName",rec.DiagnoCenterID);

            return View(rec);

        }

        [HttpPost]
        public async Task<IActionResult> Edit(Department rec)
        {

            var diagnocenter = await this.diagnosticCenterRepo.GetAll();
            ViewBag.diagnocenter = new SelectList(diagnocenter, "DiagnoCenterID", "CenterName", rec.DiagnoCenterID);

            TempData["Message"] = "";
            if (ModelState.IsValid)
            {
                var res = await this.departmentRepo.Update(rec);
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
            var res = await this.departmentRepo.Delete(id);
            TempData["Message"] = res.Message;
            return RedirectToAction("Index");
        }
    }
}

