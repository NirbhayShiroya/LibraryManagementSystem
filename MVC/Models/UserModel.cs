using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace MVC.Models
{
    public class UserModel
    {
        public int c_user_id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        public string c_name { get; set; }

        [Required(ErrorMessage = "Email is required")]
        // [RegularExpression(@"^[a-z0-9._%+-]+@[a-z0-9.-]+\.[a-z]{2,}$",ErrorMessage ="Enter valid email")]
        public string c_email { get; set; } 

        [Required(ErrorMessage = "Password is required")]
        [RegularExpression(@"^(?=.*[A-Z])(?=.*[a-z])(?=.*\d)(?=.*[@$!%*?&]).{8,}$",
        ErrorMessage = "Password must contain upper, lower, number, special char, and be at least 8 chars long.")]
        public string c_password { get; set; }

        [Required(ErrorMessage = "Confirm password is required")]
        [Compare("c_password", ErrorMessage = "confirm password not match")]
        public string c_confirm_password { get; set; }

        [Required(ErrorMessage = "Select gender")]
        public string c_gender { get; set; }

        [Required(ErrorMessage = "Mobile is required")]
        [StringLength(10, MinimumLength = 10, ErrorMessage = "Mobile number must be exactly 10 digits")]
        [RegularExpression(@"^[0-9]{10}$", ErrorMessage = "Mobile number must contain only digits")]
        public string c_mobile { get; set; }

        [Required(ErrorMessage = "Department is required")]
        public string c_department { get; set; }

        [Required(ErrorMessage = "Select state")]
        public string c_state { get; set; }

        [Required(ErrorMessage = "Select city")]
        public string c_city { get; set; }

        [Required(ErrorMessage = "Select hobby")]
        public string c_hobby { get; set; }

        public string? c_role { get; set; }

        public string? c_image { get; set; }

        [Required(ErrorMessage = "Image is required")]
        public IFormFile c_image_form { get; set; }

        public string? c_status { get; set; }

        // use Range() for validation Required() not work
        // [Range(typeof(bool), "true", "true", ErrorMessage = "Accept terms and condition")]   
        public bool c_terms{get;set;}
    }
}