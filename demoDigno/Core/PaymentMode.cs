using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    [Table("PaymentModeTbl")]
    public class PaymentMode
    {
        [Key]
        public Int64 PaymentModeID {  get; set; }
        public string PaymentModeName { get; set; }
        public virtual List<TestRequestPayment> TestRequestPayments { get; set; }
    }
}
