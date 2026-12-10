using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using JobApplicationProject.Models;
namespace JobApplicationProject.Controllers
{
    public class JobseekerController : Controller
    {
        MVCprojectEntities obj = new MVCprojectEntities();
        // GET: Jobseeker
        public ActionResult Seeker_Insertpageload()
        {
            return View();
        }
        public ActionResult Reg_Click(JobseekerClass clsobj)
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
                obj.sp_AddJobseeker(regid, clsobj.Name, clsobj.Dob, clsobj.Email,
        clsobj.Phone,
        clsobj.Address,
        clsobj.Gender,
        clsobj.Skills,
        clsobj.Qualification,
        clsobj.Resume);
                obj.sp_CreateUser(regid,clsobj.username, clsobj.password, "JobSeeker");

                clsobj.usermsg = "Successfully Inserted";
                return View("Seeker_Insertpageload", clsobj);

            }
            else
            {
                return View("Seeker_Insertpageload", clsobj);

            }
        }
    }
}