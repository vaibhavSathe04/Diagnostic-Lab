using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Dtos
{
    public class CollectionByCenterReportDto
    {
        public int SrNo { get; set; }
        public string CenterName { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal TotalPaid { get; set; }
    }
}
