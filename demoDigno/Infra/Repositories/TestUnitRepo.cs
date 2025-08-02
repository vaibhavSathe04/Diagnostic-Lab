using Core;
using Infra.Database;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories
{
    public  class TestUnitRepo: GenericRepo<TestUnit>,ITestUnitRepo
    {
        DiagnoDB dB;
        public TestUnitRepo(DiagnoDB dB):base(dB) 
        {
            this.dB = dB;
        }
    }
}
