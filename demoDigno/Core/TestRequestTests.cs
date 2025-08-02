using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    [Table("TestRequestTestsTbl")]
    public  class TestRequestTests
    {
        [Key]
        public Int64 TestRequestTestsID {  get; set; }
        public decimal Charges {  get; set; }
        [ForeignKey("Test")]    
        public Int64 TestID { get; set; }
        public virtual Test Test { get; set; }
        [ForeignKey("TestRequest")]
        public Int64 TestRequestID {  get; set; }
        public virtual TestRequest TestRequest { get; set; }
        [ForeignKey("DiagnosticCenter")]
        public Int64 DiagnoCenterID {  get; set; }
        public virtual DiagnosticCenter DiagnosticCenter { get; set; }
    }
}
