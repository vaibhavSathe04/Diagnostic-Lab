using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Dtos
{
    public class CenterCollectionDto
    {
        public string PatientName { get; set; }
        public DateTime PaymentDate { get; set; }
        public decimal Amount { get; set; } 
    }
}
