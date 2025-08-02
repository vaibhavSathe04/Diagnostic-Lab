using Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Dtos
{
    public class TestReportDto
    {
        public long TestRequestID { get; set; }
        public DateTime ReportDate { get; set; }
        public string ReportRemark { get; set; }

        public List<TestReportDetDto> TestDetails { get; set; } = new List<TestReportDetDto>();

  
        public List<Test> Tests { get; set; }
    }

    public class TestReportDetDto
    {
        public long TestID { get; set; }
        public string StandardValue { get; set; }
        public string ActualValue { get; set; }
        public long TestUnitID { get; set; }
    }


}
