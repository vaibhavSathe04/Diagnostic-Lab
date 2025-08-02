using Core;
using Infra.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories
{
    public  interface ITestRepo
    {
        Task<List<Test>> GetAll();
        Task<RepoResultDto> Insert(TestDto book);
        Task<RepoResultDto> Update(TestDto dto);
        Task<TestDto> GetById(long id);
        Task<RepoResultDto> Delete(long id);



    }
}
