using Core;
using Infra.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Web.Areas.AdminArea.Controllers
{
    [Area("AdminArea")]
    public class EmployeeController : Controller
    {
        IEmployeeRepo employeeRepo;
        IDiagnosticCenterRepo diagnosticCenterRepo;
        public EmployeeController(IEmployeeRepo employeeRepo, IDiagnosticCenterRepo diagnosticCenterRepo)
        {
            this.employeeRepo = employeeRepo;
            this.diagnosticCenterRepo = diagnosticCenterRepo;
        }

        public async Task< IActionResult >Index()
        {
            var employees=await this.employeeRepo.GetAll();
            return View(employees);
        }
        [HttpGet]
        public async Task< IActionResult> Create()
        {

            var diagnocenter = await this.diagnosticCenterRepo.GetAll();
            ViewBag.diagnocenter = new SelectList(diagnocenter, "DiagnoCenterID", "CenterName");

            return View();

        }
        [HttpPost]
        public async Task<IActionResult> Create(Employee rec)
        {
            var diagnocenter = await this.diagnosticCenterRepo.GetAll();
            ViewBag.diagnocenter = new SelectList(diagnocenter, "DiagnoCenterID", "CenterName");

            TempData["Message"] = "";
            if (ModelState.IsValid)
            {
                var res = await this.employeeRepo.Create(rec);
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
            var rec = await this.employeeRepo.FindById(id);

            var diagnocenter = await this.diagnosticCenterRepo.GetAll();
            ViewBag.diagnocenter = new SelectList(diagnocenter, "DiagnoCenterID", "CenterName",rec.DiagnoCenterID);

            return View(rec);

        }

        [HttpPost]
        public async Task<IActionResult> Edit(Employee rec)
        {

            TempData["Message"] = "";
            if (ModelState.IsValid)
            {
                var res = await this.employeeRepo.Update(rec);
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
                var diagnocenter = await this.diagnosticCenterRepo.GetAll();
                ViewBag.diagnocenter = new SelectList(diagnocenter, "DiagnoCenterID", "CenterName", rec.DiagnoCenterID);
            }
            return View(rec);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(Int64 id)
        {
            var res = await this.employeeRepo.Delete(id);
            TempData["Message"] = res.Message;
            return RedirectToAction("Index");
        }
    }
}

