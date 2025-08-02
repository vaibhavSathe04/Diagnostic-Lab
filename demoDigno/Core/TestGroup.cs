using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    [Table("TestGroupTbl")]
    public class TestGroup
    {
        [Key]
        public Int64 TestGroupID {  get; set; }
        public string TestGroupName {  get; set; }
        [ForeignKey("DiagnosticCenter")]
        public Int64 DiagnoCenterID {  get; set; }
        public virtual DiagnosticCenter DiagnosticCenter { get; set; }

        public virtual List<Test> Tests { get; set; }
    }
}
