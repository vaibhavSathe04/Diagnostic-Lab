using Core;
using Infra.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Web.Areas.DiagnosticCenterArea.Controllers
{
    [Area("DiagnosticCenterArea")]
    public class CollectionCenterController : Controller
    {
        ICollectionCenterRepo collectionCenterRepo;
        IDiagnosticCenterRepo diagnosticCenterRepo;

        public CollectionCenterController(ICollectionCenterRepo collectionCenterRepo , IDiagnosticCenterRepo diagnosticCenterRepo)
        {
            this . collectionCenterRepo=collectionCenterRepo;
            this.diagnosticCenterRepo = diagnosticCenterRepo;
        }
        public async Task<IActionResult> Index()
        {
            var collectionCenters = await this.collectionCenterRepo.GetAll();
            return View(collectionCenters);
        }

        [HttpGet]
        public async Task< IActionResult> Create()
        {
            var diagnocenter = await this.diagnosticCenterRepo.GetAll();
            ViewBag.diagnocenter = new SelectList(diagnocenter, "DiagnoCenterID", "CenterName");

            return View();

        }
        [HttpPost]
        public async Task<IActionResult> Create(CollectionCenter rec)
        {
            var diagnocenter = await this.diagnosticCenterRepo.GetAll();
            ViewBag.diagnocenter = new SelectList(diagnocenter, "DiagnoCenterID", "CenterName");

            TempData["Message"] = "";
            if (ModelState.IsValid)
            {
                var res = await this.collectionCenterRepo.Create(rec);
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
            var rec = await this.collectionCenterRepo.FindById(id);

            var diagnocenter = await this.diagnosticCenterRepo.GetAll();
            ViewBag.diagnocenter = new SelectList(diagnocenter, "DiagnoCenterID", "CenterName",rec.DiagnoCenterID);

            return View(rec);

        }

        [HttpPost]
        public async Task<IActionResult> Edit(CollectionCenter rec)
        {

            var diagnocenter = await this.diagnosticCenterRepo.GetAll();
            ViewBag.diagnocenter = new SelectList(diagnocenter, "DiagnoCenterID", "CenterName",rec.DiagnoCenterID);

            TempData["Message"] = "";
            if (ModelState.IsValid)
            {
                var res = await this.collectionCenterRepo.Update(rec);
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
            var res = await this.collectionCenterRepo.Delete(id);
            TempData["Message"] = res.Message;
            return RedirectToAction("Index");
        }
    }
}