using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Dtos
{
    public class TestRequestTestDto
    {
        public long TestRequestID { get; set; }
        public Int64? DiagnoCenterID { get; set; }
        public List<TestEntry> Tests { get; set; } = new List<TestEntry>();
    }

    public class TestEntry
    {
        public long? TestID { get; set; }
        public decimal? Charges { get; set; }
    }
}
