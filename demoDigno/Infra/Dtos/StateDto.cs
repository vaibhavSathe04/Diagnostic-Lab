using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Dtos
{
    public class StateDto
    {
        public Int64 StateID {  get; set; }
        public string StateName { get; set; }
        public Int64 CountryID {  get; set; }
        public string CountryName { get; set; }



    }
}
