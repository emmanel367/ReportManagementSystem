using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ReportManagementSystem.Models
{
    public class AccessRight
    {
        public int ID { get; set; }

        public int UserGroupID { get; set; }

        public int ModuleID { get; set; }

        public int ModuleActionID { get; set; }

        public bool Active { get; set; }

        public int CreatedBy { get; set; }

        public DateTime DateCreated { get; set; }

        public int ModifiedBy { get; set; }

        public DateTime DateModified { get; set; }
    }
}