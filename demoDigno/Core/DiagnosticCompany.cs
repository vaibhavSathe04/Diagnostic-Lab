using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    [Table("DiagnosticCompanyTbl")]
    public  class DiagnosticCompany
    {
        [Key]
        public Int64 DiagnosticComapanyID {  get; set; }
        public string DiagnosticComapanyName {  get; set; }
        public string LogoFilePath {  get; set; }
        public string CompanyEmailID {  get; set; }
        public string RegisteredAddress {  get; set; }

        [ForeignKey("City")]
        public Int64 CityID {  get; set; }
        public virtual City City { get; set; }

        public virtual List<DiagnosticCenter> DiagnosticCenters { get; set; }
    }
}
