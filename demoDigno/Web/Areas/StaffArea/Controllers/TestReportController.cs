using Infra.Dtos;
using Infra.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Web.Areas.StaffArea.Controllers
{
    [Area("StaffArea")]
    public class TestReportController : Controller
    {
        ITestReportRepo testReportRepo;
        public TestReportController(ITestReportRepo testReportRepo)
        {
            this.testReportRepo = testReportRepo;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var data = await testReportRepo.GetReportsAsync(null, null);
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> Search(string name="", string mobile="")
        {
            var data = await testReportRepo.GetReportsAsync(name, mobile);
            return View("Index", data); 
        }


        public async Task<IActionResult> ViewReportAsync(long reqid,long pid)
        {
            var reportDto = await testReportRepo.GetReportDetailsAsync(reqid);
            return View(reportDto);
        }
    }
}
