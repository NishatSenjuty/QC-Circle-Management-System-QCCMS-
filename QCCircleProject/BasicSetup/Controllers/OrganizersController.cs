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
    public class OrganizersController : Controller
    {
        // GET: Organizers
        [Route("a/organizers")]

        //Function For Departments Page - Session 
        public ActionResult Index()
        {
            if (MySession.Current.UserNo <= 0 || MySession.Current.UserRoleId <= 0)
            {
                return Redirect("~/admin/sign_in");
            }
            if (!MySession.Current.NavList.Contains("organizers")) // means short name in the menulist db table
            {
                return Json(new { error = true, message = "Invalid request detected! You are not authorized to access." }, JsonRequestBehavior.AllowGet);
            }
            return View("~/BasicSetup/Views/Organizer/Index.cshtml");
        }

        private string CheckSelections(Organizer organizer)
        {
            if (organizer.OrganizerType != "1" && organizer.OrganizerType != "2")
                return "Please select Organizer Event.";
            if (organizer.ActiveStatus != ActiveStatus.Active && organizer.ActiveStatus != ActiveStatus.Inactive)
                return "Please select Organizer Status.";
            if (DateParse.StringToDateTime(organizer.EventDateStr) == DateTime.MinValue)
                return "Please enter the Event Date as dd/mm/yyyy.";
            return null;
        }


        [HttpPost]
        public ActionResult ShowOrganizers()
        {

            using (QCCircleProjectDBcontext dBcontext = new QCCircleProjectDBcontext())
            {
                OrganizersGateway organizersGateway = new OrganizersGateway();

                var data = organizersGateway.ShowOrganizers(dBcontext);
                if (data == null)
                {
                    return Json(new { error = true, message = "Data Not Found." }, JsonRequestBehavior.AllowGet);
                }
                return Json(new { error = false, data }, JsonRequestBehavior.AllowGet);

            }
        }

        [HttpPost]
        public ActionResult SaveOrganizers([Bind(Include = "OrganizerName, Venue, EventName, EventDateStr, OrganizerType, ActiveStatus")] Organizer organizer)
        {
            if (!ModelState.IsValid)
            {
                return Json(new { error = true, message = "Please Input all the information properly." }, JsonRequestBehavior.AllowGet);
            }

            string problem = CheckSelections(organizer);
            if (problem != null)
            {
                return Json(new { error = true, message = problem }, JsonRequestBehavior.AllowGet);
            }

            organizer.InsertedBy = MySession.Current.UserNo;
            organizer.EventDate = DateParse.StringToDateTime(organizer.EventDateStr);

            using (QCCircleProjectDBcontext dBcontext = new QCCircleProjectDBcontext())
            {
                OrganizersGateway organizersGateway = new OrganizersGateway();

                int rowAffected = organizersGateway.SaveOrganizers(organizer, dBcontext);

                if (rowAffected == 1)
                {
                    return Json(new { error = false, message = "Saved Successfully." }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { error = true, message = "Operation Unsuccessful. Try again." }, JsonRequestBehavior.AllowGet);
            }
        }


        public ActionResult DeleteOrganizers(int? Id)
        {
            if (Id == null || Id <= 0)
            {
                return Json(new { error = true, message = "Error! Invalid Request detected." }, JsonRequestBehavior.AllowGet);
            }

            using (QCCircleProjectDBcontext dBcontext = new QCCircleProjectDBcontext())
            {
                OrganizersGateway organizersGateway = new OrganizersGateway();

                int rowAffected = organizersGateway.DeleteOrganizers(Convert.ToInt32(Id), dBcontext);
                if (rowAffected > 0)
                {
                    return Json(new { error = false, message = "Deleted Successfully." }, JsonRequestBehavior.AllowGet);
                }
                else if (rowAffected == -3)
                {
                    return Json(new { error = true, message = "ERROR! Invalid Request Detected. Company is not deleted." }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { error = true, message = "Oops!! Deletation Failed. Please try again later." }, JsonRequestBehavior.AllowGet);

            }

        }

        [HttpPost]
        public ActionResult EditOrganizers([Bind(Include = "Id,OrganizerName, Venue, EventName, EventDateStr, OrganizerType, ActiveStatus")] Organizer organizer)
        {
            if (!ModelState.IsValid)
            {
                return Json(new { error = true, message = "Please Input all the information properly." }, JsonRequestBehavior.AllowGet);
            }

            string problem = CheckSelections(organizer);
            if (problem != null)
            {
                return Json(new { error = true, message = problem }, JsonRequestBehavior.AllowGet);
            }

            organizer.EventDate = DateParse.StringToDateTime(organizer.EventDateStr);
            organizer.UpdatedBy = MySession.Current.UserNo;

            using (QCCircleProjectDBcontext dBcontext = new QCCircleProjectDBcontext())
            {
                OrganizersGateway organizersGateway = new OrganizersGateway();

                int rowAffected = organizersGateway.EditOrganizers(organizer, dBcontext);
                {
                    if (rowAffected > 0)
                    {
                        return Json(new { error = false, message = "Updated Successfully." }, JsonRequestBehavior.AllowGet);
                    }
                    else if (rowAffected == 0)
                    {
                        return Json(new { error = true, message = "Data not updated. You did not chane any." }, JsonRequestBehavior.AllowGet);
                    }
                    else if (rowAffected < -3)
                    {
                        return Json(new { error = true, message = "ERROR! Invalid Request Detected. Company is not updated." }, JsonRequestBehavior.AllowGet);
                    }

                    return Json(new { error = true, message = "Oops!! Updatation Failed. Please try again later." }, JsonRequestBehavior.AllowGet);

                }

            }
        }


        [HttpPost]
        public ActionResult ShowOrganizersForDropDown()
        {

            using (QCCircleProjectDBcontext dBcontext = new QCCircleProjectDBcontext())
            {
                OrganizersGateway organizersGateway = new OrganizersGateway();
                
                var data = organizersGateway.ShowOrganizersForDropDown(dBcontext);
                if (data == null)
                {
                    return Json(new { error = true, message = "Data Not Found." }, JsonRequestBehavior.AllowGet);
                }
                return Json(new { error = false, data }, JsonRequestBehavior.AllowGet);

            }
        }
    }
}