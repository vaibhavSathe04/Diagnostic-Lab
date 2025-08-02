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
    public class ReportsRepo:IReportsRepo
    {
        DiagnoDB dB;
        
        public ReportsRepo(DiagnoDB dB)
        {
            this.dB = dB;
        }


        public List<CollectionReportDto> GetCollectionReportByDate(DateTime date)
        {
            var data = (from pay in dB.TestRequestPayments
                        where pay.PaymentDate.Date == date.Date
                        select new CollectionReportDto
                        {
                            StaffName = pay.Staff.FirstName + " " + pay.Staff.LastName,
                            PaymentDate = pay.PaymentDate,
                            PatientName = pay.TestRequest.Patient.FirstName + " " + pay.TestRequest.Patient.LastName,
                            BillAmount = pay.TestRequest.TestRequestTests.Sum(x => x.Charges),
                            PaidAmount = pay.Amount,
                            PaymentMode = pay.PaymentMode.PaymentModeName
                        }).ToList();

            return data;
        }

        public List<PendingReportDto> GetPendingReports()
        {
            var testRequestIdsWithReport = dB.TestReports
                .Select(r => r.TestRequestID)
                .Distinct()
                .ToList();

            var pending = dB.TestRequests
                .Include(tr => tr.Patient)
                .Where(tr => !testRequestIdsWithReport.Contains(tr.TestRequestID))
                .Select(tr => new PendingReportDto
                {
                    TestRequestID = tr.TestRequestID,
                    TestRequestDate = tr.TestRequestDate,
                    PatientName = tr.Patient.FirstName + " " + tr.Patient.LastName,
                    MobileNo = tr.Patient.MobileNo
                })
                .ToList();

            return pending;
        }

        public List<CollectionByCenterReportDto> GetCenterWiseCollection()
        {
            var totalAmount = dB.TestRequestTests
                .Include(t => t.TestRequest)
                .Where(t => t.TestRequest.DiagnoCenterID != null)
                .GroupBy(t => new { t.TestRequest.DiagnoCenterID, t.TestRequest.DiagnosticCenter.CenterName })
                .Select(g => new
                {
                    DiagnoCenterID = g.Key.DiagnoCenterID,
                    CenterName = g.Key.CenterName,
                    TotalAmount = g.Sum(x => x.Charges)
                });

            var totalPaid = dB.TestRequestPayments
                .Include(p => p.DiagnosticCenter)
                .GroupBy(p => new { p.DiagnoCenterID, p.DiagnosticCenter.CenterName })
                .Select(g => new
                {
                    DiagnoCenterID = g.Key.DiagnoCenterID,
                    CenterName = g.Key.CenterName,
                    TotalPaid = g.Sum(x => x.Amount)
                });

            // Join two datasets
            var result = (from amount in totalAmount
                          join paid in totalPaid on amount.DiagnoCenterID equals paid.DiagnoCenterID into gj
                          from paid in gj.DefaultIfEmpty()
                          select new CollectionByCenterReportDto
                          {
                              CenterName = amount.CenterName,
                              TotalAmount = amount.TotalAmount,
                              TotalPaid = paid != null ? paid.TotalPaid : 0
                          }).ToList();

            // Add Sr No
            int sr = 1;
            foreach (var item in result)
                item.SrNo = sr++;

            return result;
        }

        public List<CenterCollectionDto> GetCentralizedCollection(long centerId, DateTime fromDate, DateTime toDate)
        {
            var data = (from p in dB.TestRequestPayments
                        where p.DiagnoCenterID == centerId &&
                              p.PaymentDate.Date >= fromDate.Date &&
                              p.PaymentDate.Date <= toDate.Date
                        select new CenterCollectionDto
                        {
                            PatientName = p.TestRequest.Patient.FullName,
                            PaymentDate = p.PaymentDate,
                            Amount = p.Amount
                        }).ToList();

            return data;
        }
    }
}
