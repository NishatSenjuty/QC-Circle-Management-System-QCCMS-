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
    public class EmployeeInformationsController : Controller
    {
        [Route("a/employees")]
        public ActionResult Index()
        {
            if (MySession.Current.UserNo <= 0 || MySession.Current.UserRoleId <= 0)
            {
                return Redirect("~/admin/sign_in");
            }
            if (!MySession.Current.NavList.Contains("employees"))
            {
                return Json(new { error = true, message = "Invalid request detected! You are not authorized to access." }, JsonRequestBehavior.AllowGet);
            }
            return View("~/WorkStations/Views/EmployeeInformations/Index.cshtml");
        }

        
        [HttpPost]
        public ActionResult AddEmployeeInformation([Bind(Include = "EmployeeId, Name, CompanyId, LocationId, SectionId, DepartmentId, DesignationId," +
            " ContactNo, JDStr, Grade, Gender, Religion, Email, " +
            "Remarks, ActiveStatus, int page")] EmployeeInformation employeeInformation)
        {
            if (!ModelState.IsValid)
            {
                return Json(new { error = true, message = "Please Input all the information properly." }, JsonRequestBehavior.AllowGet);
            }

            employeeInformation.JD = DateParse.StringToDateTime(employeeInformation.JDStr);


            using (QCCircleProjectDBcontext dBcontext = new QCCircleProjectDBcontext())
            {
                EmployeeInformationsGateway employeeInformationsGateway = new EmployeeInformationsGateway();

                int rowAffected = employeeInformationsGateway.AddEmployeeInformation(employeeInformation, dBcontext);

                if (rowAffected == 1)
                {
                    return Json(new { error = false, message = "Saved Successfully." }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { error = true, message = "Operation Unsuccessful. Try again." }, JsonRequestBehavior.AllowGet);
            }
        }

        [Route("EmployeeInformations/ShowEmpInfo")]
        [HttpPost]
        public ActionResult ShowEmpInfo(int CompanyId,
                                        int LocationId,
                                        int DepartmentId,
                                        int DesignationId,
                                        string EmployeeId,
                                        string Name,
                                        int ActiveStatus,
                                        int page,
                                        int limit)
        {
            using (QCCircleProjectDBcontext dBcontext = new QCCircleProjectDBcontext())
            {
                EmployeeInformationsGateway employeeInformationsGateway = new EmployeeInformationsGateway();

                var data = employeeInformationsGateway.GetEmpInfo(CompanyId, LocationId, DepartmentId,
                                                                  DesignationId, EmployeeId, Name,
                                                                  ActiveStatus, page, limit, dBcontext);
                if (data == null)
                {
                    return Json(new { error = true, message = "Data Not Found." }, JsonRequestBehavior.AllowGet);
                }

                int tableRecords = employeeInformationsGateway.GetEmpInfoTotalRecords(CompanyId, LocationId,
                                                DepartmentId, DesignationId, EmployeeId, Name,
                                                ActiveStatus, dBcontext);

                var result = new JsonResult
                {
                    Data = new { error = false, data, tableRecords },
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                    MaxJsonLength = int.MaxValue   
                };
                return result;
            }
        }

        [HttpPost]
        public ActionResult GetLocationsByCompany(int companyId)
        {
            using (QCCircleProjectDBcontext dBcontext = new QCCircleProjectDBcontext())
            {
                EmployeeInformationsGateway gateway = new EmployeeInformationsGateway();
                var data = gateway.GetLocationsByCompany(companyId, dBcontext);

                if (data == null)
                    return Json(new { error = true, message = "Failed to load locations." }, JsonRequestBehavior.AllowGet);

                return Json(new { error = false, data }, JsonRequestBehavior.AllowGet);
            }
        }


        public ActionResult DeleteEmployee(int? Id)
        {
            if (Id == null || Id <= 0)
            {
                return Json(new { error = true, message = "Error! Invalid Request detected." }, JsonRequestBehavior.AllowGet);
            }

            using (QCCircleProjectDBcontext dBcontext = new QCCircleProjectDBcontext())
            {
                EmployeeInformationsGateway employeeInformationsGateway = new EmployeeInformationsGateway();

                int rowAffected = employeeInformationsGateway.DeleteEmployee(Convert.ToInt32(Id), dBcontext);

                if (rowAffected > 0)
                {
                    return Json(new { error = false, message = "Deleted Successfully." }, JsonRequestBehavior.AllowGet);
                }
                if (rowAffected == -4)
                {
                    return Json(new { error = false, message = "This employee has team or project history, so the record was kept and marked Inactive." }, JsonRequestBehavior.AllowGet);
                }
                else if (rowAffected == -3)
                {
                    return Json(new { error = true, message = "ERROR! Invalid Request Detected. Deletation Unsuccessful." }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { error = true, message = "Oops!! Deletation Failed. Please try again later." }, JsonRequestBehavior.AllowGet);

            }

        }

        [HttpPost]
        public ActionResult EditEmpInfo([Bind(Include = "Id, EmployeeId, Name, CompanyId, LocationId, SectionId, DepartmentId, DesignationId," +
            " ContactNo, JDStr, Grade, Gender, Religion, Email, " +
            "Remarks, ActiveStatus, int page")] EmployeeInformation employeeInformation)
        {
            if (!ModelState.IsValid)
            {
                return Json(new { error = true, message = "Please Input all the information properly." }, JsonRequestBehavior.AllowGet);
            }

            employeeInformation.JD = DateParse.StringToDateTime(employeeInformation.JDStr);

            using (QCCircleProjectDBcontext dBcontext = new QCCircleProjectDBcontext())
            {
                EmployeeInformationsGateway employeeInformationsGateway = new EmployeeInformationsGateway();

                int rowAffected = employeeInformationsGateway.EditEmpInfo(employeeInformation, dBcontext);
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
        public ActionResult FilterEmployee(string employeeId,
                                          string name,
                                          string company,
                                          string department,
                                          string designation
        )
        {



            using (QCCircleProjectDBcontext dBcontext = new QCCircleProjectDBcontext())
            {
                EmployeeInformationsGateway employeegateway = new EmployeeInformationsGateway();

                var data = employeegateway.FilterEmployees(employeeId, name, company, department, designation, dBcontext);


                if (data == null)
                {
                    return Json(new { error = true, message = "Data Not Found." }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { error = false, data }, JsonRequestBehavior.AllowGet);

            }
        }



        [HttpPost]
        public ActionResult ShowCompaniesAccordingToUserPermission()
        {

            using (QCCircleProjectDBcontext dBcontext = new QCCircleProjectDBcontext())
            {
                EmployeeInformationsGateway employeegateway = new EmployeeInformationsGateway();
                var data = employeegateway.ShowCompaniesAccordingToUserPermission(dBcontext);

                return Json(RequstStatus.ReturnForData(RequestStatusType.Data, data), JsonRequestBehavior.AllowGet);
            }
        }
    }
}