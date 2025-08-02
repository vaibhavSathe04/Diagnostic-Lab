using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    [Table("TestRequestDiscountTbl")]
    public  class TestRequestDiscount
    {
        [Key]
        public Int64 TestRequestDiscountID {  get; set; }
        public decimal PercentageAmt {  get; set; }
        public bool IsPercentile {  get; set; }
        public decimal DiscountAmt {  get; set; }
        [ForeignKey("TestRequest")]
        public Int64 TestRequestID {  get; set; }
        public virtual TestRequest TestRequest { get; set; }
        [ForeignKey("DiagnosticCenter")]
        public Int64 DiagnoCenterID {  get; set; }
        public virtual DiagnosticCenter DiagnosticCenter { get; set; }

    }
}
