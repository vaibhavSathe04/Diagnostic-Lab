using Core;
using Core.Enums;
using Infra.Database;
using Infra.Dtos;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories
{
    public  class TestReportRepo:GenericRepo<TestReport>,ITestReportRepo
    {
        DiagnoDB db;

      

        public TestReportRepo(DiagnoDB db ) : base(db)
        {
            this.db = db;
               
        }

        public async Task<List<Test>> GetAllTestsWithUnits()
        {
            return await db.Tests.Include(t => t.TestUnit).ToListAsync();
        }

        public async Task<bool> InsertReportWithDetails(TestReportDto dto, long staffID)
        {
            using var trans = db.Database.BeginTransaction();
            try
            {
                var report = new TestReport
                {
                    ReportDate = dto.ReportDate,
                    ReportRemark = dto.ReportRemark,
                    TestRequestID = dto.TestRequestID,
                    GeneratedByStaffID = staffID
                };

                db.TestReports.Add(report);
                await db.SaveChangesAsync();

                foreach (var detail in dto.TestDetails)
                {
                    
                    if (!string.IsNullOrWhiteSpace(detail.ActualValue) || !string.IsNullOrWhiteSpace(detail.StandardValue))
                    {
                        var reportDet = new TestReportDet
                        {
                            TestReportID = report.TestReportID,
                            TestID = detail.TestID,
                            StandardValue = detail.StandardValue,
                            ActualValue = detail.ActualValue,
                            TestUnitID = detail.TestUnitID
                        };
                        db.TestReportDets.Add(reportDet);
                    }
                }

                await db.SaveChangesAsync();
                await trans.CommitAsync();
                return true;
            }
            catch
            {
                await trans.RollbackAsync();
                return false;
            }
        }

        public async Task<List<TestUnit>> GetAllUnits()
        {
            return await db.TestUnits.ToListAsync();
        }

        public async Task<List<TestReportSearchDto>> GetReportsAsync(string name, string mobile)
        {
            var query = db.TestReports
                .Include(r => r.TestRequest)
                    .ThenInclude(tr => tr.Patient)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(name))
            {
                query = query.Where(r =>
                    r.TestRequest.Patient.FirstName.Contains(name) ||
                    r.TestRequest.Patient.LastName.Contains(name));
            }

            if (!string.IsNullOrWhiteSpace(mobile))
            {
                query = query.Where(r => r.TestRequest.Patient.MobileNo.Contains(mobile));
            }

            return await query
                .Select(r => new TestReportSearchDto
                {
                    TestRequestID = r.TestRequestID,
                    PatientName = r.TestRequest.Patient.FirstName + " " + r.TestRequest.Patient.LastName,
                    MobileNo = r.TestRequest.Patient.MobileNo,
                    TestRequestDate = r.TestRequest.TestRequestDate,
                    ReportDate = r.ReportDate
                })
                .ToListAsync();
        }

        public async Task<TestReportFullDto> GetReportDetailsAsync(long testRequestId)
        {
            var report = await db.TestReports
                .Include(r => r.TestRequest)
                    .ThenInclude(tr => tr.Patient)
                .Include(r => r.TestReportDets)
                    .ThenInclude(d => d.Test)
                .Include(r => r.TestReportDets)
                    .ThenInclude(d => d.TestUnit)
                .FirstOrDefaultAsync(r => r.TestRequestID == testRequestId);

            if (report == null) return null;

            var patient = report.TestRequest.Patient;

            var dto = new TestReportFullDto
            {
                PatientName = patient.FullName,
                Age = report.TestRequest.Age,
                Gender = ((GenderEnum)patient.Gender).ToString(), // Assuming GenderEnum exists
                ReportDate = report.ReportDate,
                ReportRemark = report.ReportRemark,
                TestDetails = report.TestReportDets.Select(d => new TestReportDetailRow
                {
                    TestName = d.Test.TestName,
                    StandardValue = d.StandardValue,
                    ActualValue = d.ActualValue,
                    UnitName = d.TestUnit.UnitName
                }).ToList()
            };

            return dto;
        }



    }
}