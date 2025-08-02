using Core;
using Infra.Dtos;
using Infra.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Web.Areas.StaffArea.Controllers
{
    [Area ("StaffArea")]
    public class StaffHomeController : Controller
    {
        IStaffLogin staffLogin;
        public StaffHomeController(IStaffLogin staffLogin)
        {
            this.staffLogin = staffLogin;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("StaffID")))
            {
                context.Result = RedirectToAction("SignIn", "ManageStaff", new { area = "" });
            }
            base.OnActionExecuting(context);
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public IActionResult ChangePassword()
        {
            ViewBag.Message = "";
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> ChangePassword(ChangePasswordDto rec)
        {
            if (ModelState.IsValid)
            {
                Int64 StaffID = Convert.ToInt64(HttpContext.Session.GetString("StaffID"));
                var res = await this.staffLogin.ChangePassword(rec, StaffID);
                ViewBag.Message = res;
                return View(rec);
            }
            return View(rec);
        }
        [HttpGet]
        public async Task<IActionResult> EditProfile()
        {
            ViewBag.Message = "";
            Int64 StaffID = Convert.ToInt64(HttpContext.Session.GetString("StaffID"));
            var rec = await this.staffLogin.GetByID(StaffID);
            return View(rec);
        }

        [HttpPost]
        public async Task<IActionResult> EditProfile(Staff rec)
        {
            if (ModelState.IsValid)
            {
                Int64 StaffID = Convert.ToInt64(HttpContext.Session.GetString("StaffID"));
                var res = await this.staffLogin.EditProfile(rec, StaffID);
                ViewBag.Message = res.Message;
                if (res.IsSuccess)
                {

                    TempData["SuccessMessage"] = res.Message;
                    return RedirectToAction("Index", "StaffHome");
                }
                else
                {
                    return View(rec);
                }
            }
            return View(rec);
        }
        [HttpGet]
        public IActionResult Signout()
        {
            HttpContext.Session.Clear();
            {
                return RedirectToAction("Index", "Home", new { area = "" });
            }
            // return View();
        }


    }
}