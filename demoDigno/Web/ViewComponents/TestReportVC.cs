using Infra.Database;
using Infra.Dtos;
using Infra.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Web.ViewComponents
{
    public class TestReportVC:ViewComponent
    {
        DiagnoDB dB;
        public TestReportVC(DiagnoDB dB)
        {
            this.dB = dB;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var testRequest = await dB.TestRequests
                .Include(tr => tr.DiagnosticCenter)
                    .ThenInclude(dc => dc.DiagnosticCompany)
                .OrderByDescending(tr => tr.TestRequestDate)
                .FirstOrDefaultAsync();

            if (testRequest == null || testRequest.DiagnosticCenter == null || testRequest.DiagnosticCenter.DiagnosticCompany == null)
            {
                return View(null); 
            }

            var model = new TestReportVCDto
            {
                CompanyName = testRequest.DiagnosticCenter.DiagnosticCompany.DiagnosticComapanyName,
                CenterName = testRequest.DiagnosticCenter.CenterName,
                Address = testRequest.DiagnosticCenter.Address
            };

            return View(model);
        }
    }
}
