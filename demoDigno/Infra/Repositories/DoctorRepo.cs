using Core;
using Infra.Database;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories
{
    public  class DoctorRepo :GenericRepo<Doctor>,IDoctorRepo

    {
        DiagnoDB db;
        public DoctorRepo(DiagnoDB db):base(db)
        {
            this.db = db;
        }
    }
}
