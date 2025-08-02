using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Dtos
{
    public  class LoginResultDto
    {
        public bool IsSuccess {  get; set; }
        public string LoggedName {  get; set; }
        public Int64 LoggedInID {  get; set; }
        public Int64 DiagnosticCenterID { get; set; }
    }
}
