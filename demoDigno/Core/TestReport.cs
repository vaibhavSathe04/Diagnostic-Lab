using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    [Table("TestReportTbl")]
    public  class TestReport
    {
        [Key]
        public Int64 TestReportID {  get; set; }
        public DateTime ReportDate {  get; set; }
        public string ReportRemark {  get; set; }
        [ForeignKey("TestRequest")]
        public Int64 TestRequestID {  get; set; }
        public virtual TestRequest TestRequest { get; set; }
        [ForeignKey("Staff")]
        public Int64 GeneratedByStaffID {  get; set; }
        public virtual Staff Staff { get; set; }
        public virtual List<TestReportDet> TestReportDets { get; set; }
        


    }
}
