using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Dtos
{
    public class LoginDtoNew
    {
        public  string LoggedIn;

        [Required(ErrorMessage = "Email ID Required")]
        [EmailAddress(ErrorMessage = "Invalid Email ID or Password")]
        public string EmailID { get; set; }
        [Required(ErrorMessage = "Password Required")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}
