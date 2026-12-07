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
    public class LocationsController : Controller
    {
        // GET: Locations
        [Route("a/locations")]

        //Function For Locations Page - Session *
        public ActionResult Index()
        {
            if (MySession.Current.UserNo <= 0 || MySession.Current.UserRoleId <= 0)
            {
                return Redirect("~/admin/sign_in");
            }
            if (!MySession.Current.NavList.Contains("locations")) // means short name in the menulist db table
            {
                return Json(new { error = true, message = "Invalid request detected! You are not authorized to access." }, JsonRequestBehavior.AllowGet);
            }
            return View("~/BasicSetup/Views/Locations/Index.cshtml");

        }

        // Function For Locations Page - Saving New Locations in database *

        [HttpPost]
        public ActionResult AddLocation([Bind(Include = "LocationName,LocationActiveStatus,CompanyId")] Location location) 
        {
            if (!ModelState.IsValid)
            {
                return Json(new { error = true, message = "Please Input all the information properly." }, JsonRequestBehavior.AllowGet);
            }


            using (QCCircleProjectDBcontext dBcontext = new QCCircleProjectDBcontext())
            {
                LocationsGateway locationsGateway = new LocationsGateway();

                int rowAffected = locationsGateway.AddLocation(location, dBcontext);

                if(rowAffected == 1)
                {
                    return Json(new { error = false, message = "Saved Successfully." }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { error = true, message = "Operation Unsuccessful. Try again." }, JsonRequestBehavior.AllowGet);
            }
        }

        //Function for Locations Page - Showing data on Location List Table in view *
        [HttpPost]
        public ActionResult ShowLocations()
        {

            using (QCCircleProjectDBcontext dBcontext = new QCCircleProjectDBcontext())
            {
                LocationsGateway locationsGateway = new LocationsGateway();

                var data = locationsGateway.GetLocations(dBcontext);
                if (data == null)
                {
                    return Json(new { error = true, message = "Data Not Found." }, JsonRequestBehavior.AllowGet);
                }
                return Json(new { error = false, data }, JsonRequestBehavior.AllowGet);

            }
        }

        //Function for Locations Page - Delete Location by Delete Button Icon in Action on Location List Table *
        public ActionResult Deletelocation(int? Id)
        {
            if (Id == null || Id <= 0)
            {
                return Json(new { error = true, message = "Error! Invalid Request detected." }, JsonRequestBehavior.AllowGet);
            }

            using (QCCircleProjectDBcontext dBcontext = new QCCircleProjectDBcontext())
            {
                LocationsGateway locationsGateway = new LocationsGateway();

                int rowAffected = locationsGateway.DeleteLocation(Convert.ToInt32(Id), dBcontext);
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

        //Function for Locations Page - Edit Location by Edit Button Icon in Action on Location List Table *
        [HttpPost]
        public ActionResult EditLocation([Bind(Include = "Id,CompanyId,LocationName,LocationActiveStatus")] Location location)
        {
            if (!ModelState.IsValid)
            {
                return Json(new { error = true, message = "Please Input all the information properly." }, JsonRequestBehavior.AllowGet);
            }

            //if (location.CompanyId <= 0)
            //{
            //    return Json(new { error = true, message = "ERROR! Invalid Request Detected." }, JsonRequestBehavior.AllowGet);
            //}

            using (QCCircleProjectDBcontext dBcontext = new QCCircleProjectDBcontext())
            {
                LocationsGateway locationsGateway = new LocationsGateway();

                int rowAffected = locationsGateway.EditLocation(location, dBcontext);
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

    }
}