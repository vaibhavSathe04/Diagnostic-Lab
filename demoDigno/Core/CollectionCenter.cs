using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    [Table("CollectionCenterTbl")]
    public  class CollectionCenter
    {
        [Key]
        public Int64 CollectionCenterID {  get; set; }
        public string CollectionCenterName { get; set; }
        public decimal Comission {  get; set; }
        [ForeignKey("DiagnosticCenter")]
        public Int64 DiagnoCenterID { get; set; }
        public virtual DiagnosticCenter DiagnosticCenter { get; set; }

    }
}
