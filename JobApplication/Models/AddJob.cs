using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace JobApplicationProject.Models
{
    public class AddJob
    {
        public int Job_id { get; set; }

        public int Company_id { get; set; }

        [Required(ErrorMessage = "Enter job title")]
        public string Jobtitle { get; set; }

        [Required(ErrorMessage = "Enter job description")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Enter qualification")]
        public string Qualification { get; set; }

        public string Requirements { get; set; }

        public string Experience { get; set; }

        public string Salary { get; set; }

        [Required(ErrorMessage = "Select job type")]
        public string Job_type { get; set; }

        public DateTime? Posted_date { get; set; }

        [Required(ErrorMessage = "Select last date")]
        [DataType(DataType.Date)]
        public DateTime? Last_date { get; set; }

        public string Status { get; set; }

        public string Location { get; set; }

        public string msg { get; set; }
    }
}
