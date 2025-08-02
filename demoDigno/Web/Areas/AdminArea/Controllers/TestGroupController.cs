using Core;
using Infra.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Web.Areas.AdminArea.Controllers
{
    [Area("AdminArea")]
    public class TestGroupController : Controller
    {
        ITestGroupRepo testGroupRepo;
        IDiagnosticCenterRepo diagnosticCenterRepo;
        public TestGroupController(ITestGroupRepo testGroupRepo ,IDiagnosticCenterRepo diagnosticCenterRepo)
        {
            this.testGroupRepo = testGroupRepo;
            this.diagnosticCenterRepo = diagnosticCenterRepo;

        }

        public async Task< IActionResult> Index()
        {
            var testGroup = await this.testGroupRepo.GetAll();
            return View(testGroup);
        }
        [HttpGet]
        public async Task< IActionResult> Create()
        {
            var diagnocenter = await this.diagnosticCenterRepo.GetAll();
            ViewBag.diagnocenter = new SelectList(diagnocenter, "DiagnoCenterID", "CenterName");

            return View();

        }
        [HttpPost]
        public async Task<IActionResult> Create(TestGroup rec)
        {


            TempData["Message"] = "";
            if (ModelState.IsValid)
            {
                var res = await this.testGroupRepo.Create(rec);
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
                ViewBag.diagnocenter = new SelectList(diagnocenter, "DiagnoCenterID", "CenterName");
            }
            return View(rec);

        }


        [HttpGet]
        public async Task<IActionResult> Edit(Int64 id)
        {
            var rec = await this.testGroupRepo.FindById(id);

            var diagnocenter = await this.diagnosticCenterRepo.GetAll();
            ViewBag.diagnocenter = new SelectList(diagnocenter, "DiagnoCenterID", "CenterName",rec.DiagnoCenterID);

            return View(rec);

        }

        [HttpPost]
        public async Task<IActionResult> Edit(TestGroup rec)
        {

           

            TempData["Message"] = "";
            if (ModelState.IsValid)
            {
                var res = await this.testGroupRepo.Update(rec);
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
            var res = await this.testGroupRepo.Delete(id);
            TempData["Message"] = res.Message;
            return RedirectToAction("Index");
        }
    }
}

