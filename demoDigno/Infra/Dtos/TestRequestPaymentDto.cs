using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Dtos
{
    public class TestRequestPaymentDto
    {
        public long TestRequestID { get; set; }
        public long DiagnoCenterID { get; set; }
        public decimal BillAmount { get; set; }

        public bool ApplyDiscount { get; set; }
        public bool IsPercentile { get; set; }
        public decimal PercentageAmt { get; set; }
        public decimal DiscountAmt { get; set; }

        public decimal Amount { get; set; }
        public string PaymentNote { get; set; }
        public long PaymentModeID { get; set; }
        public long CollectedByStaffID { get; set; }



    }
}
