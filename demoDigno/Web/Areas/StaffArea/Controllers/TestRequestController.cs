using Core;
using Core.Enums;
using Infra.Dtos;
using Infra.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.DotNet.Scaffolding.Shared.Messaging;

namespace Web.Areas.StaffArea.Controllers
{
    [Area("StaffArea")]
    public class TestRequestController : Controller
    {
        ITestRequestRepo testRequestRepo;
        IPatientRepo patientRepo;
        IStaffRepo staffRepo;
        IDiagnosticCenterRepo diagnosticCenterRepo;
        IDoctorRepo doctorRepo;
        ITestRepo testRepo;
        ITestRequestTestsRepo testRequestTestsRepo;
        ITestRequestDiscountRepo testRequestDiscountRepo;
        ITestRequestPaymentRepo testRequestPaymentRepo;
        ITestReportRepo testReportRepo;
        ITestReportDetRepo testReportDetRepo;
        ITestUnitRepo testUnitRepo;

        public TestRequestController(ITestRequestRepo testRequestRepo, IPatientRepo patientRepo, IStaffRepo staffRepo, IDiagnosticCenterRepo diagnosticCenterRepo, IDoctorRepo doctorRepo, ITestRepo testRepo,ITestRequestTestsRepo testRequestTestsRepo,ITestRequestPaymentRepo testRequestPaymentRepo, ITestRequestDiscountRepo testRequestDiscountRepo, ITestReportRepo pr)
        {
            this.testRequestRepo = testRequestRepo;
            this.patientRepo = patientRepo;
            this.staffRepo = staffRepo;
            this.diagnosticCenterRepo = diagnosticCenterRepo;
            this.doctorRepo = doctorRepo;
            this.testRepo = testRepo;
            this.testRequestTestsRepo = testRequestTestsRepo;
            this.testRequestDiscountRepo = testRequestDiscountRepo;
            this.testRequestPaymentRepo = testRequestPaymentRepo;
            this.testReportRepo = pr;
        } 

        public async Task< IActionResult> Index()
        {
            var testRequests=await this.testRequestRepo.GetAll();
            return View(testRequests);
        }

        public async Task<IActionResult> SearchByNo(string MobileNo)
        {
            if (string.IsNullOrWhiteSpace(MobileNo))
                return RedirectToAction("Create");

            var patients = await patientRepo.GetAll();
            var patient = patients.FirstOrDefault(p => p.MobileNo != null && p.MobileNo.StartsWith(MobileNo));

            if (patient == null)
            {
                TempData["NotFound"] = "No patient found with this mobile number.";
                return RedirectToAction("Create");
            }

            var dto = new TestRequestDto
            {
                FirstName = patient.FirstName,
                LastName = patient.LastName,
                Address = patient.Address,
                EmailID = patient.EmailID,
                MobileNo = patient.MobileNo,
                Gender = (GenderEnum)patient.Gender,
                DateOfBirth = patient.DateOfBirth,
                Age = DateTime.Now.Year - patient.DateOfBirth.Year
            };

            var doctors = await doctorRepo.GetAll();
            ViewBag.Doctors = new SelectList(doctors, "DoctorID", "FirstName");

            var staffs = await staffRepo.GetAll();
            ViewBag.staffs = new SelectList(staffs, "StaffID", "FirstName");

            var centers = await diagnosticCenterRepo.GetAll();
            ViewBag.diagnocenter = new SelectList(centers, "DiagnoCenterID", "CenterName");
            return View("Create", dto);
        }



        [HttpGet]
        public async Task<IActionResult> Create()
        {

            

            var doctors = await this.doctorRepo.GetAll();
            ViewBag.Doctors = new SelectList(doctors, "DoctorID", "FirstName");


            var staffs = await this.staffRepo.GetAll();
            ViewBag.staffs = new SelectList(staffs, "StaffID", "FirstName");

            var diagnocenter = await this.diagnosticCenterRepo.GetAll();
            ViewBag.diagnocenter = new SelectList(diagnocenter, "DiagnoCenterID", "CenterName");

            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(TestRequestDto dto)
        {

           

            var doctors = await this.doctorRepo.GetAll();
            ViewBag.Doctors = new SelectList(doctors, "DoctorID", "FirstName");

             var staffs = await this.staffRepo.GetAll();
            ViewBag.staffs = new SelectList(staffs, "StaffID", "FirstName");
            Int64 diagnoid = Convert.ToInt64(HttpContext.Session.GetString("DiagnoCenterID")); 
            dto.DiagnoCenterID = diagnoid;


            TempData["Message"] = "";
            if (ModelState.IsValid)
            {
                var result = await testRequestRepo.Insert(dto);
                if (result.IsSuccess)
                {
                   
                    return RedirectToAction("Index");
                }

                ModelState.AddModelError("", result.Message);
            }
            return View(dto);

        }
        [HttpGet]
        public async Task<IActionResult> Edit(Int64 id)
        {
            var dto = await testRequestRepo.GetByID(id);
            if (dto == null) return NotFound();

            var staffs = await staffRepo.GetAll();
            var doctors = await doctorRepo.GetAll();

            ViewBag.staffs = new SelectList(staffs, "StaffID", "FullName");
            ViewBag.doctors = new SelectList(doctors, "DoctorID", "FullName"); 

            return View(dto);
        }

        [HttpPost]
       
        public async Task<IActionResult> Edit(TestRequestDto dto)
        {
            if (!ModelState.IsValid)
            {
                var staffs = await staffRepo.GetAll();
                var doctors = await doctorRepo.GetAll();

                ViewBag.staffs = new SelectList(staffs, "StaffID", "FullName", dto.StaffID);
                ViewBag.doctors = new SelectList(doctors, "DoctorID", "FullName", dto.ReferalDoctorID);

                return View(dto);
            }

            var result = await testRequestRepo.Update(dto);
            if (result.IsSuccess)
            {
                TempData["Success"] = result.Message;
                return RedirectToAction("Index");
            }
            else
            {
                TempData["Error"] = result.Message;

                var staffs = await staffRepo.GetAll();
                var doctors = await doctorRepo.GetAll();

                ViewBag.staffs = new SelectList(staffs, "StaffID", "FullName", dto.StaffID);
                ViewBag.doctors = new SelectList(doctors, "DoctorID", "FullName", dto.ReferalDoctorID);

                return View(dto);
            }
        }


        [HttpGet]
        public async Task<IActionResult> DeleteConfirmed(Int64 id)
        {
            var result = await testRequestRepo.DeleteTest(id);
            if (result.IsSuccess)
            {
                TempData["Success"] = result.Message;
            }
            else
            {
                TempData["Error"] = result.Message;
            }

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> AddTest(Int64 id)
        {
            var request = await testRequestRepo.GetByID(id);
            if (request == null) return NotFound();

            var dto = new TestRequestTestDto
            {
                TestRequestID = request.TestRequestID,
                DiagnoCenterID = request.DiagnoCenterID,
                Tests = new List<TestEntry>(new TestEntry[7])
            };


            var tests = await testRepo.GetAll();
            ViewBag.Tests = tests.Select(t => new SelectListItem
            {
                Value = t.TestID.ToString(),
                Text = t.TestName
            }).ToList();

            return View(dto);
        }

        [HttpPost]
        public async Task<IActionResult> AddTest(TestRequestTestDto dto)
        {
            if (dto.Tests != null && dto.Tests.Any(t => t.TestID.HasValue && t.Charges.HasValue))
            {
                await testRequestTestsRepo.InsertMultiple(dto);
                TempData["msg"] = "Tests added successfully.";
                return RedirectToAction("Index");
            }

            ModelState.AddModelError("", "Please select at least one test and charges.");
            var tests = await testRepo.GetAll();
            ViewBag.Tests = tests.Select(t => new SelectListItem
            {
                Value = t.TestID.ToString(),
                Text = t.TestName
            }).ToList();
            return View(dto);
        }


        [HttpGet]
        public async Task<JsonResult> GetTestCharges(long testId, long testRequestId)
        {
            var existing = await testRequestTestsRepo.GetByTestIdAndRequestId(testId, testRequestId);
            if (existing != null)
            {
                return Json(new { success = true, charges = existing.Charges });
            }

            return Json(new { success = false });
        }




        public async Task<IActionResult> Details(long id)
        {
            var data = await testRequestRepo.GetFullDetails(id);
            if (data == null || data.TestRequest == null) return NotFound();
            return View(data);
        }

        

        [HttpGet]
        public async Task<IActionResult> MakePayment(Int64 id)
        {
            var dto = await testRequestPaymentRepo.GetPaymentDto(id);
            if (dto == null) return NotFound();

            var paymentModes = await testRequestPaymentRepo.GetAllPaymentModes();
            ViewBag.PaymentModes = new SelectList(paymentModes, "PaymentModeID", "PaymentModeName");

            return View("AddPayment", dto);
        }


        [HttpPost]
        public async Task<IActionResult> MakePayment(TestRequestPaymentDto dto)
        {
            dto.CollectedByStaffID = Convert.ToInt64(HttpContext.Session.GetString("StaffID"));

            if (dto.ApplyDiscount)
            {
                if (dto.IsPercentile)
                    dto.DiscountAmt = (dto.BillAmount * dto.PercentageAmt) / 100;
            }

            dto.Amount = dto.BillAmount - dto.DiscountAmt;

            await testRequestPaymentRepo.AddPayment(dto);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> MakeReport(Int64 id)
        {
            var dto = new TestReportDto
            {
                TestRequestID = id,
                ReportDate = DateTime.Now,
                Tests = await testReportRepo.GetAllTestsWithUnits()
            };

            ViewBag.Units = await testReportRepo.GetAllUnits(); 

            return View(dto);
        }

        [HttpPost]
        public async Task<IActionResult> MakeReport(TestReportDto dto)
        {
            long staffID = Convert.ToInt64(HttpContext.Session.GetString("StaffID"));
            bool result = await testReportRepo.InsertReportWithDetails(dto, staffID);

            if (result)
                return RedirectToAction("Index");

            dto.Tests = await testReportRepo.GetAllTestsWithUnits();
            ViewBag.Units = await testReportRepo.GetAllUnits();

            ModelState.AddModelError("", "Failed to save report.");
            return View(dto);
        }


    }
}




