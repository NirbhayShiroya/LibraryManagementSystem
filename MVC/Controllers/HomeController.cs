using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MVC.BAL;
using MVC.Models;

namespace MVC.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    private readonly UserServices userServices;

    private readonly IWebHostEnvironment webHostEnvironment;

    public HomeController(ILogger<HomeController> logger, UserServices services, IWebHostEnvironment hostEnvironment)
    {
        _logger = logger;
        userServices = services;
        webHostEnvironment = hostEnvironment;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Login(LoginModel login)
    {
         if (!ModelState.IsValid)
        {
            var errors = ModelState
                .Where(e => e.Value.Errors.Any())
                .ToDictionary(
                    e => e.Key,
                    e => e.Value.Errors.First().ErrorMessage);

            return Json(new { success = false, errors });
        }

        var res = userServices.Login(login);

        if(res != null)
        {
            if(res.c_role == "Admin")
            {
                HttpContext.Session.SetInt32("aid",res.c_user_id);
                HttpContext.Session.SetString("aemail",res.c_email);
                return Json(new{success=true,message="Admin login success",url="/Admin/Index"});
            }
            else
            {
                HttpContext.Session.SetInt32("uid",res.c_user_id);
                HttpContext.Session.SetString("uemail",res.c_email);
                return Json(new{success=true,message="User login success",url="/User/Index"});
            }
        }
        else
        {
            return Json(new{success=false,message="User not exist"});
        }
    }

    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Register(UserModel user)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState
                .Where(e => e.Value.Errors.Any())
                .ToDictionary(
                    e => e.Key,
                    e => e.Value.Errors.First().ErrorMessage);

            return Json(new { success = false, errors });
        }

        if (user.c_image_form != null && user.c_image_form.Length > 0)
        {
            var uploadfolder = Path.Combine(webHostEnvironment.WebRootPath, "ProfileImage");

            if (!Directory.Exists(uploadfolder))
            {
                Directory.CreateDirectory(uploadfolder);
            }

            var filename = Guid.NewGuid().ToString() + Path.GetExtension(user.c_image_form.FileName);

            var filepath = Path.Combine(uploadfolder, filename);

            using (var stream = new FileStream(filepath, FileMode.Create))
            {
                user.c_image_form.CopyTo(stream);
            }

            user.c_image = filename;
        }

        if (!string.IsNullOrEmpty(Request.Form["c_hobby"]))
        {
            user.c_hobby = Request.Form["c_hobby"];
        }

        user.c_role = "User";

        user.c_status = "Active";

        var res = userServices.Register(user);

        if (res == 1)
        {
            return Json(new { success = true, message = "Register success" });
        }
        else if (res == 0)
        {
            return Json(new { success = false, message = "User already exist" });
        }
        else
        {
            return Json(new { success = false, message = "Register fail" });
        }
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
