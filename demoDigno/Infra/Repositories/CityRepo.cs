using Core;
using Infra.Database;
using Infra.Dtos;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories
{
    public class CityRepo:GenericRepo<City>,ICityRpo
    {
        DiagnoDB db;
        public CityRepo(DiagnoDB db):base(db) 
        {
            this.db = db;
        }

       
    }
    
}