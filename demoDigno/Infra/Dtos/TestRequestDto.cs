using Core;
using Core.Enums;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Dtos
{
    public  class TestRequestDto
    {

        public Int64 TestRequestID {  get; set; }
        
        public DateTime TestRequestDate { get; set; }
        public Int64 PatientID {  get; set; }
        public int Age { get; set; }
        public StatusEnum TestRequestStatus { get; set; }
        public Int64 ReferalDoctorID {  get; set; }
        public string DoctorName { get; set; }
        public Int64 StaffID {  get; set; }
        public string StaffName { get; set; }
        
        public int ReportsInDays {  get; set; }
        public Int64 DiagnoCenterID {  get; set; }
        public string FirstName {  get; set; }
        public string LastName { get; set; }
        public string Address {  get; set; }
        public string EmailID {  get; set; }
        public string MobileNo {  get; set; }
        public GenderEnum Gender { get; set; }
        public DateTime DateOfBirth {  get; set; }
        public Int64 TestID { get; set; }
        public string TestName { get; set; }
        public Int64 TestRequestTestsID { get; set; }
        public decimal Charges { get; set; }

        public List<TestRequestTests> TestRequestTests { get; set; } = new List<TestRequestTests>();

        




    }
}
