using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace MVC.Models
{
    public class BookModel
    {
        public int c_book_id{get;set;}

        [Required(ErrorMessage ="Book name is required")]
        public string c_book_name{get;set;}

        [Required(ErrorMessage ="Author is required")]
        public string c_author{get;set;}

        [Required(ErrorMessage ="Category is required")]
        public string c_category{get;set;}

        [Required(ErrorMessage ="Quantity is required")]
        [Range(1,int.MaxValue,ErrorMessage ="Quantity should be numeric and greater then 1")]
        public int? c_quantity{get;set;}

        public int? c_availableqty{get;set;}
    }
}