using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Dtos
{
    public  class AdminProfileDto
    {

        public string FirstName { get; set; }

        public string LastName { get; set; }
        [Required]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "10 digits required")]
        public string AdminMobile {  get; set; }
        public string Address { get; set; }
    }
}
