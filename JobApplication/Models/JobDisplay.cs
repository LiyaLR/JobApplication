using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace JobApplicationProject.Models
{
    public class JobDisplay
    {
        public int Job_id { get; set; }
        public int Company_id { get; set; }
        public string Jobtitle { get; set; }
        public string Job_type { get; set; }
        public string Qualification { get; set; }
        public string Experience { get; set; }
        public string Salary { get; set; }
        public string Description { get; set; }
        public DateTime? Posted_date { get; set; }
        public DateTime? Last_date { get; set; }
        public string Location { get; set; }

        
    }
}