using Core;
using Infra.Database;
using Infra.Dtos;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories
{
    public class TestRequestTestsRepo : GenericRepo<TestRequestTests>, ITestRequestTestsRepo
    {
        DiagnoDB dB;
        public TestRequestTestsRepo(DiagnoDB dB) : base(dB)
        {
            this.dB = dB;
        }

        public async Task<TestRequestTests> GetByTestIdAndRequestId(long testId, long requestId)
        {
            return await dB.TestRequestTests
       .FirstOrDefaultAsync(x => x.TestID == testId && x.TestRequestID == requestId);
        }
        

        public async Task InsertMultiple(TestRequestTestDto dto)
        {
            var validTests = dto.Tests
                .Where(t => t.TestID.HasValue && t.Charges.HasValue)
                .Select(t => new TestRequestTests
                {
                    TestID = t.TestID.Value,
                    Charges = t.Charges.Value,
                    TestRequestID = dto.TestRequestID,
                    DiagnoCenterID = (long)dto.DiagnoCenterID
                })
                .ToList();

            if (validTests.Any())
            {
                await dB.TestRequestTests.AddRangeAsync(validTests);
                await dB.SaveChangesAsync();
            }
        }
    }
}
