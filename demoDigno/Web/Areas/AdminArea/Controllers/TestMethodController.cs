using Core;
using Infra.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Web.Areas.AdminArea.Controllers
{

    [Area("AdminArea")]
    public class TestMethodController : Controller
    {
        ITestMethodRepo testMethodRepo;
        IDiagnosticCenterRepo diagnosticCenterRepo;

        public TestMethodController(ITestMethodRepo testMethodRepo, IDiagnosticCenterRepo diagnosticCenterRepo)
        {
            this.testMethodRepo = testMethodRepo;
            this.diagnosticCenterRepo = diagnosticCenterRepo;
        }

        public async Task<IActionResult> Index()
        {
            var country = await this.testMethodRepo.GetAll();
            return View(country);
        }

        [HttpGet]
        public async Task< IActionResult> Create()
        {
            var diagnocenter = await this.diagnosticCenterRepo.GetAll();
            ViewBag.diagnocenter = new SelectList(diagnocenter, "DiagnoCenterID", "CenterName");

            return View();

        }
        [HttpPost]
        public async Task<IActionResult> Create(TestMethod rec)
        {
            var diagnocenter = await this.diagnosticCenterRepo.GetAll();
            ViewBag.diagnocenter = new SelectList(diagnocenter, "DiagnoCenterID", "CenterName");

            TempData["Message"] = "";
            if (ModelState.IsValid)
            {
                var res = await this.testMethodRepo.Create(rec);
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
            var rec = await this.testMethodRepo.FindById(id);

            var diagnostics = await this.diagnosticCenterRepo.GetAll();
            ViewBag.dignocompanys = new SelectList(diagnostics, "DiagnosticCenterID", "DiagnosticName" , rec.DiagnoCenterID);

            return View(rec);

        }

        [HttpPost]
        public async Task<IActionResult> Edit(TestMethod rec)
        {

            var diagnostics = await this.diagnosticCenterRepo.GetAll();
            ViewBag.dignocompanys = new SelectList(diagnostics, "DiagnosticCenterID", "DiagnosticName", rec.DiagnoCenterID);

            TempData["Message"] = "";
            if (ModelState.IsValid)
            {
                var res = await this.testMethodRepo.Update(rec);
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
            var res = await this.testMethodRepo.Delete(id);
            TempData["Message"] = res.Message;
            return RedirectToAction("Index");
        }
    }
}
