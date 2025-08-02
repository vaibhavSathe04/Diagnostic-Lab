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
    public class CountryRepo : GenericRepo<Country>,ICountryRepo
    {

        DiagnoDB db;

        public CountryRepo(DiagnoDB db):base(db)
        {
            this.db = db;
        }
    }
}
