using QCCircleProject.Context;
using QCCircleProject.Gateway;
using QCCircleProject.Models;
using QCCircleProject.Utilities;
using Microsoft.Ajax.Utilities;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Services.Description;

namespace QCCircleProject.Controllers
{
    public class CompaniesController : Controller
    {
        // GET: Companies

        [Route("a/companies")]

        //Function For Companies Page - Session  *
        public ActionResult Index()
        {
            if (MySession.Current.UserNo <= 0 || MySession.Current.UserRoleId <= 0)
            {
                return Redirect("~/admin/sign_in");
            }
            if (!MySession.Current.NavList.Contains("companies")) // means short name in the menulist db table
            {
                return Json(new { error = true, message = "Invalid request detected! You are not authorized to access." }, JsonRequestBehavior.AllowGet);
            }
            return View("~/BasicSetup/Views/Companies/Index.cshtml");
        }

        // Function For Companies Page - Saving New Company in database *
        [HttpPost]
        public ActionResult AddCompany([Bind(Include = "CompanyShortName,CompanyName,CompanyActiveStatus")] Company company) 
        {
            if (!ModelState.IsValid)
            {
                return Json(new { error = true, message = "Please Input all the information properly." }, JsonRequestBehavior.AllowGet);
            }


            using (QCCircleProjectDBcontext dBcontext = new QCCircleProjectDBcontext())
            {
                CompaniesGateway companiesGateway = new CompaniesGateway();

                int rowAffected = companiesGateway.AddCompany(company, dBcontext);
                {
                    return Json(new { error = false, message = "Saved Successfully." }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { error = true, message = "Operation Unsuccessful. Try again." }, JsonRequestBehavior.AllowGet);
            }
        }


        //Function for Companies Page - Showing data on Company List Table in view *
        [HttpPost]
        public ActionResult ShowCompanies() 
        {

            //if (activeStatus < -1 && activeStatus > 1)
            //{
            //    return Json(new { error = true, message = "ERROR! Invalid Request Detected" }, JsonRequestBehavior.AllowGet);
            //}

            using (QCCircleProjectDBcontext dBcontext = new QCCircleProjectDBcontext())
            {
                CompaniesGateway companiesGateway = new CompaniesGateway();

                var data = companiesGateway.GetCompanies(dBcontext);
                if (data == null)
                {
                    return Json(new { error = true, message = "Data Not Found." }, JsonRequestBehavior.AllowGet);
                }
                return Json(new { error = false, data }, JsonRequestBehavior.AllowGet);

            }
        }


        //Function for Companies Page - Edit Company by Edit Button Icon in Action on Company List Table *
        [HttpPost]
        public ActionResult EditCompany([Bind(Include = "Id,CompanyShortName,CompanyName,CompanyActiveStatus")] Company company)
        {
            if (!ModelState.IsValid)
            {
                return Json(new { error = true, message = "Please Input all the information properly." }, JsonRequestBehavior.AllowGet);
            }

            if (company.Id <= 0)
            {
                return Json(new { error = true, message = "ERROR! Invalid Request Detected." }, JsonRequestBehavior.AllowGet);
            }

            using (QCCircleProjectDBcontext dBcontext = new QCCircleProjectDBcontext())
            {
                CompaniesGateway companiesGateway = new CompaniesGateway();

                int rowAffected = companiesGateway.EditCompany(company, dBcontext);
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

        //Function for Companies Page - Delete Company by Delete Button Icon in Action on Company List Table *
        public ActionResult DeleteCompany(int? Id)
        {
            if (Id == null || Id <= 0)
            {
                return Json(new { error = true, message = "Error! Invalid Request detected." }, JsonRequestBehavior.AllowGet);
            }

            using (QCCircleProjectDBcontext dBcontext = new QCCircleProjectDBcontext())
            {
                CompaniesGateway companiesGateway = new CompaniesGateway();

                int rowAffected = companiesGateway.DeleteCompany(Convert.ToInt32(Id), dBcontext);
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

        //For Employee Information page - with user session - to get the data of company, floor and location *

        [HttpPost]
        public ActionResult ShowCompaniesForDropDown()
        {

            using (QCCircleProjectDBcontext dBcontext = new QCCircleProjectDBcontext())
            {
                CompaniesGateway companiesGateway = new CompaniesGateway();
                var data = companiesGateway.GetCompanyLocationFloorsForDropdownByArr(MySession.Current.CompaniesId, MySession.Current.LocationsId, MySession.Current.FloorsId,dBcontext);
                if (data == null)
                {
                    return Json(new { error = true, message = "Data Not Found." }, JsonRequestBehavior.AllowGet);
                }
                return Json(new { error = false, data }, JsonRequestBehavior.AllowGet);

            }
        }

        [HttpPost]
        public ActionResult ShowCompaniesForDropDownLocation()
        {

            using (QCCircleProjectDBcontext dBcontext = new QCCircleProjectDBcontext())
            {
                CompaniesGateway companiesGateway = new CompaniesGateway();
                var data = companiesGateway.GetCompanyLocationFloorsForDropdownByArrLocation(dBcontext);
                if (data == null)
                {
                    return Json(new { error = true, message = "Data Not Found." }, JsonRequestBehavior.AllowGet);
                }
                return Json(new { error = false, data }, JsonRequestBehavior.AllowGet);

            }
        }
    }
}


