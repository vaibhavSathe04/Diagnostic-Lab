using Infra.Database;
using Infra.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Web.Areas.AdminArea.Controllers
{
    [Area("AdminArea")]
    public class ReportsController : Controller
    {
        IReportsRepo reportsRepo;
        DiagnoDB dB;
        public ReportsController(IReportsRepo reportsRepo, DiagnoDB dB)
        {
            this.reportsRepo = reportsRepo;
            this.dB = dB;
        }

        public IActionResult Index()
        {
            var model = reportsRepo.GetCenterWiseCollection();
            return View(model);
        }

        public IActionResult centrColl()
        {
            ViewBag.CenterList = new SelectList(dB.DiagnosticCenters.ToList(), "DiagnoCenterID", "CenterName");
            return View();
        }

        [HttpPost]
        public IActionResult centrColl(Int64 DiagnoCenterID, DateTime FromDate, DateTime ToDate)
        {
            var data = reportsRepo.GetCentralizedCollection(DiagnoCenterID, FromDate, ToDate);
            ViewBag.CenterList = new SelectList(dB.DiagnosticCenters.ToList(), "DiagnoCenterID", "CenterName", DiagnoCenterID);
            ViewBag.Total = data.Sum(x => x.Amount);

            ViewBag.SelectedCenterID = DiagnoCenterID;
            return View(data);
        }
    }
}
