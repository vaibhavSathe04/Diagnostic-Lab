using Core.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    [Table("TestRequestTbl")]
    public  class TestRequest
    {
        [Key]
        public Int64 TestRequestID { get; set; }
        public DateTime TestRequestDate { get; set; }

        public int Age { get; set; }
        public StatusEnum TestRequestStatus { get; set; }
        public int ReportslnDays { get; set; }
        [ForeignKey("Patient")]

        public Int64 PatientID { get; set; }
        public virtual Patient Patient { get; set; }
        [ForeignKey("Doctor")]
        public Int64 ReferalDoctorID { get; set; }
        public virtual Doctor Doctor { get; set; }
        [ForeignKey("Staff")]
        public Int64 StaffID { get; set; }
        public virtual Staff Staff { get; set; }
        [ForeignKey("DiagnosticCenter")]
        public Int64? DiagnoCenterID { get; set; }
        public virtual DiagnosticCenter DiagnosticCenter { get; set; }
        public virtual List<TestRequestTests> TestRequestTests { get; set; }
        public virtual List<TestRequestDiscount> TestRequestDiscounts { get; set; }
        public virtual List<TestRequestPayment> TestRequestPayments { get; set; }
        public virtual List<TestReport> TestReports { get; set; }
       

    }
}
