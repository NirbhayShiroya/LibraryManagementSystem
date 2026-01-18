using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MVC.BAL;
using MVC.Models;

namespace MVC.Controllers
{
    public class AdminController : Controller
    {
        private readonly ILogger<AdminController> _logger;

        private readonly AdminServices adminServices;

        public AdminController(ILogger<AdminController> logger, AdminServices services)
        {
            _logger = logger;
            adminServices = services;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddBook(BookModel book)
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

            var res = adminServices.AddBook(book);

            if (res == 1)
            {
                return Json(new { success = true, message = "Book add success" });
            }
            else
            {
                return Json(new { success = false, message = "Book add fail" });
            }
        }

        [HttpPost]
        public IActionResult UpdateBookDetails(BookModel book)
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

            var res = adminServices.UpdateBookDetails(book);

            if (res == 1)
            {
                return Json(new { success = true, message = "Book update success" });
            }
            else
            {
                return Json(new { success = false, message = "Book update fail" });
            }
        }

        [HttpPost]
        public IActionResult DeleteBook(int bookid)
        {
            var res = adminServices.DeleteBook(bookid);

            if (res == 1)
            {
                return Json(new { success = true, message = "Book delete success" });
            }
            else
            {
                return Json(new { success = false, message = "Book delete fail" });
            }
        }

        public IActionResult GetAllBooks()
        {
            var res = adminServices.GetAllBooks();

            return Json(new { data = res, total = res.Count });
        }

        public IActionResult TotalFine()
        {
            var totalFine = adminServices.TotalFine();

            return Json(new{success=true,totalFine = totalFine});
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View("Error!");
        }
    }
}