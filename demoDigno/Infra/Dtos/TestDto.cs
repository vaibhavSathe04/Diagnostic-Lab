using Core.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Dtos
{
    public  class TestDto
    {
        public long TestID { get; set; }

        [Required(ErrorMessage = "Test Name is required.")]
        public string TestName { get; set; }

        public string TestDescription { get; set; }

        public string TestReportNote { get; set; }

        [Required(ErrorMessage = "Charges are required.")]
        public string Charges { get; set; }

        [Required(ErrorMessage = "Test Group is required.")]
        public long TestGroupID { get; set; }

        [Required(ErrorMessage = "Unit is required.")]
        public long UnitID { get; set; }


        
        

        [Required(ErrorMessage = "Value Type is required.")]
        public ValueTypeEnum ValueType { get; set; }

        [Required(ErrorMessage = "First Value is required.")]
        public decimal FirstValue { get; set; }

        public decimal? LastValue { get; set; }
        public long DiagnosticCenterID { get; set; }

    }
}
