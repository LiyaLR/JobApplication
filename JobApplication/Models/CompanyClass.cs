using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace JobApplicationProject.Models
{
    public class CompanyClass
    {
        

        [Required(ErrorMessage = "Please enter company name")]
        public string Company_name { get; set; }

        [Required(ErrorMessage = "Please enter email")]
        [EmailAddress(ErrorMessage = "Enter a valid email address")]
        public string Email { get; set; }

        [Url(ErrorMessage = "Enter a valid website URL")]
        public string Website { get; set; }

        [Required(ErrorMessage = "Please enter company location")]
        public string Location { get; set; }

        [Required(ErrorMessage = "Please enter company description")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Enter username")]
        public string username { get; set; }

        [Required(ErrorMessage = "Enter password")]
       
        public string password { get; set; }

        [Required(ErrorMessage = "Confirm your password")]
        [Compare("password", ErrorMessage = "Password mismatch")]
       
        public string cpassword { get; set; }

        public string usermsg { get; set; }
    }
}