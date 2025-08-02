using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Dtos
{
    public class CollectionReportDto
    {
        public string StaffName { get; set; }
        public DateTime PaymentDate { get; set; }
        public string PatientName { get; set; }
        public decimal BillAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public string PaymentMode { get; set; }
    }
}
