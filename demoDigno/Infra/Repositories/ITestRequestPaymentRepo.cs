using Core;
using Infra.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories
{
    public  interface ITestRequestPaymentRepo:IGeneric<TestRequestPayment>
    {
        Task<IEnumerable<PaymentMode>> GetAllPaymentModes();
        Task<TestRequestPaymentDto> GetPaymentDto(long testRequestId);
        Task AddPayment(TestRequestPaymentDto dto);

    }
}
