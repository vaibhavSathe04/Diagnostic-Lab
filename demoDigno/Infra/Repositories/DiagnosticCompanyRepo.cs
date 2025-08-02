using Core;
using Infra.Database;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories
{
    public class DiagnosticCompanyRepo:GenericRepo<DiagnosticCompany>,IDiagnosticCompanyRepo
    {
        DiagnoDB dB;
        
        public DiagnosticCompanyRepo(DiagnoDB dB):base(dB) 
        {
            this.dB = dB;
        }
    }
}
