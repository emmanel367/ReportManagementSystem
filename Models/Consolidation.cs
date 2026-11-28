using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ReportManagementSystem.Models
{
    public class Consolidation
    {
        public int ID { get; set; }
        public int DatabaseID { get; set; }
        public int QueryID { get; set; }
        public int ReportID { get; set; }
    }
}