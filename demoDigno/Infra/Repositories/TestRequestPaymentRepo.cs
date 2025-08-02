using Core;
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
    public  class TestRequestPaymentRepo:GenericRepo<TestRequestPayment>,ITestRequestPaymentRepo
    {
        DiagnoDB db;
        public TestRequestPaymentRepo(DiagnoDB db):base(db) 
        {
            this.db = db;
        }

        public async Task AddPayment(TestRequestPaymentDto dto)
        {
           
            if (dto.ApplyDiscount)
            {
                var discount = new TestRequestDiscount
                {
                    TestRequestID = dto.TestRequestID,
                    DiagnoCenterID = dto.DiagnoCenterID,
                    IsPercentile = dto.IsPercentile,
                    PercentageAmt = dto.PercentageAmt,
                    DiscountAmt = dto.DiscountAmt
                };
                await db.TestRequestDiscounts.AddAsync(discount);
            }

            var payment = new TestRequestPayment
            {
                TestRequestID = dto.TestRequestID,
                DiagnoCenterID = dto.DiagnoCenterID,
                PaymentDate = DateTime.Now,
                Amount = dto.Amount,
                CollectedByStaffID = dto.CollectedByStaffID,
                PaymentNote = dto.PaymentNote,
                PaymentModeID = dto.PaymentModeID
            };

            await db.TestRequestPayments.AddAsync(payment);
            await db.SaveChangesAsync();
        }

        public async Task<IEnumerable<PaymentMode>> GetAllPaymentModes()
        {
            return await db.PaymentModes.ToListAsync();
        }

        public async Task<TestRequestPaymentDto> GetPaymentDto(Int64 testRequestId)
        {
            var request = await db.TestRequests
             .Include(x => x.TestRequestTests)
             .FirstOrDefaultAsync(x => x.TestRequestID == testRequestId);

            if (request == null) return null;

            var billAmt = request.TestRequestTests.Sum(t => t.Charges);

            return new TestRequestPaymentDto
            {
                TestRequestID = request.TestRequestID,
                DiagnoCenterID = request.DiagnoCenterID ?? 0,
                BillAmount = billAmt
            };
        }
    }
}
