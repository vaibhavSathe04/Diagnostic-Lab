using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    [Table("TestTbl")]
    public  class Test
    {
        [Key]
        public Int64 TestID {  get; set; }
        public string TestName {  get; set; }
        public string TestDescription { get; set; }
        public string TestReportNote {  get; set; }
        public string Charges {  get; set; }

        [ForeignKey("DiagnosticCenter")]
        public Int64 DaignosticCenterID {  get; set; }
        public virtual DiagnosticCenter DiagnosticCenter { get; set; }
        public virtual List<TestRequestTests> TestRequestTests { get; set; }
        public virtual List<TestReportDet> TestReportDets { get; set; }
        public virtual List<TestStandardValue> TestStandardValues { get; set; }
        [ForeignKey("TestGroup")]
        public long TestGroupID { get; set; }
        public virtual TestGroup TestGroup { get; set; }
        [ForeignKey("TestUnit")]
        public long UnitID { get; set; }
        public virtual TestUnit TestUnit { get; set; }



        public Test()
        {
            TestStandardValues = new List<TestStandardValue>();
        }
    }
}
