using Core;
using Infra.Database;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories
{
    public  class TestGroupRepo:GenericRepo<TestGroup>,ITestGroupRepo
    {
        DiagnoDB db;
        public TestGroupRepo(DiagnoDB db):base(db)
        {
            this.db = db;
        }

        //public async Task<List<DiagnosticCenter>> GetAlldigo()
        //{
        //    var v = await this.db.DiagnosticCenters.ToListAsync();
        //    return v;
        //}
    }
}
