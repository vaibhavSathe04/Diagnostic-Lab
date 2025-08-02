using Core;
using Infra.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories
{
    public interface ITestReportRepo:IGeneric<TestReport>
    {
        Task<List<Test>> GetAllTestsWithUnits();
        Task<bool> InsertReportWithDetails(TestReportDto dto, long staffID);
        Task<List<TestUnit>> GetAllUnits();


        Task<List<TestReportSearchDto>> GetReportsAsync(string name, string mobile);
        Task<TestReportFullDto> GetReportDetailsAsync(long testRequestId);

    }
}
