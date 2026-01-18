using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MVC.BAL;
using MVC.Models;

namespace MVC.Controllers
{
    public class UserController : Controller
    {
        private readonly ILogger<UserController> _logger;

        private readonly UserServices userServices;

        private readonly IWebHostEnvironment webHostEnvironment;

        public UserController(ILogger<UserController> logger, UserServices services, IWebHostEnvironment hostEnvironment)
        {
            _logger = logger;
            userServices = services;
            webHostEnvironment = hostEnvironment;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Profile()
        {
            var uid = HttpContext.Session.GetInt32("uid") ?? 0;

            if (uid == 0)
            {
                return RedirectToAction("Login", "Home");
            }

            var data = userServices.GetUserDetailsById(uid);
            return View(data);
        }

        [HttpPost]
        public IActionResult Profile(UserModel user)
        {
            var uid = HttpContext.Session.GetInt32("uid") ?? 0;

            if (uid == 0)
            {
                return RedirectToAction("Login", "Home");
            }

            ModelState.Remove("c_image_form");

            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .Where(e => e.Value.Errors.Any())
                    .ToDictionary(
                        e => e.Key,
                        e => e.Value.Errors.First().ErrorMessage
                    );

                return Json(new { success = false, errors });
            }

            if (user.c_image_form != null && user.c_image_form.Length > 0)
            {
                var uploadfolder = Path.Combine(webHostEnvironment.WebRootPath, "ProfileImage");

                if (!Directory.Exists(uploadfolder))
                {
                    Directory.CreateDirectory(uploadfolder);
                }

                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(user.c_image_form.FileName);

                var filePath = Path.Combine(uploadfolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    user.c_image_form.CopyTo(stream);
                }

                user.c_image = fileName;
            }
            else
            {
                var data = userServices.GetUserDetailsById(uid);
                user.c_image = data.c_image;
            }

            if (!string.IsNullOrEmpty(Request.Form["c_hobby"]))
            {
                user.c_hobby = Request.Form["c_hobby"];
            }

            user.c_user_id = uid;

            var res = userServices.UpdateProfile(user);

            if (res == 1)
            {
                return Json(new { success = true, message = "Profile update success" });
            }
            else
            {
                return Json(new { success = false, message = "Profile update fail" });
            }
        }

        public IActionResult IssueBook(BookIssueModel bookIssue)
        {
            var uid = HttpContext.Session.GetInt32("uid") ?? 0;

            if (uid == 0)
            {
                return RedirectToAction("Login", "Home");
            }

            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .Where(e => e.Value.Errors.Any())
                    .ToDictionary(
                        e => e.Key,
                        e => e.Value.Errors.First().ErrorMessage);

                return Json(new { success = false, errors });
            }

            bookIssue.c_user_id = uid;
            bookIssue.c_status = "Issue";
            bookIssue.c_issue_date = DateTime.Now;

            var res = userServices.IssueBook(bookIssue);

            if (res == 1)
            {
                return Json(new { success = true, message = "Book issue success" });
            }
            else if (res == -1)
            {
                return Json(new { success = false, message = "Already book issue" });
            }
            else
            {
                return Json(new { success = false, message = "Book issue fail" });
            }
        }

        public IActionResult History()
        {
            return View();
        }

        public IActionResult GetAllIssueBookById()
        {
            var userid = HttpContext.Session.GetInt32("uid") ?? 0;

            if (userid == 0)
            {
                return RedirectToAction("Login", "Home");
            }

            var res = userServices.GetAllIssueBookById(userid);

            return Json(new { data = res, total = res.Count });
        }

        public IActionResult ReturnBook(BookReturnModel bookReturnModel)
        {
            var uid = HttpContext.Session.GetInt32("uid") ?? 0;

            if (uid == 0)
            {
                return RedirectToAction("Login", "Home");
            }

            bookReturnModel.c_user_id = uid;

            var returnDate = DateTime.Now;

            bookReturnModel.c_return_date = returnDate;

            // c_due_date field is nullable in model that's why use .Value 
            // .Value only access on nullable field
            var datedifference = (returnDate - bookReturnModel.c_due_date.Value).Days;

            var fine = 0;

            if (datedifference > 0)
            {
                fine = datedifference * 10;
            }
            else
            {
                fine = 0;
            }

            bookReturnModel.c_fine = fine;

            var res = userServices.ReturnBook(bookReturnModel);

            if (res == 1)
            {
                userServices.UpdateIssueStatus(bookReturnModel.c_issue_id);
                return Json(new { success = true, message = "Book return success" });
            }
            else
            {
                return Json(new { success = false, message = "Book return fail" });
            }
        }

        public IActionResult GetFineByIssueId(int issueid)
        {
            var fine = userServices.GetFineByIssueId(issueid);
            return Json(new { success = true, fine = fine });
        }

        public IActionResult ChangePassword()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ChangePassword(string Currentpass, string Newpass, string Confirmtpass)
        {
            var uid = HttpContext.Session.GetInt32("uid") ?? 0;

            if (uid == 0)
            {
                return RedirectToAction("Login", "Home");
            }

            if (Currentpass == null || Newpass == null || Confirmtpass == null)
            {
                TempData["msg"] = "Fill all required fields";
                return RedirectToAction("ChangePassword");
            }

            if(Newpass == Currentpass)
            {
                TempData["msg"] = "New password not same as current password";
                return RedirectToAction("ChangePassword");
            }

            var pattern = @"^(?=.*[A-Z])(?=.*[a-z])(?=.*\d)(?=.*[@$!%*?&]).{8,}$";

            if (!Regex.IsMatch(Newpass,pattern))
            {
                TempData["msg"] = "Password must contain upper, lower, number, special char, and be at least 8 chars long";
                return RedirectToAction("ChangePassword");
            }

            if(Newpass != Confirmtpass)
            {
                TempData["msg"] = "Confirm password not match";
                return RedirectToAction("ChangePassword");
            }

            var res = userServices.ChangePassword(uid, Currentpass, Newpass);

            if (res == 1)
            {
                TempData["msgsuccess"] = "Password change success";
                return RedirectToAction("ChangePassword");
            }
            else if (res == 0)
            {
                TempData["msg"] = "Current password not match";
                return RedirectToAction("ChangePassword");
            }
            else
            {
                TempData["msg"] = "Password change fail";
                return RedirectToAction("ChangePassword");
            }

        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Home");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View("Error!");
        }
    }
}