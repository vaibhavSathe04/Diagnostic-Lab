using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    [Table("DepartmentTbl")]
    public  class Department
    {
        [Key]
        public Int64 DepartmentID {  get; set; }
        public string DepartmentName {  get; set; }
        [ForeignKey("DiagnosticCenter")]
        public Int64 DiagnoCenterID {  get; set; }
        public virtual DiagnosticCenter DiagnosticCenter { get; set; }
    }
}
