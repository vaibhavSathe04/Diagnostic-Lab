using Core;
using Core.Enums;
using Infra.Database;
using Infra.Dtos;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories
{
    public class TestRequestRepo : ITestRequestRepo
    {
        DiagnoDB dB;

        public TestRequestRepo(DiagnoDB dB)
        {
            this.dB = dB;
        }



        public async Task<List<TestRequest>> GetAll()
        {
            return await this.dB.TestRequests.ToListAsync();
        }



        public async Task<RepoResultDto> Insert(TestRequestDto dto)
        {
            using var transaction = await dB.Database.BeginTransactionAsync();
            try
            {
                var staff = await dB.Staffs.FirstOrDefaultAsync(s => s.StaffID == dto.StaffID);
                if (staff == null)
                {
                    return new RepoResultDto
                    {
                        IsSuccess = false,
                        Message = "Invalid Staff ID"
                    };
                }

                dto.DiagnoCenterID = staff.DiagnoCenterID;

             
                var testRequest = new TestRequest
                {
                    Age = dto.Age,
                    ReferalDoctorID = dto.ReferalDoctorID,
                    StaffID = dto.StaffID,
                    ReportslnDays = dto.ReportsInDays,
                    DiagnoCenterID = dto.DiagnoCenterID,
                    TestRequestStatus = dto.TestRequestStatus,
                    TestRequestDate = DateTime.Now
                };

                await dB.TestRequests.AddAsync(testRequest);

              
                var ts = new Patient
                {
                    FirstName = dto.FirstName,
                    LastName = dto.LastName,
                    Address = dto.Address,
                    EmailID = dto.EmailID,
                    MobileNo = dto.MobileNo,
                    DateOfBirth = dto.DateOfBirth,
                    Gender = (dto.Gender == GenderEnum.Male) ? 1 :
                             (dto.Gender == GenderEnum.Female) ? 2 :
                             (dto.Gender == GenderEnum.Other) ? 3 : 0,
                    DiagnosticCenterID = dto.DiagnoCenterID
                };

                testRequest.Patient = ts;

                await dB.SaveChangesAsync();
                await transaction.CommitAsync();

                return new RepoResultDto
                {
                    IsSuccess = true,
                    Message = "Insert Successful!"
                };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return new RepoResultDto
                {
                    IsSuccess = false,
                    Message = $"Insert Failed: {ex.Message}"
                };
            }
        }

        public async Task<RepoResultDto> Update(TestRequestDto dto)
        {
            using var transaction = await dB.Database.BeginTransactionAsync();
            try
            {
                var existingRequest = await dB.TestRequests
                    .Include(tr => tr.Patient)
                    .FirstOrDefaultAsync(tr => tr.TestRequestID == dto.TestRequestID);

                if (existingRequest == null)
                {
                    return new RepoResultDto
                    {
                        IsSuccess = false,
                        Message = "TestRequest not found."
                    };
                }

              
                existingRequest.Age = dto.Age;
                existingRequest.ReportslnDays = dto.ReportsInDays;
                existingRequest.StaffID = dto.StaffID;
                existingRequest.ReferalDoctorID = dto.ReferalDoctorID;
                existingRequest.TestRequestStatus = dto.TestRequestStatus;

                
                if (existingRequest.Patient != null)
                {
                    existingRequest.Patient.FirstName = dto.FirstName;
                    existingRequest.Patient.LastName = dto.LastName;
                    existingRequest.Patient.Address = dto.Address;
                    existingRequest.Patient.EmailID = dto.EmailID;
                    existingRequest.Patient.MobileNo = dto.MobileNo;
                    existingRequest.Patient.DateOfBirth = dto.DateOfBirth;
                    existingRequest.Patient.Gender = (int)dto.Gender;
                }

                await dB.SaveChangesAsync();
                await transaction.CommitAsync();

                return new RepoResultDto
                {
                    IsSuccess = true,
                    Message = "Update successful."
                };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return new RepoResultDto
                {
                    IsSuccess = false,
                    Message = $"Update failed: {ex.Message}"
                };
            }
        }
        public async Task<TestRequestDto> GetByID(Int64 id)
        {
            var testRequest = await dB.TestRequests
                .Include(t => t.Patient)
                .Include(t => t.Staff)
                .FirstOrDefaultAsync(tr => tr.TestRequestID == id);

            if (testRequest == null) return null;

            return new TestRequestDto
            {
                TestRequestID = testRequest.TestRequestID,
                PatientID = testRequest.Patient?.PatientID ?? 0,
                FirstName = testRequest.Patient?.FirstName,
                LastName = testRequest.Patient?.LastName,
                Address = testRequest.Patient?.Address,
                EmailID = testRequest.Patient?.EmailID,
                MobileNo = testRequest.Patient?.MobileNo,
                DateOfBirth = testRequest.Patient?.DateOfBirth ?? DateTime.Now,
                Gender = (GenderEnum)(testRequest.Patient?.Gender ?? 0),
                Age = testRequest.Age,
                StaffID = testRequest.StaffID,
                ReferalDoctorID = testRequest.ReferalDoctorID,
                ReportsInDays = testRequest.ReportslnDays,
                TestRequestStatus = testRequest.TestRequestStatus,
                DiagnoCenterID = testRequest.Staff?.DiagnoCenterID ?? 0
            };
        }

        public async Task<RepoResultDto> DeleteTest(long id)
        {
            using var transaction = await dB.Database.BeginTransactionAsync();
            try
            {
                var testRequest = await dB.TestRequests
                    .Include(tr => tr.Patient)
                    .FirstOrDefaultAsync(tr => tr.TestRequestID == id);

                if (testRequest == null)
                {
                    return new RepoResultDto { IsSuccess = false, Message = "TestRequest not found." };
                }

                
                dB.TestRequests.Remove(testRequest);
                await dB.SaveChangesAsync();

               
                if (testRequest.Patient != null)
                {
                    dB.Patients.Remove(testRequest.Patient);
                    await dB.SaveChangesAsync();
                }

                await transaction.CommitAsync();

                return new RepoResultDto { IsSuccess = true, Message = "Delete successful." };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return new RepoResultDto { IsSuccess = false, Message = $"Delete failed: {ex.Message}" };
            }
        }
              public async Task<TestRequestTests> GetByTestIdAndRequestId(int TestID, long TestRequestTestsID)
                 {
                    return await dB.TestRequestTests
                   .FirstOrDefaultAsync(t => t.TestID == TestID && t.TestRequestTestsID == TestRequestTestsID);
                 }

              public async Task InsertMultipleAsync(List<TestRequestTests> testRequestTestsList)
                  {
                      if (testRequestTestsList != null && testRequestTestsList.Any())
                  {
                       await dB.TestRequestTests.AddRangeAsync(testRequestTestsList);
                       await dB.SaveChangesAsync();
                  }
              }

        public async Task<TestRequestDetailsDto> GetFullDetails(long id)
        {
            var request = await dB.TestRequests
                .Include(x => x.Patient)
                .Include(x => x.Doctor)
                .Include(x => x.Staff)
                .Include(x => x.DiagnosticCenter)
                .FirstOrDefaultAsync(x => x.TestRequestID == id);

            var tests = await dB.TestRequestTests
                .Include(t => t.Test)
                .Where(t => t.TestRequestID == id)
                .ToListAsync();

            var discount = await dB.TestRequestDiscounts
                .FirstOrDefaultAsync(x => x.TestRequestID == id);

            var payment = await dB.TestRequestPayments
                .Include(p => p.PaymentMode)
                .Include(p => p.Staff)
                .FirstOrDefaultAsync(x => x.TestRequestID == id);

            return new TestRequestDetailsDto
            {
                TestRequest = request,
                Patient = request?.Patient,
                Tests = tests,
                Discount = discount,
                Payment = payment
            };
        }

    }
}
   

       
    

