using Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Dtos
{
    public  class CityDto
    {

        public Int64 CityID {  get; set; }
        public string CityName { get; set; }
        public Int64 StateID {  get; set; }
        public Int64 CountryID {  get; set; }
        public Country Country { get; set; }
    }
}
