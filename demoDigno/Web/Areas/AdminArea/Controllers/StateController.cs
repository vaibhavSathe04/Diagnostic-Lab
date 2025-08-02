using Core;
using Infra.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;

namespace Web.Areas.AdminArea.Controllers
{
    [Area("AdminArea")]

    public class StateController : Controller
    {
        IStateRepo stateRepo;
        ICountryRepo countryRepo;

        public StateController(IStateRepo stateRepo, ICountryRepo countryRepo)
        {
            this.stateRepo = stateRepo;
            this.countryRepo = countryRepo;
        }

        public async Task<IActionResult> Index()
        {
            var states = await this.stateRepo.GetAll();
            return View(states);
        }

        [HttpGet]
        public async Task< IActionResult> Create()
        {
            var countrys = await this.countryRepo.GetAll();
            ViewBag.countrys = new SelectList(countrys, "CountryID", "CountryName");

            return View();

        }
        [HttpPost]
        public async Task<IActionResult> Create(State rec)
        {
            var countrys = await this.countryRepo.GetAll();
            ViewBag.countrys = new SelectList(countrys, "CountryID", "CountryName");

            TempData["Message"] = "";
            if (ModelState.IsValid)
            {
                var res = await this.stateRepo.Create(rec);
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
            var rec = await this.stateRepo.FindById(id);
            var countrys = await this.countryRepo.GetAll();
            ViewBag.countrys = new SelectList(countrys, "CountryID", "CountryName",rec.CountryID);

            return View(rec);

        }

        [HttpPost]
        public async Task<IActionResult> Edit(State rec)
        {
            var countrys = await this.countryRepo.GetAll();
            ViewBag.countrys = new SelectList(countrys, "CountryID", "CountryName", rec.CountryID);

            TempData["Message"] = "";
            if (ModelState.IsValid)
            {
                var res = await this.stateRepo.Update(rec);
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
            var res = await this.stateRepo.Delete(id);
            TempData["Message"] = res.Message;
            return RedirectToAction("Index");
        }
    }
}
