using Core;
using Infra.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories
{
    public  interface ITestRequestTestsRepo :IGeneric<TestRequestTests>
    {
        Task InsertMultiple(TestRequestTestDto dto);
        Task<TestRequestTests> GetByTestIdAndRequestId(long testId, long requestId);

    }
}
