using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Dtos
{
    public class PendingReportDto
    {
        public Int64 TestRequestID { get; set; }
        public DateTime TestRequestDate { get; set; }
        public string PatientName { get; set; }
        public string MobileNo { get; set; }
    }
}
