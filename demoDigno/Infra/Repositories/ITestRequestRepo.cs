using Core;
using Infra.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories
{
    public  interface ITestRequestRepo
    {
        Task<List<TestRequest>> GetAll();
        Task<RepoResultDto> Insert(TestRequestDto dto);
        Task<RepoResultDto> Update(TestRequestDto dto);
        Task<TestRequestDto>GetByID(Int64 id);
        Task<RepoResultDto> DeleteTest(long id);
        Task<TestRequestTests> GetByTestIdAndRequestId(int TestID, Int64 TestRequestTestsID);
        Task InsertMultipleAsync(List<TestRequestTests> testRequestTestsList);
        Task<TestRequestDetailsDto> GetFullDetails(long id);


    }
}
