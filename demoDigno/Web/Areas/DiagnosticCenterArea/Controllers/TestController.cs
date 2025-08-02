using Core;
using Core.Enums;
using Humanizer;
using Infra.Dtos;
using Infra.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Web.Areas.DiagnosticCenterArea.Controllers
{
    [Area("DiagnosticCenterArea")]
    public class TestController : Controller
    {
        ITestRepo testRepo;
        ITestStandardValueRepo standardValueRepo;
        IgroupRepo groupRepo;
        IunitRepo unitRepo;
        public TestController(ITestRepo testRepo, ITestStandardValueRepo standardValueRepo, IgroupRepo groupRepo, IunitRepo unitRepo)
        {
            this.testRepo = testRepo;
            this.standardValueRepo = standardValueRepo;
            this.groupRepo = groupRepo;
            this.unitRepo = unitRepo;
        }

        public async Task<IActionResult> Index()
        {
            var tests = await this.testRepo.GetAll();
            return View(tests);
        }      

        public async Task<IActionResult> Create()
        {
            var testGroups = await groupRepo.GetAll();
            var testUnits = await unitRepo.GetAll();

            ViewBag.testgroups = new SelectList(testGroups, "TestGroupID", "TestGroupName");
            ViewBag.testunits = new SelectList(testUnits, "UnitID", "UnitName");

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(TestDto dto)
        {
            var testGroups = await groupRepo.GetAll();
            var testUnits = await unitRepo.GetAll();
            ViewBag.testgroups = new SelectList(testGroups, "TestGroupID", "TestGroupName");
            ViewBag.testunits = new SelectList(testUnits, "UnitID", "UnitName");

            Int64 diagnoid = Convert.ToInt64(HttpContext.Session.GetString("DiagnosticCenterID"));
            dto.DiagnosticCenterID = diagnoid;

            if (ModelState.IsValid)
            {
                var result = await testRepo.Insert(dto);
                if (result.IsSuccess)
                {
                    return RedirectToAction("Index");
                }

                ModelState.AddModelError("", result.Message);
            }
            return View(dto);
        }

        public async Task<IActionResult> Edit(long id)
        {
            var dto = await testRepo.GetById(id);
            if (dto == null) return NotFound();

            var testGroups = await groupRepo.GetAll();
            var testUnits = await unitRepo.GetAll();

            ViewBag.testgroups = new SelectList(testGroups, "TestGroupID", "TestGroupName");
            ViewBag.testunits = new SelectList(testUnits, "UnitID", "UnitName");

            return View(dto);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(TestDto dto)
        {
            var testGroups = await groupRepo.GetAll();
            var testUnits = await unitRepo.GetAll();
            ViewBag.testgroups = new SelectList(testGroups, "TestGroupID", "TestGroupName");
            ViewBag.testunits = new SelectList(testUnits, "UnitID", "UnitName");

            Int64 diagnoid = Convert.ToInt64(HttpContext.Session.GetString("DiagnosticCenterID"));
            dto.DiagnosticCenterID = diagnoid;

            if (ModelState.IsValid)
            {
                var result = await testRepo.Update(dto);
                if (result.IsSuccess)
                {
                    return RedirectToAction("Index");
                }

                ModelState.AddModelError("", result.Message);
            }

            return View(dto);
        }

        public async Task<IActionResult> Details(Int64 id)
        {
            var dto = await testRepo.GetById(id);
            if (dto == null) return NotFound();

            return View(dto);
        }

        public async Task<IActionResult> DeleteConfirmed(Int64 id)
        {
            var result = await testRepo.Delete(id);
            if (result.IsSuccess)
            {
                return RedirectToAction("Index");
            }
            ModelState.AddModelError("", result.Message);
            return View("Index", await testRepo.GetAll());
        }




    }
}
 