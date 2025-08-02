using Infra.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Web.Areas.StaffArea.Controllers
{
    [Area("StaffArea")]
    public class ReportsController : Controller
    {
        IReportsRepo ReportsRepo;
        public ReportsController(IReportsRepo ReportsRepo) 
        {
            this.ReportsRepo = ReportsRepo;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(DateTime reportDate)
        {
            var data = ReportsRepo.GetCollectionReportByDate(reportDate);
            ViewBag.ReportDate = reportDate.ToString("dd-MM-yyyy");
            return View(data);
        }

        public IActionResult pendReq()
        {
            var data = ReportsRepo.GetPendingReports();
            return View(data);
        }
    }
}
