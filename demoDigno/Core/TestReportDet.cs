using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    [Table("TestReportDetTbl")]
    public  class TestReportDet
    {
        [Key]
        public Int64 TestReportDetID {  get; set; }
        public string StandardValue {  get; set; }
        public string ActualValue {  get; set; }
        [ForeignKey("TestReport")]
        public Int64 TestReportID {  get; set; }
        public virtual TestReport TestReport { get; set; }
        [ForeignKey("Test")]
        public Int64 TestID {  get; set; }
        public virtual Test Test { get; set; }
        [ForeignKey("TestUnit")]
        public Int64 TestUnitID {  get; set; }
        public virtual TestUnit TestUnit { get; set; }
        
    }
}
