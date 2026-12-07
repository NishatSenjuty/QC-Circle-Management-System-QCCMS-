using QCCircleProject.Context;
using QCCircleProject.Gateway;
using QCCircleProject.Models;
using QCCircleProject.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.UI;
using System.Xml.Linq;

namespace QCCircleProject.WorkStations.Controllers
{
    public class CompititionController : Controller
    {
        [Route("a/compititions")]


        //Function For EmployeeInformations Page - Session  *
        public ActionResult Index()
        {
            if (MySession.Current.UserNo <= 0 || MySession.Current.UserRoleId <= 0)
            {
                return Redirect("~/admin/sign_in");
            }
            if (!MySession.Current.NavList.Contains("compititions")) // means short name in the menulist db table
            {
                return Json(new { error = true, message = "Invalid request detected! You are not authorized to access." }, JsonRequestBehavior.AllowGet);
            }
            return View("~/WorkStations/Views/Compititions/Index.cshtml");
        }



        [HttpPost]
        public ActionResult AddCompitition([Bind(Include = "OrganizerId, Information," +
            "Remarks,CompitionActiveStatus, CompititionDetailses")] CompititionsMaster compititionsMaster)

        {
            using (QCCircleProjectDBcontext dBcontext = new QCCircleProjectDBcontext())
            {

                compititionsMaster.InsertedBy = MySession.Current.UserNo;


                using (var dbTransaction = dBcontext.Database.BeginTransaction())
                {
                    try
                    {
                        CompititionGateway compititionGateway = new CompititionGateway();


                        List<CompititionDetails> orderQuantities = compititionsMaster.CompititionDetailses ?? new List<CompititionDetails>();
                        compititionsMaster.CompititionDetailses = null;

                        compititionsMaster.Id = compititionGateway.AddCompitition(compititionsMaster, dBcontext);
                        if (compititionsMaster.Id <= 0)
                        {
                            throw new Exception("Saving failed.");
                        }



                        foreach (CompititionDetails orderQuantity in orderQuantities)
                        {
                            orderQuantity.InsertedBy = MySession.Current.UserNo;
                            orderQuantity.CompititionMasterId = compititionsMaster.Id;

                            int rowAffected = compititionGateway.AddCompititionDet(orderQuantity, dBcontext);
                            if (rowAffected <= 0)
                            {
                                throw new Exception("Saving failed.");
                            }
                        }
                        dBcontext.SaveChanges();
                        dbTransaction.Commit();
                        return Json(new { error = false, message = "Saved successfully." }, JsonRequestBehavior.AllowGet);
                    }
                    catch (Exception ex)
                    {
                        dbTransaction.Rollback();
                        return Json(new { error = true, message = "Oops! Saving failed. Please try again later. " + ex.Message }, JsonRequestBehavior.AllowGet);

                    }
                }
            }
        }


        [HttpPost]
        public ActionResult ShowCompitition(int OrganizerId,
                                        int CompitionActiveStatus,
                                          int limit)
        {

            using (QCCircleProjectDBcontext dBcontext = new QCCircleProjectDBcontext())
            {
                CompititionGateway compititionGateway = new CompititionGateway();

                var data = compititionGateway.ShowCompitition(OrganizerId, CompitionActiveStatus, limit, dBcontext);

                if (data == null)
                {
                    return Json(new { error = true, message = "Data Not Found." }, JsonRequestBehavior.AllowGet);
                }
                return Json(new { error = false, data }, JsonRequestBehavior.AllowGet);

            }
        }


        public ActionResult DeleteCompitition(int? Id)
        {
            if (Id == null || Id <= 0)
            {
                return Json(new { error = true, message = "Error! Invalid Request detected." }, JsonRequestBehavior.AllowGet);
            }

            using (QCCircleProjectDBcontext dBcontext = new QCCircleProjectDBcontext())
            {
                CompititionGateway compititionGateway = new CompititionGateway();

                int rowAffected = compititionGateway.DeleteCompitition(Convert.ToInt32(Id), dBcontext);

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
        public ActionResult EditCompitition([Bind(Include = "Id, OrganizerId,Information,Remarks," +
    "CompitionActiveStatus, CompititionDetailses")] CompititionsMaster compititionsMaster)
        {
            using (QCCircleProjectDBcontext dBcontext = new QCCircleProjectDBcontext())
            {
                compititionsMaster.UpdatedBy = MySession.Current.UserNo;
                compititionsMaster.UpdatedDateTime = DateTime.Now;

                using (var dbTransaction = dBcontext.Database.BeginTransaction())
                {
                    try
                    {
                        CompititionGateway compititionGateway = new CompititionGateway();

                        List<CompititionDetails> orderQuantities = compititionsMaster.CompititionDetailses ?? new List<CompititionDetails>();
                        compititionsMaster.CompititionDetailses = null;

                        int rowAffected1 = compititionGateway.UpdateRequisition(compititionsMaster, dBcontext);
                        if (rowAffected1 < 1)
                        {
                            throw new Exception("Updatation failed.");
                        }

                        var details = dBcontext.CompititionDetailses.Where(x => x.CompititionMasterId == compititionsMaster.Id).ToList();
                        if (details.Count > 0)
                        {
                            dBcontext.CompititionDetailses.RemoveRange(details);
                            dBcontext.SaveChanges();
                        }

                        foreach (CompititionDetails orderQuantity in orderQuantities)
                        {
                            orderQuantity.InsertedBy = MySession.Current.UserNo;
                            orderQuantity.CompititionMasterId = compititionsMaster.Id;

                            int rowAffected = compititionGateway.AddCompititionDet(orderQuantity, dBcontext);
                            if (rowAffected <= 0)
                            {
                                throw new Exception("Saving failed.");
                            }
                        }

                        dBcontext.SaveChanges();
                        dbTransaction.Commit();
                        return Json(new { error = false, message = "Updated successfully." }, JsonRequestBehavior.AllowGet);
                    }
                    catch (Exception ex)
                    {
                        dbTransaction.Rollback();
                        return Json(new { error = true, message = "Oops! Saving failed. Please try again later. " + ex.Message }, JsonRequestBehavior.AllowGet);
                    }
                }
            }
        }



        [HttpPost]
        public ActionResult GetTeamOnCompanyDropdown()
        {
            using (QCCircleProjectDBcontext dBcontext = new QCCircleProjectDBcontext())
            {

                var Company = dBcontext.Companies
                    .Where(c => c.CompanyActiveStatus == QCCircleProject.Utilities.ActiveStatus.Active)
                .Select(co => new
                {
                    co.Id,
                    co.CompanyName,
                    co.CompanyShortName,
                    TeamInfo = dBcontext.TeamMasters
                   .Where(locc => locc.CompanyId == co.Id)
                    .Select(locc => new
                    {

                        locc.Id,
                        locc.TeamName,
                    }).ToList(),
                }).ToList();

                return Json(new { error = false, Company }, JsonRequestBehavior.AllowGet);

            }
        }
    }
}