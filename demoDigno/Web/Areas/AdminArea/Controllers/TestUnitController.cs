using Core;
using Infra.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Web.Areas.AdminArea.Controllers
{
    [Area("AdminArea")]
    public class TestUnitController : Controller
    {
        ITestUnitRepo testUnitRepo;
        IDiagnosticCenterRepo diagnosticCenterRepo;

        public TestUnitController (ITestUnitRepo testUnitRepo, IDiagnosticCenterRepo diagnosticCenterRepo)
        {
            this.testUnitRepo = testUnitRepo;
            this.diagnosticCenterRepo = diagnosticCenterRepo;
        }

        public async Task<IActionResult> Index()
        {
            var country = await this.testUnitRepo.GetAll();
            return View(country);
        }

        [HttpGet]
        public async Task<IActionResult >Create()
        {

            var diagnocenter = await this.diagnosticCenterRepo.GetAll();
            ViewBag.diagnocenter = new SelectList(diagnocenter, "DiagnoCenterID", "CenterName");

            return View();

        }
        [HttpPost]
        public async Task<IActionResult> Create(TestUnit rec)
        {
            var diagnocenter = await this.diagnosticCenterRepo.GetAll();
            ViewBag.diagnocenter = new SelectList(diagnocenter, "DiagnoCenterID", "CenterName");


            TempData["Message"] = "";
            if (ModelState.IsValid)
            {
                var res = await this.testUnitRepo.Create(rec);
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
            var diagnocenter = await this.diagnosticCenterRepo.GetAll();
            ViewBag.diagnocenter = new SelectList(diagnocenter, "DiagnoCenterID", "CenterName");

            var rec = await this.testUnitRepo.FindById(id);

            return View(rec);

        }

        [HttpPost]
        public async Task<IActionResult> Edit(TestUnit rec)
        {
            var diagnocenter = await this.diagnosticCenterRepo.GetAll();
            ViewBag.diagnocenter = new SelectList(diagnocenter, "DiagnoCenterID", "CenterName",rec.DiagnoCenterID);

            TempData["Message"] = "";
            if (ModelState.IsValid)
            {
                var res = await this.testUnitRepo.Update(rec);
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
            var res = await this.testUnitRepo.Delete(id);
            TempData["Message"] = res.Message;
            return RedirectToAction("Index");
        }
    }
}

