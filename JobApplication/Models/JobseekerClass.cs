using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace JobApplicationProject.Models
{
    public class JobseekerClass
    {
        

        [Required(ErrorMessage = "Please enter your name")]

        public string Name { get; set; }

        [DataType(DataType.Date)]
        public DateTime? Dob { get; set; }


        [EmailAddress(ErrorMessage = "Enter a valid email address")]

        public string Email { get; set; }

        [Required(ErrorMessage = "Please enter your phone number")]
        [Phone(ErrorMessage = "Enter a valid phone number")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Please enter your address")]
       
        public string Address { get; set; }

        [Required(ErrorMessage = "Please select your gender")]
        public string Gender { get; set; }

        public string Skills { get; set; }

        [Required(ErrorMessage = "Please enter your qualification")]
      
        public string Qualification { get; set; }

        public string Resume
        {
            get; set;
        }
        [Required(ErrorMessage = "Enter Username")]
        public string username { get; set; }
        [Required(ErrorMessage = "Enter Password")]
        public string password{get; set;}
        [Compare("password", ErrorMessage = "Password mismatch")]
        public string cpassword { set; get; }
        public string usermsg { set; get; }
    }
}