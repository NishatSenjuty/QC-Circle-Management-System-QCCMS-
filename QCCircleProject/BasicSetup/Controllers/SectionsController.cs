using QCCircleProject.Context;
using QCCircleProject.Gateway;
using QCCircleProject.Models;
using QCCircleProject.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QCCircleProject.BasicSetup.Controllers
{
    public class SectionsController : Controller
    {
        [Route("a/sections")]

        public ActionResult Index()
        {
            if (MySession.Current.UserNo <= 0 || MySession.Current.UserRoleId <= 0)
            {
                return Redirect("~/admin/sign_in");
            }
            if (!MySession.Current.NavList.Contains("sections")) // means short name in the menulist db table
            {
                return Json(new { error = true, message = "Invalid request detected! You are not authorized to access." }, JsonRequestBehavior.AllowGet);
            }
            return View("~/BasicSetup/Views/Section/Index.cshtml");
        }


        [HttpPost]
        public ActionResult AddSection([Bind(Include = "SectionName,SectionActiveStatus ")] Section Section)
        {
            if (!ModelState.IsValid)
            {
                return Json(new { error = true, message = "Please Input all the information properly." }, JsonRequestBehavior.AllowGet);
            }


            using (QCCircleProjectDBcontext dBcontext = new QCCircleProjectDBcontext())
            {
                SectionsGateway SectionsGateway = new SectionsGateway();

                int rowAffected = SectionsGateway.AddSection(Section, dBcontext);
                if (rowAffected == 1)
                {
                    return Json(new { error = false, message = "Saved Successfully." }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { error = true, message = "Operation Unsuccessful. Try again." }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult ShowSections()
        {

            using (QCCircleProjectDBcontext dBcontext = new QCCircleProjectDBcontext())
            {
                SectionsGateway SectionsGateway = new SectionsGateway();

                var data = SectionsGateway.GetSection(dBcontext);
                if (data == null)
                {
                    return Json(new { error = true, message = "Data Not Found." }, JsonRequestBehavior.AllowGet);
                }
                return Json(new { error = false, data }, JsonRequestBehavior.AllowGet);

            }
        }


        public ActionResult DeleteSection(int? Id)
        {
            if (Id == null || Id <= 0)
            {
                return Json(new { error = true, message = "Error! Invalid Request detected." }, JsonRequestBehavior.AllowGet);
            }

            using (QCCircleProjectDBcontext dBcontext = new QCCircleProjectDBcontext())
            {
                SectionsGateway SectionsGateway = new SectionsGateway();

                int rowAffected = SectionsGateway.DeleteSection(Convert.ToInt32(Id), dBcontext);
                if (rowAffected > 0)
                {
                    return Json(new { error = false, message = "Deleted Successfully." }, JsonRequestBehavior.AllowGet);
                }
                else if (rowAffected == -3)
                {
                    return Json(new { error = true, message = "ERROR! Invalid Request Detected. Deletation Unsuccessful." }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { error = true, message = "Oops!! Deletation Failed. Please try again later." }, JsonRequestBehavior.AllowGet);

            }

        }


        [HttpPost]
        public ActionResult EditSection([Bind(Include = "Id,SectionName,SectionActiveStatus")] Section Section) //,CompanyId
        {
            if (!ModelState.IsValid)
            {
                return Json(new { error = true, message = "Please Input all the information properly." }, JsonRequestBehavior.AllowGet);
            }

            using (QCCircleProjectDBcontext dBcontext = new QCCircleProjectDBcontext())
            {
                SectionsGateway SectionsGateway = new SectionsGateway();

                int rowAffected = SectionsGateway.EditSection(Section, dBcontext);
                {
                    if (rowAffected > 0)
                    {
                        return Json(new { error = false, message = "Updated Successfully." }, JsonRequestBehavior.AllowGet);
                    }
                    else if (rowAffected == 0)
                    {
                        return Json(new { error = true, message = "Data not updated. You did not change any." }, JsonRequestBehavior.AllowGet);
                    }
                    else if (rowAffected < -3)
                    {
                        return Json(new { error = true, message = "ERROR! Invalid Request Detected. Location is not updated." }, JsonRequestBehavior.AllowGet);
                    }

                    return Json(new { error = true, message = "Oops!! Updatation Failed. Please try again later." }, JsonRequestBehavior.AllowGet);

                }

            }
        }

        [HttpPost]
        public ActionResult ShowSectionsForDropDownInEmpInfo()
        {

            using (QCCircleProjectDBcontext dBcontext = new QCCircleProjectDBcontext())
            {
                SectionsGateway SectionsGateway = new SectionsGateway();
                
                var data = SectionsGateway.ShowSectionsForDropDownInEmpInfo(dBcontext);

                if (data == null)
                {
                    return Json(new { error = true, message = "Data Not Found." }, JsonRequestBehavior.AllowGet);
                }
                return Json(new { error = false, data }, JsonRequestBehavior.AllowGet);

            }
        }
    }
}