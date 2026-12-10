using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace JobApplicationProject.Models
{
    public class ApplicationClass
    {
        public int Jobseeker_id { get; set; }
        public int jobid { get; set; }
        public DateTime applydate { get; set; }
        public string resume { get; set; }
        public string status { get; set; }
    }
}