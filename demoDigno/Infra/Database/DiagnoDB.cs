using Core;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Database
{
    public class DiagnoDB:DbContext
    {
        public DiagnoDB(DbContextOptions<DiagnoDB> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {


            foreach (var relationship in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            {
                relationship.DeleteBehavior = DeleteBehavior.Restrict;
            }


            modelBuilder.Entity<DiagnosticCompany>().HasData(
               new DiagnosticCompany()
               {
                   DiagnosticComapanyID = 1,   
                   DiagnosticComapanyName = "DiagnoTech-Solution",
                   LogoFilePath = "SVG",
                   CompanyEmailID = "dignotech@gmail.com",
                   RegisteredAddress = "Pune",
                   CityID = 1

               }
             );

            modelBuilder.Entity<Country>().HasData(
              new Country()
              {
                 CountryID = 1,
                 CountryName="India"
              }
            );

            modelBuilder.Entity<State>().HasData(
              new State()
              {
                  StateID = 1,
                  
                  StateName = "Gujrat",
                  CountryID = 1
              }
            );

            modelBuilder.Entity<City>().HasData(
                new City()
                {
                    StateID= 1,
                    CityID= 1,  
                    CityName="Pune"
                });

            modelBuilder.Entity<Admin>().HasData(
               new Admin()
               {
                   AdminID = 1,
                   FirstName = "Vaibhav",
                   LastName = "Sathe",
                   AdminAddress = "Karad",
                   AdminEmail = "vaibhav@gmail.com",
                   AdminMobile = "8482993485",
                   Password = "1234"


               }
             );

            modelBuilder.Entity<Staff>().HasData(
               new Staff()
               {
                   StaffID = 1,
                   FirstName = "Kiran",
                   LastName = "Patil",
                   EmailID = "kiran@gmail.com",
                   Address = "Pune",
                   Role = 1,
                   MobileNo = "9561234234",
                   Password = "1234",
                   DiagnoCenterID = 1,

               }
             );

            modelBuilder.Entity<Employee>().HasData(
               new Employee()
               {
                   EmployeeID = 1,
                   FirstName = "Vishal",
                   LastName = "Kadam",
                   EmailID = "vishal@gmail.com",
                   Address = "Pune",
                   MobileNo = "7848596231",
                   Password = "1234",
                   DiagnoCenterID = 1,

               }
             );

            modelBuilder.Entity<DiagnosticCenter>().HasData(
               new DiagnosticCenter()
               {
                   DiagnoCenterID = 1,
                   CenterName = "JayGanesh",
                   Address = "Pune",
                   EmailID = "jayganesh@gmail.com",
                   MobileNo = "9561600427",
                   ConatactPerson = "Adity",
                   ContactNo = "7895641589",
                   DiagnosticCompanyID = 1,

               }
             );








        }

        public DbSet<Admin> Admins { get; set; }
        public DbSet<City> Cities { get; set; }
        public DbSet< Country> Countries { get; set; }
        public DbSet<State> States { get; set; }
        public DbSet<PaymentMode> PaymentModes { get; set; }
        public DbSet<TestGroup>  TestGroups { get; set; }
        public DbSet<TestMethod> TestMethods { get; set; }
        public DbSet<TestUnit> TestUnits { get; set; }
        public DbSet<DiagnosticCenter> DiagnosticCenters { get; set; }
        public DbSet<DiagnosticCompany> DiagnosticCompanies { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Test> Tests { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<CollectionCenter> CollectionCenters { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
       public DbSet<TestRequest>    TestRequests { get; set; }
        public DbSet<TestStandardValue> TestStandardValues { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Staff> Staffs { get; set; }
        public DbSet<TestRequestTests> TestRequestTests { get; set; }
        public DbSet<TestRequestDiscount> TestRequestDiscounts { get; set; }
        public DbSet<TestRequestPayment> TestRequestPayments { get; set; }
        public DbSet<TestReport> TestReports { get; set; }
        public DbSet<TestReportDet>  TestReportDets { get; set; }
    }
}
