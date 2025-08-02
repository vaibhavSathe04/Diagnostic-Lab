using Core;
using Infra.Dtos;
using Infra.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Web.Controllers
{
    public class ManageAdminController : Controller
    {
        IAdminLogin admin;
        public ManageAdminController(IAdminLogin admin)
        {
            this.admin = admin;
        }
        [HttpGet]



       


        public IActionResult SignIn()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> SignIn(LoginDto rec)
        {
            if (ModelState.IsValid)
            {
                var res = await admin.Login(rec);
                if (res.IsSuccess)
                {
                    HttpContext.Session.SetString("AdminID", res.LoggedInID.ToString());
                    HttpContext.Session.SetString("FirstName", res.LoggedName);

                    return RedirectToAction("Index", "AdminHome", new { area = "AdminArea" });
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

        //[HttpPost]
        //public async Task<IActionResult> ResetPassword(ForgetPasswordDto model)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        var user = await admin.FindByEmailAsync(model.Email);
        //        if (user == null)
        //        {
        //            return RedirectToAction("ResetPasswordConfirmation");
        //        }

        //        var result = await admin.ResetPasswordAsync(user, model.Token, model.Password);
        //        if (result.Succeeded)
        //        {
        //            return RedirectToAction("ResetPasswordConfirmation");
        //        }
        //        foreach (var error in result.Errors)
        //        {
        //            ModelState.AddModelError(string.Empty, error.Description);
        //        }
        //    }
        //    return View(model);
        //}

    }
}
