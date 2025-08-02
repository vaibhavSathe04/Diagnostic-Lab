using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    [Table("TestUnitTbl")]
    public  class TestUnit
    {
        [Key]
        public Int64 UnitID {  get; set; }
        public string UnitName { get; set; } 
        public string UnitDescription { get; set; }
        [ForeignKey("DiagnosticCenter")]
        public Int64 DiagnoCenterID {  get; set; }
        public virtual DiagnosticCenter DiagnosticCenter { get; set; }
        public virtual List<TestReportDet> TestReportDets { get; set; }
        public virtual List<Test> Tests { get; set; }


    }
}
