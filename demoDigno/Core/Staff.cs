
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    [Table("StaffTbl")]         
    public class Staff
    {
        [Key]
        public Int64 StaffID {  get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public string FullName
        {
            get
            {
                return FirstName + " " + LastName;
            }
        }
        public string EmailID {  get; set; }
        public string Address {  get; set; }
        public int Role {  get; set; }
        public string MobileNo {  get; set; }
        public string Password {  get; set; }
        [ForeignKey("DiagnosticCenter")]
        public Int64 DiagnoCenterID {  get; set; }
        public virtual DiagnosticCenter DiagnosticCenter { get; set; }
      //  public virtual List<Staff> Staffs { get; set; }
        public virtual List<TestRequestPayment> TestRequestPayments { get; set; }
        public virtual List<TestReport> TestReports { get; set; }

    }
}
