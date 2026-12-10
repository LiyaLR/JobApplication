using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using JobApplicationProject.Models;
namespace JobApplicationProject.Controllers
{
    public class CompanyController : Controller
    {
        MVCprojectEntities obj = new MVCprojectEntities();

        // GET: Company
        public ActionResult CompanyHome()
        {
            return View();
        }

        public ActionResult AddJob_Pageload()
        {
            return View();
        }
        public ActionResult Com_Insertpageload()
        {
            return View();
        }
        public ActionResult Company_Click(CompanyClass clsobj)
        {
            if (ModelState.IsValid)
            {
                var mid = obj.sp_Maxid().FirstOrDefault();
                int uid = Convert.ToInt32(mid);
                int regid = 0;
                if (uid == 0)
                {
                    regid = 1;
                }
                else
                {
                    regid = uid + 1;

                }

                // Insert company details
                obj.sp_AddCompany(
                    regid,
                    clsobj.Company_name,
                    clsobj.Email,
                    clsobj.Website,
                    clsobj.Location,
                    clsobj.Description
                );
                obj.sp_CreateUser(regid,clsobj.username, clsobj.password, "Recruiter");


                clsobj.usermsg = "Successfully Registered";

                return View("Com_Insertpageload", clsobj);
            }
            else
            {
                return View("Com_Insertpageload", clsobj);
            }
        }

        public ActionResult AddJob_Click(AddJob clsobj)
        {
           
            if (ModelState.IsValid)
            {
                int uid = Convert.ToInt32(Session["uid"]);

                // Get Company_id using the logged-in Userid
                //int cid =Convert.ToInt32( obj.sp_companyid(uid).FirstOrDefault());

                if (uid == 0)
                {
                    ModelState.AddModelError("", "Company profile not found");
                    return View("AddJob_Pageload", clsobj);
                }

                obj.sp_AddJob(
                    uid,
                    clsobj.Jobtitle,
                    clsobj.Description,
                    clsobj.Qualification,
                    clsobj.Requirements,
                    clsobj.Experience,
                    clsobj.Salary,
                    clsobj.Job_type,
                    DateTime.Now,
                    clsobj.Last_date.Value,
                    "Active",
                    clsobj.Location
                );

                clsobj.msg = "Job Posted Successfully!";
                return View("AddJob_Pageload", clsobj);
            }

            return View("AddJob_Pageload", clsobj);
            //return Content("Add job is working");
        }
        public ActionResult Applications()
        {
            if (Session["uid"] == null)
            {
                return RedirectToAction("Login_Pageload", "LoginPage");
            }

            int companyid = Convert.ToInt32(Session["uid"]);

            var applications = obj.vw_CompanyApplications(companyid).ToList();

            return View(applications);
        }
    }
}