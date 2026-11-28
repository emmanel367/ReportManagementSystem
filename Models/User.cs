using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ReportManagementSystem.Models
{
    public class User
    {
        public int ID { get; set; }

        public string Password { get; set; }

        public string Email { get; set; }

        public string UserName { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public int CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public int ModifiedBy { get; set; }

        public DateTime ModifiedDate { get; set; }

        public bool Active { get; set; }

        public bool Reset_Password { get; set; }

        public DateTime? Last_Login { get; set; }

        public string Phone { get; set; }

        public int UserGroupID { get; set; }
    }
}