using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    [Table("TestMethodTbl")]        

    public class TestMethod
    {
        [Key]
        public Int64 TestMethodID {  get; set; }
        public string TestMethodName {  get; set; }
        public string TestMethodDescription { get; set; }
        [ForeignKey("DiagnosticCenter")]
        public Int64 DiagnoCenterID {  get; set; }
        public virtual DiagnosticCenter DiagonsticCenter { get; set; }
    }
}
