using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using JobApplicationProject.Models;
namespace JobApplicationProject.Controllers
{
    public class LoginPageController : Controller
    {
        // GET: LoginPage
        MVCprojectEntities obj = new MVCprojectEntities();
        
        public ActionResult UserHome()
        {
            var getData = obj.sp_GetAllJobs().ToList();

            List<JobDisplay> joblist = new List<JobDisplay>();

            foreach (var item in getData)
            {
                var jobcls = new JobDisplay
                {
                    Job_id = item.Job_id,
                    Jobtitle = item.Jobtitle,
                    Job_type = item.Job_type,
                    Qualification = item.Qualification,
                    Experience = item.Experience,
                    Salary = item.Salary,
                    Description = item.Description,
                    Last_date = item.Last_date
                };

                joblist.Add(jobcls);
            }
            return View(joblist);
        }
    
        public ActionResult CompanyHome()
        {
            return View();
        }
        public ActionResult Login_Pageload()
        {
            return View();
        }
        public ActionResult Login_Click(LoginClass objcls)
        {
            if (ModelState.IsValid)
            {
                var val = obj.sp_Countid(objcls.username, objcls.password).First();
                if (val == 1)
                {
                    var data = obj.sp_UserLogin(objcls.username, objcls.password).FirstOrDefault();
               
                    Session["uid"] = data.Regid;

                    if (data.Role == "JobSeeker")
                    {
                        return RedirectToAction("UserHome");
                    }
                    else if (data.Role == "Recruiter")
                    {
                        return RedirectToAction("CompanyHome");
                    }

                }
                else
                {
                    ModelState.Clear();
                    objcls.msg = "Invalid username and password";
                    return View("Login_Pageload", objcls);
                }
            }
            else
            {
                ModelState.Clear();
                objcls.msg = "Invalid username and password";
                return View("Login_Pageload", objcls);
            }

            return View("Login_Pageload", objcls);
        }
    }
}