using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace MVC.Models
{
    public class BookIssueModel
    {
        public int c_issue_id{get;set;}
    
        public int?  c_book_id{get;set;}

        public int?  c_user_id{get;set;}

        public DateTime? c_issue_date{get;set;}

        [Required(ErrorMessage ="Due date is required")]
        public DateTime? c_due_date{get;set;}

        public string? c_status{get;set;}

        public string? c_book_name{get;set;}

    }
}