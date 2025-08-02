
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    [Table("PatientTbl")]
    public class Patient
    {
        [Key]
        public Int64 PatientID {  get; set; }
        public string FirstName { get; set; }
        public string LastName {  get; set; }
        public string FullName
        {
            get
            {
                return FirstName + " " + LastName;
            }
        }
        public string Address {  get; set; }
        public string MobileNo {  get; set; }
        public string EmailID {  get; set; }
        public int Gender { get; set; }
        public DateTime DateOfBirth { get; set; }
        [ForeignKey("DiagnosticCenter")]
        public Int64 DiagnosticCenterID {  get; set; }
        public virtual DiagnosticCenter DiagnosticCenter { get; set; }

        public virtual List<TestRequest> TestRequests { get; set; }



        public Patient()
        {
            TestRequests = new List<TestRequest>();
        }

       
    }
}
