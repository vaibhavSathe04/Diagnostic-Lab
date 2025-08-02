using Core;
using Infra.Database;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories
{
    public  class TestRequestDiscountRepo:GenericRepo<TestRequestDiscount>,ITestRequestDiscountRepo
    {
        DiagnoDB db;
        public TestRequestDiscountRepo (DiagnoDB db):base(db)
        {
            this.db = db;
        }
    }
}
