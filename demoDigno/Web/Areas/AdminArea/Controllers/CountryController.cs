using Core;
using Infra.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;

namespace Web.Areas.AdminArea.Controllers
{
    [Area("AdminArea")]
    
    public class CountryController : Controller
    {
        ICountryRepo countryRepo;

        public CountryController(ICountryRepo countryRepo)
        {
            this.countryRepo = countryRepo;
        }

        public async Task<IActionResult> Index()
        {
            var country = await this.countryRepo.GetAll();
            return View(country);
        }

        [HttpGet]
        public IActionResult Create()
        {
           
            return View();

        }
        [HttpPost]
        public async Task<IActionResult> Create(Country rec)
        {
          
            TempData["Message"] = "";
            if (ModelState.IsValid)
            {
                var res = await this.countryRepo.Create(rec);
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
            var rec = await this.countryRepo.FindById(id);
           
            return View(rec);

        }

        [HttpPost]
        public async Task<IActionResult> Edit(Country rec)
        {
           
            TempData["Message"] = "";
            if (ModelState.IsValid)
            {
                var res = await this.countryRepo.Update(rec);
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
            var res = await this.countryRepo.Delete(id);
            TempData["Message"] = res.Message;
            return RedirectToAction("Index");
        }
    }
}
