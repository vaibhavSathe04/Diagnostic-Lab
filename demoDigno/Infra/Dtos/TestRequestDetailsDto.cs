using Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Dtos
{
    public  class TestRequestDetailsDto
    {

        public TestRequest TestRequest { get; set; }
        public Patient Patient { get; set; }
        public List<TestRequestTests> Tests { get; set; }
        public TestRequestDiscount Discount { get; set; }
        public TestRequestPayment Payment { get; set; }

    }
}
