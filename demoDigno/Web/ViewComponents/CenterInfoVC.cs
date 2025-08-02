using Infra.Database;
using Infra.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Web.ViewComponents
{
    public class CenterInfoVC:ViewComponent
    {
        DiagnoDB dB;
        public CenterInfoVC(DiagnoDB dB)
        {
            this.dB = dB;
        }
        public async Task<IViewComponentResult> InvokeAsync(long centerId)
        {
            var data = await dB.DiagnosticCenters
                .Include(x => x.DiagnosticCompany)
                .Where(x => x.DiagnoCenterID == centerId)
                .Select(x => new CenterInfoViewModel
                {
                    CenterName = x.CenterName,
                    Address = x.Address,
                    CompanyName = x.DiagnosticCompany.DiagnosticComapanyName
                }).FirstOrDefaultAsync();

            return View(data);
        }
    }
}
