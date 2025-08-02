using Core;
using Infra.Database;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories
{
    public class TestStandardValueRepo:GenericRepo<TestStandardValue>,ITestStandardValueRepo
    {
        DiagnoDB db;
        public TestStandardValueRepo(DiagnoDB db):base(db) 
        {
            this.db = db;
        }
    }
}
