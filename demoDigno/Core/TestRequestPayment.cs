using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    [Table("TestRequestPaymentTbl")]
    public  class TestRequestPayment
    {
        [Key]
        public Int64 TestRequestPaymentID {  get; set; }
        public DateTime PaymentDate { get; set; }
        public string PaymentNote {  get; set; }
        public decimal Amount {  get; set; }

        [ForeignKey("Staff")]
        public Int64 CollectedByStaffID {  get; set; }
        public virtual Staff Staff { get; set; }

        [ForeignKey("PaymentMode")]
        public Int64 PaymentModeID {  get; set; }
        public virtual PaymentMode PaymentMode { get; set; }
        [ForeignKey("TestRequest")]
        public Int64 TestRequestID {  get; set; }
        public virtual TestRequest TestRequest { get; set; }
        [ForeignKey("DiagnosticCenter")]
        public Int64 DiagnoCenterID {  get; set; }
        public virtual DiagnosticCenter DiagnosticCenter { get; set; }
    }
}
