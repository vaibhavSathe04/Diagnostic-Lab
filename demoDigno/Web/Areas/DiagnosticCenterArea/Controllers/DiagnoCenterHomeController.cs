using Core;
using Infra.Dtos;
using Infra.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System;

namespace Web.Areas.DiagnosticCenterArea.Controllers
{
    [Area("DiagnosticCenterArea")]
    public class DiagnoCenterHomeController : Controller
    {
        IEmployeeLogin employeeLogin;
        public DiagnoCenterHomeController(IEmployeeLogin employeeLogin)
        {
            this.employeeLogin = employeeLogin;
        }
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("EmployeeID")))
            {
                context.Result = RedirectToAction("SignIn", "ManageDiagnosticCenter", new { area = "" });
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
                Int64 AdminID = Convert.ToInt64(HttpContext.Session.GetString("EmployeeID"));
                var res = await this.employeeLogin.ChangePassword(rec, AdminID);
                ViewBag.Message = res;
                return View(rec);
            }
            return View(rec);
        }
        [HttpGet]
        public async Task<IActionResult> EditProfile()
        {
            ViewBag.Message = ""; 
            Int64 EmployeeID = Convert.ToInt64(HttpContext.Session.GetString("EmployeeID")); 
            var rec = await this.employeeLogin.GetByID(EmployeeID); 
            return View(rec);
        }

        [HttpPost]
        public async Task<IActionResult> EditProfile(Employee rec)
        {
            if (ModelState.IsValid)
            {
                Int64 EmployeeID = Convert.ToInt64(HttpContext.Session.GetString("EmployeeID")); 
                var res = await this.employeeLogin.EditProfile(rec, EmployeeID);
                ViewBag.Message = res.Message; 
                if (res.IsSuccess)
                {
                    
                    TempData["SuccessMessage"] = res.Message;
                    return RedirectToAction("Index", "DiagnoCenterHome");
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
                return RedirectToAction("Index","Home",new {area=""});
            }
           // return View();
        }
        

    }
}