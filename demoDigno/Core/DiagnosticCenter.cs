using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    [Table("DiagnosticCenterTbl")]          
    public  class DiagnosticCenter
    {
        [Key]
        public Int64 DiagnoCenterID {  get; set; }
        public string CenterName { get; set; }
        public string Address {  get; set; }
        public string EmailID {  get; set; }
        public string MobileNo {  get; set; }
        public string ConatactPerson {  get; set; }
        public string ContactNo {  get; set; }
        [ForeignKey("DiagnosticCompany")]
        public Int64 DiagnosticCompanyID {  get; set; }
        public virtual DiagnosticCompany DiagnosticCompany { get; set; }

        public virtual List<TestGroup> TestGroups { get; set; }
        public virtual List<TestMethod> TestMethods { get; set; }
        public virtual List<TestUnit> TestUnits { get; set; }
        public virtual List<Employee> Employees { get; set; }   
        public virtual List<Test> Tests { get; set; }
        public virtual List<Department> Departments { get; set; }
        public virtual List<CollectionCenter> CollectionCenters { get; set; } 
        public virtual List<Doctor> Doctors { get; set; } 
        public virtual List<TestRequest> TestRequests { get; set; }
        public virtual List<Patient> Patients { get; set; }
        public virtual List<Staff> Staffs { get; set; }
        public virtual List<TestRequestTests> TestRequestsTests { get; set; }
        public virtual List<TestRequestDiscount> TestRequestDiscounts { get; set; }
        public virtual List<TestRequestPayment> TestRequestPayments { get; set; }
    }
}
