using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Dtos
{
    public  class ChangePasswordDto
    {
        [Required]
        [DataType(DataType.Password)]
        public string OldPassword {  get; set; }
        [Required]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; }
        [Required]
        [DataType(DataType.Password)]
        [Compare("NewPassword", ErrorMessage = "Password and Confirm Password are not Same!")]
        public string ConfirmPassword { get; set; }
    }
}
