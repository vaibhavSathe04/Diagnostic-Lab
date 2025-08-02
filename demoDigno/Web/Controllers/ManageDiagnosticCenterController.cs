using Core;
using Infra.Dtos;
using Infra.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Web.Controllers
{
    public class ManageDiagnosticCenterController : Controller
    {
        IEmployeeLogin employeeLogin;
        public ManageDiagnosticCenterController(IEmployeeLogin employeeLogin)
        {
            this.employeeLogin = employeeLogin;
        }
        [HttpGet]

        public IActionResult SignIn()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> SignIn(LoginDtoNew rec)
        {
            if (ModelState.IsValid)
            {
                var res = await employeeLogin.Login(rec);
               // var res  = await diagnoCenterLogin.Login(rec);
                if (res.IsSuccess)
                {
                    HttpContext.Session.SetString("EmployeeID", res.LoggedInID.ToString());
                    HttpContext.Session.SetString("FirstName", res.LoggedName);
                    HttpContext.Session.SetString("DiagnosticCenterID", res.DiagnosticCenterID.ToString());

                    return RedirectToAction("Index", "DiagnoCenterHome", new { area = "DiagnosticCenterArea" });
                }
                else
                {
                    ModelState.AddModelError("", "Invalid Email Id or Password");
                    return View(rec);
                }
            }
            return View(rec);
        }
        [HttpGet]
        public IActionResult Signout()
        {
            HttpContext.Session.Clear();
            return View();
        }
        [HttpGet]
        public IActionResult ResetPassword(string token)
        {
            return token == null ? View("Error") : View();
        }

       

    }
}
