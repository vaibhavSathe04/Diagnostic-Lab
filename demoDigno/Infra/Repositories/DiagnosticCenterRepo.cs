using Core;
using Infra.Database;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories
{
    public  class DiagnosticCenterRepo:GenericRepo<DiagnosticCenter>,IDiagnosticCenterRepo
    {
        DiagnoDB dB;
        public DiagnosticCenterRepo(DiagnoDB dB):base(dB) 
        {
            this.dB = dB;
        }
    }
}
