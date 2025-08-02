using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    [Table("AdminTbl")]
    public  class Admin
    {
        [Key]
        public Int64 AdminID {  get; set; }
        public string FirstName {  get; set; }
        public string LastName { get; set; }
        [NotMapped]
        public string FullName
        {
            get
            {
                return FirstName+""+LastName;
            }
        }
        public string AdminAddress {  get; set; }
        public string AdminEmail {  get; set; }
        public string Password {  get; set; }
        public string AdminMobile {  get; set; }
    }
}
