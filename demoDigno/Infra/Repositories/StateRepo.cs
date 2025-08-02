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
    public class StateRepo : GenericRepo<State>,IStateRepo
    {
        DiagnoDB dB;
        public StateRepo( DiagnoDB dB ):base(dB )
        {
            this.dB = dB;
        }

        public async Task<IEnumerable<StateDto>> GetAllCountry()
        {
            var res = from t in this.dB.States
                      join t1 in this.dB.Countries
                      on t.CountryID equals t1.CountryID

                      select new StateDto
                      {
                          CountryID = t1.CountryID,
                          StateName = t.StateName,
                          CountryName = t1.CountryName


                      };
            return await res.ToListAsync();
        }

        public async Task<StateDto> GetByIDC(long id)
        {
            var res = from t in this.dB.States
                      join t1 in this.dB.Countries
                      on t.CountryID equals t1.CountryID

                      where t.StateID == id 

                      select new StateDto
                      {
                          CountryID = t1.CountryID,
                          StateName = t.StateName,
                          CountryName = t1.CountryName,
                          StateID = t.StateID


                      };
            return await res.FirstOrDefaultAsync();
        }

        public List<StateDto> GetStateByCountryID(long CountryID)
        {
            var res = from t in dB.States
                      where t.CountryID == CountryID
                      select new StateDto
                      {
                          StateID = t.StateID, // ✅ FIXED
                          StateName = t.StateName,
                      };
            return res.ToList();
        }




        //public async Task<List<StateDto>> GetCountryByID(long id)
        //{
        //    var res = from t in this.dB.States
        //              join t1 in this.dB.Countries
        //              on t.CountryID equals t1.CountryID
        //              select new StateDto
        //              {
        //                  StateID = t.StateID,
        //                  StateName = t.StateName,
        //                  CountryID = t.CountryID,
        //                  CountryName = t1.CountryName,
        //              };
        //    return await res.ToListAsync();
        //}


    }


}