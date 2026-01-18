using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MVC.Models
{
    public class BookReturnModel
    {
        public int c_return_id{get;set;}

        public int c_user_id{get;set;}

        public int c_issue_id{get;set;}

        public DateTime c_return_date{get;set;}

        public int c_fine{get;set;}

        public DateTime? c_due_date{get;set;}

    }
}