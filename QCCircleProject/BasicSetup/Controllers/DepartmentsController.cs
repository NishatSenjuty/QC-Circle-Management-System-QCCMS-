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
    public class DepartmentsController  : Controller
    {
        [Route("a/departments")]

        //Function For Departments Page - Session 
        public ActionResult Index()
        {
            if (MySession.Current.UserNo <= 0 || MySession.Current.UserRoleId <= 0)
            {
                return Redirect("~/admin/sign_in");
            }
            if (!MySession.Current.NavList.Contains("departments")) // means short name in the menulist db table
            {
                return Json(new { error = true, message = "Invalid request detected! You are not authorized to access." }, JsonRequestBehavior.AllowGet);
            }
            return View("~/BasicSetup/Views/Departments/Index.cshtml");
        }

        // Function For Departments Page - Saving New Department in database *
        [HttpPost]
        public ActionResult AddDepartment([Bind(Include = "Name,ActiveStatus")] Department department)  
        {
            if (!ModelState.IsValid)
            {
                return Json(new { error = true, message = "Please Input all the information properly." }, JsonRequestBehavior.AllowGet);
            }


            using (QCCircleProjectDBcontext dBcontext = new QCCircleProjectDBcontext())
            {
                DepartmentsGateway departmentsGateway = new DepartmentsGateway();

                int rowAffected = departmentsGateway.AddDepartment(department, dBcontext);
                if (rowAffected == 1)
                {
                    return Json(new { error = false, message = "Saved Successfully." }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { error = true, message = "Operation Unsuccessful. Try again." }, JsonRequestBehavior.AllowGet);
            }
        }

        //Function for Departments Page - Showing data on Department List Table in view *
        [HttpPost]
        public ActionResult ShowDepartments()
        {

            using (QCCircleProjectDBcontext dBcontext = new QCCircleProjectDBcontext())
            {
                DepartmentsGateway departmentsGateway = new DepartmentsGateway();

                var data = departmentsGateway.ShowDepartments(dBcontext);
                if (data == null)
                {
                    return Json(new { error = true, message = "Data Not Found." }, JsonRequestBehavior.AllowGet);
                }
                return Json(new { error = false, data }, JsonRequestBehavior.AllowGet);

            }
        }


        //Function for Departments Page - Delete Department by Delete Button Icon in Action on Department List Table *
        public ActionResult DeleteDepartment(int? Id)
        {
            if (Id == null || Id <= 0)
            {
                return Json(new { error = true, message = "Error! Invalid Request detected." }, JsonRequestBehavior.AllowGet);
            }

            using (QCCircleProjectDBcontext dBcontext = new QCCircleProjectDBcontext())
            {
                DepartmentsGateway departmentsGateway = new DepartmentsGateway();

                int rowAffected = departmentsGateway.DeleteDepartment(Convert.ToInt32(Id), dBcontext);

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

        //Function for Departments Page - Edit Department by Edit Button Icon in Action on Department List Table *
        [HttpPost]
        public ActionResult EditDepartment([Bind(Include = "Id,Name,ActiveStatus")] Department department) //,CompanyId
        {
            if (!ModelState.IsValid)
            {
                return Json(new { error = true, message = "Please Input all the information properly." }, JsonRequestBehavior.AllowGet);
            }

            using (QCCircleProjectDBcontext dBcontext = new QCCircleProjectDBcontext())
            {
                DepartmentsGateway departmentsGateway = new DepartmentsGateway();

                int rowAffected = departmentsGateway.EditDepartment(department, dBcontext);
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

        //Function for EmployeeInformation Page - Showing list of Departments in DropDown  *
        [HttpPost]
        public ActionResult ShowDepartmentsForDropDownInEmpInfo()
        {

            using (QCCircleProjectDBcontext dBcontext = new QCCircleProjectDBcontext())
            {
                DepartmentsGateway departmentsGateway = new DepartmentsGateway();
                var data = departmentsGateway.ShowDepartmentsForDropDownInEmpInfo(dBcontext);
                if (data == null)
                {
                    return Json(new { error = true, message = "Data Not Found." }, JsonRequestBehavior.AllowGet);
                }
                return Json(new { error = false, data }, JsonRequestBehavior.AllowGet);

            }
        }


    }
}