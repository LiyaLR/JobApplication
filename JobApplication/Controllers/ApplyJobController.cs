using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using JobApplicationProject.Models;

namespace JobApplicationProject.Controllers
{
    public class ApplyJobController : Controller
    {
        // GET: ApplyJob
        MVCprojectEntities obj = new MVCprojectEntities();
        public ActionResult ApplicationJob_load(int id)
        {
            int jid = id;
            Session["Jid"] = jid;
            
            int userid = Convert.ToInt32(Session["uid"]);

            var alreadyApplied = obj.JobApplications.Any(x =>
                x.Jobseeker_id == userid && x.Job_id == jid);

            ViewBag.isapplied = alreadyApplied;


            return View();
        }

        public ActionResult Application_click(HttpPostedFileBase file, ApplicationClass clsobj)
        {
            if (Session["uid"] == null)
            {
                return RedirectToAction("Login_load", "LoginPage");
            }
            int userid = Convert.ToInt32(Session["uid"]);
            int jid = Convert.ToInt32(Session["Jid"]);
            if (ModelState.IsValid)
            {
                if (file.ContentLength > 0)
                {
                    string fname = Path.GetFileName(file.FileName);
                    var s = Server.MapPath("~/Resume Application");
                    string pa = Path.Combine(s, fname);
                    file.SaveAs(pa);

                    var fullpath = Path.Combine("~/Resume Application", fname);
                    clsobj.resume = fullpath;
                }
                clsobj.Jobseeker_id = userid;
                clsobj.jobid = jid;
                clsobj.applydate = DateTime.Now;
                clsobj.status = "Applied";
                JobApplication jobapp = new JobApplication();

                jobapp.Jobseeker_id = clsobj.Jobseeker_id;
                jobapp.Job_id = clsobj.jobid;
                jobapp.Applied_date = clsobj.applydate;
                jobapp.Resume = clsobj.resume;
                jobapp.Application_status = clsobj.status;

                obj.JobApplications.Add(jobapp);
                obj.SaveChanges();

                TempData["SuccessMessage"] = "Application submitted successfully!";
                return RedirectToAction("UserHome", "LoginPage");
            }
            return View();

        }
        
    }
}