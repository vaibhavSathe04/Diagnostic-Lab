using Core;
using Infra.Dtos;
using Infra.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System;

namespace Web.Areas.AdminArea.Controllers
{
    [Area("AdminArea")]
    public class AdminHomeController : Controller
    {
        IAdminLogin admin;
        public AdminHomeController(IAdminLogin admin)
        {
            this.admin = admin;
        }
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("AdminID")))
            {
                context.Result = RedirectToAction("SignIn", "ManageAdmin", new { area = "" });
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
                Int64 AdminID = Convert.ToInt64(HttpContext.Session.GetString("AdminID"));
                var res = await this.admin.ChangePassword(rec, AdminID);
                ViewBag.Message = res;
                return View(rec);
            }
            return View(rec);
        }
        [HttpGet]
        public async Task<IActionResult> EditProfile()
        {
            ViewBag.Message = ""; 
            Int64 AdminID = Convert.ToInt64(HttpContext.Session.GetString("AdminID")); 
            var rec = await this.admin.GetByID(AdminID); 
            return View(rec);
        }

        [HttpPost]
        public async Task<IActionResult> EditProfile(AdminProfileDto rec)
        {
            if (ModelState.IsValid)
            {
                Int64 AdminID = Convert.ToInt64(HttpContext.Session.GetString("AdminID")); 
                var res = await this.admin.EditProfile(rec, AdminID);
                ViewBag.Message = res.Message; 
                if (res.IsSuccess)
                {
                    
                    TempData["SuccessMessage"] = res.Message;
                    return RedirectToAction("Index", "AdminHome");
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