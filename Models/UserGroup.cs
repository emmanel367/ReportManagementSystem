using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ReportManagementSystem.Models
{
    public class UserGroup
    {
        public int ID { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public int CreatedBy { get; set; }
        public DateTime DateCreated { get; set; }
        public string ModifiedBy { get; set; }
        public DateTime DateModified { get; set; }
    }
}