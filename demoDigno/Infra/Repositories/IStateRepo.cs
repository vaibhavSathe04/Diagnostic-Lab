using Core;
using Infra.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories
{
    public interface IStateRepo:IGeneric<State>

    {
        Task<IEnumerable<StateDto>> GetAllCountry();
        Task<StateDto> GetByIDC(Int64 id);
        List<StateDto> GetStateByCountryID(long  CountryID);

       
       
    }
}
