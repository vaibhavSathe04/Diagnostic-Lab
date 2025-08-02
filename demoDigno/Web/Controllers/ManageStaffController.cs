using Infra.Dtos;
using Infra.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Web.Controllers
{
    public class ManageStaffController : Controller
    {
        IStaffLogin staffLogin;
        public ManageStaffController(IStaffLogin staffLogin)
        {
            this.staffLogin = staffLogin;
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
                var res = await this. staffLogin.Login(rec);
                // var res  = await diagnoCenterLogin.Login(rec);
                if (res.IsSuccess)
                {
                    HttpContext.Session.SetString("StaffID", res.LoggedInID.ToString());
                    HttpContext.Session.SetString("FirstName", res.LoggedName);
                  

                    return RedirectToAction("Index", "StaffHome", new { area = "StaffArea" });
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