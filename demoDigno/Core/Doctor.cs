using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    [Table("DoctorTbl")]
    public  class Doctor
    {
        [Key]
        public Int64 DoctorID {  get; set; }
        public string FirstName {  get; set; }
        public string LastName { get; set; }
        public string FullName
        {
            get
            {
                return FirstName + " " + LastName;
            }
        }

        public string MobileNo {  get; set; }
        public bool IsWhatsApp {  get; set; }
        public string EmailID {  get; set; }
        public string Address {  get; set; }
        public decimal Comission {  get; set; }
        
        [ForeignKey("DiagnosticCenter")]
        public Int64 DiagnoCenterID {  get; set; }
        public virtual DiagnosticCenter DiagnosticCenter { get; set; }
        public virtual List<TestRequest> TestRequests { get; set; }
    }
}
