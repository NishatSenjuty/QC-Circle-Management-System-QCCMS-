using QCCircleProject.Context;
using QCCircleProject.Gateway;
using QCCircleProject.Models;
using QCCircleProject.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QCCircleProject.Controllers
{
    public class DesignationsController : Controller
    {
        [Route("a/designations")]
        //Function For Designations Page - Session 

        public ActionResult Index()
        {
            if (MySession.Current.UserNo <= 0 || MySession.Current.UserRoleId <= 0)
            {
                return Redirect("~/admin/sign_in");
            }
            if (!MySession.Current.NavList.Contains("designations")) // means short name in the menulist db table
            {
                return Json(new { error = true, message = "Invalid request detected! You are not authorized to access." }, JsonRequestBehavior.AllowGet);
            }

            return View("~/BasicSetup/Views/Designations/Index.cshtml");

        }

        // Function For Designations Page - Saving New Designation in database *

        [HttpPost]
        public ActionResult AddDesignation([Bind(Include = "DesignationName,DesignationActiveStatus ")] Designation designation) 
        {
            if (!ModelState.IsValid)
            {
                return Json(new { error = true, message = "Please Input all the information properly." }, JsonRequestBehavior.AllowGet);
            }


            using (QCCircleProjectDBcontext dBcontext = new QCCircleProjectDBcontext())
            {
                DesignationsGateway designationsGateway = new DesignationsGateway();

                int rowAffected = designationsGateway.AddDesignation(designation, dBcontext);
                if (rowAffected == 1)
                {
                    return Json(new { error = false, message = "Saved Successfully." }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { error = true, message = "Operation Unsuccessful. Try again." }, JsonRequestBehavior.AllowGet);
            }
        }

        //Function for Designations Page - Showing data on Designation List Table in view *
        [HttpPost]
        public ActionResult ShowDesignations()
        {

            using (QCCircleProjectDBcontext dBcontext = new QCCircleProjectDBcontext())
            {
                DesignationsGateway designationsGateway = new DesignationsGateway();

                var data = designationsGateway.GetDesignation(dBcontext);
                if (data == null)
                {
                    return Json(new { error = true, message = "Data Not Found." }, JsonRequestBehavior.AllowGet);
                }
                return Json(new { error = false, data }, JsonRequestBehavior.AllowGet);

            }
        }


        //Function for Designations Page - Delete Designation by Delete Button Icon in Action on Designation List Table *
        public ActionResult DeleteDesignation(int? Id)
        {
            if (Id == null || Id <= 0)
            {
                return Json(new { error = true, message = "Error! Invalid Request detected." }, JsonRequestBehavior.AllowGet);
            }

            using (QCCircleProjectDBcontext dBcontext = new QCCircleProjectDBcontext())
            {
                DesignationsGateway designationsGateway = new DesignationsGateway();

                int rowAffected = designationsGateway.DeleteDesignation(Convert.ToInt32(Id), dBcontext);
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

        //Function for Designations Page - Edit Designation by Edit Button Icon in Action on Designation List Table *

        [HttpPost]
        public ActionResult EditDesignation([Bind(Include = "Id,DesignationName,DesignationActiveStatus")] Designation designation) //,CompanyId
        {
            if (!ModelState.IsValid)
            {
                return Json(new { error = true, message = "Please Input all the information properly." }, JsonRequestBehavior.AllowGet);
            }

            using (QCCircleProjectDBcontext dBcontext = new QCCircleProjectDBcontext())
            {
                DesignationsGateway designationsGateway = new DesignationsGateway();

                int rowAffected = designationsGateway.EditDesignation(designation, dBcontext);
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

        //Function for EmployeeInformation Page - Showing list of Designations in DropDown  *
        [HttpPost]
        public ActionResult ShowDesignationsForDropDownInEmpInfo()
        {

            using (QCCircleProjectDBcontext dBcontext = new QCCircleProjectDBcontext())
            {
                DesignationsGateway designationsGateway = new DesignationsGateway();
                var data = designationsGateway.ShowDesignationsForDropDownInEmpInfo(dBcontext);
                if (data == null)
                {
                    return Json(new { error = true, message = "Data Not Found." }, JsonRequestBehavior.AllowGet);
                }
                return Json(new { error = false, data }, JsonRequestBehavior.AllowGet);

            }
        }

    }
}