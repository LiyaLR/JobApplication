using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data;
using System.Data.SqlClient;
using JobApplicationProject.Models;
using System.Configuration;

namespace JobApplicationProject.Controllers
{
    public class JobSearchController : Controller
    {
        // GET: JobSearch
    
        public ActionResult SearchJob_click(JobDisplay clsobj)
        {
            string qry = "";

            if (!string.IsNullOrWhiteSpace(clsobj.Salary))
            {
                qry += " and Salary like '%" + clsobj.Salary + "%'";
            }

            if (!string.IsNullOrWhiteSpace(clsobj.Experience))
            {
                qry += " and Experience like '%" + clsobj.Experience + "%'";
            }

            if (!string.IsNullOrWhiteSpace(clsobj.Job_type))
            {
                qry += " and Job_type like '%" + clsobj.Job_type + "%'";
            }

            return View("~/Views/LoginPage/UserHome.cshtml", getdata(qry));
           
        }

        private List<JobDisplay> getdata(string qry)
        {
            List<JobDisplay> joblist = new List<JobDisplay>();

            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["importdataconnection"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_jobsearch", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@qry", qry);

                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    JobDisplay jobcls = new JobDisplay();

                    jobcls.Job_id = Convert.ToInt32(dr["Job_id"]);
                    jobcls.Company_id = Convert.ToInt32(dr["Company_id"]);
                    jobcls.Jobtitle = dr["Jobtitle"].ToString();
                    jobcls.Description = dr["Description"].ToString();
                    jobcls.Job_type = dr["Job_type"].ToString();
                    jobcls.Experience = dr["Experience"].ToString();
                    jobcls.Salary = dr["Salary"].ToString();
                    jobcls.Qualification = dr["Qualification"].ToString();

                    joblist.Add(jobcls);
                }
            }

            return joblist;
        }
    }
}