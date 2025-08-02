using Core;
using Infra.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;

namespace Web.Areas.AdminArea.Controllers
{
    [Area("AdminArea")]

    public class CityController : Controller
    {   
        ICityRpo cityRepo;
        IStateRepo stateRepo;
        ICountryRepo countryRepo;

        public CityController(ICityRpo cityRepo, IStateRepo stateRepo, ICountryRepo countryRepo)
        {
            this.cityRepo = cityRepo;
            this.stateRepo = stateRepo;
            this.countryRepo = countryRepo;
        }

        public async Task<IActionResult> Index()
        {
            var cities = await this.cityRepo.GetAll();
            return View(cities);
        }

        public JsonResult GetStates(Int64 CountryID)
        {
            var res = this.stateRepo.GetStateByCountryID(CountryID)
                      .Select(s => new { stateID = s.StateID, stateName = s.StateName }).ToList();

            return Json(res);
        }



        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var states = await this.stateRepo.GetAll();
            ViewBag.states = new SelectList(states, "StateID", "StateName");

            var countrys= await this.countryRepo.GetAll();
            ViewBag.countrys = new SelectList(countrys,"CountryID", "CountryName");

            return View();

        }
        [HttpPost]
        public async Task<IActionResult> Create(City rec)
        {
            var states = await this.stateRepo.GetAll();
            ViewBag.states = new SelectList(states, "StateID", "StateName");

            var countrys = await this.countryRepo.GetAll();
            ViewBag.countrys = new SelectList(countrys, "CountryID", "CountryName");

            TempData["Message"] = "";
            if (ModelState.IsValid)
            {
                var res = await this.cityRepo.Create(rec);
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
            var rec = await this.cityRepo.FindById(id);
            var states = await this.stateRepo.GetAll();
            ViewBag.states = new SelectList(states, "StateID", "StateName",rec.StateID);

            var countrys = await this.countryRepo.GetAll();
            ViewBag.countrys = new SelectList(countrys, "CountryID", "CountryName",rec.State.CountryID);

            return View(rec);

        }

        [HttpPost]
        public async Task<IActionResult> Edit(City rec)
        {
            

            TempData["Message"] = "";
            if (ModelState.IsValid)
            {
                var res = await this.cityRepo.Update(rec);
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

            var states = await this.stateRepo.GetAll();
            ViewBag.states = new SelectList(states, "StateID", "StateName", rec.StateID);

            var countrys = await this.countryRepo.GetAll();
            ViewBag.countrys = new SelectList(countrys, "CountryID", "CountryName", rec.State.CountryID);
            return View(rec);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(Int64 id)
        {
            var res = await this.cityRepo.Delete(id);
            TempData["Message"] = res.Message;
            return RedirectToAction("Index");
        }

       
    }
}
