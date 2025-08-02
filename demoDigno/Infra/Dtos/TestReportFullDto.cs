using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Dtos
{
    public class TestReportFullDto
    {
        public string PatientName { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; }
        public DateTime ReportDate { get; set; }
        public string ReportRemark { get; set; }
        public List<TestReportDetailRow> TestDetails { get; set; }
    }

    public class TestReportDetailRow
    {
        public string TestName { get; set; }
        public string StandardValue { get; set; }
        public string ActualValue { get; set; }
        public string UnitName { get; set; }
    }
}

