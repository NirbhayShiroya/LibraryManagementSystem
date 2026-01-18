using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace MVC.Models
{
    public class LoginModel
    {
        [Required(ErrorMessage = "Email is required")]
        public string c_email { get; set; }

        [Required(ErrorMessage = "Password is required")]
        public string c_password { get; set; }

    }
}