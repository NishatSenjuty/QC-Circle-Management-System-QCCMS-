using QCCircleProject.Context;
using QCCircleProject.Gateway;
using QCCircleProject.Models;
using QCCircleProject.Utilities;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QCCircleProject.WorkStations.Controllers
{
    public class TeamController : Controller
    {
        [Route("a/teams")]
        public ActionResult Index()
        {
            if (MySession.Current.UserNo <= 0 || MySession.Current.UserRoleId <= 0)
            {
                return Redirect("~/admin/sign_in");
            }
            if (!MySession.Current.NavList.Contains("teams")) // means short name in the menulist db table
            {
                return Json(new { error = true, message = "Invalid request detected! You are not authorized to access." }, JsonRequestBehavior.AllowGet);
            }
            return View("~/WorkStations/Views/TeamInfo/Index.cshtml");
        }


        [HttpPost]
        public ActionResult ShowTeamForEmployee(
                            int CompanyId,
                            int LocationId,
                            int DepartmentId,
                            int DesignationId,
                            string EmployeeId,
                            string Name
                            )
        {
            using (QCCircleProjectDBcontext dBcontext = new QCCircleProjectDBcontext())
            {
                TeamGateway teamGateway = new TeamGateway();

                var data = teamGateway.ShowTeamForEmployee(
                                                 CompanyId,
                                                 LocationId,
                                                 DepartmentId,
                                                 DesignationId,
                                                 EmployeeId,
                                                 Name,
                                                 dBcontext);

                if (data == null)
                {
                    return Json(new { error = true, message = "Data Not Found." }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { error = false, data }, JsonRequestBehavior.AllowGet);
            }
        }


        [HttpPost]
        public ActionResult ShowTeamForDropDown()
        {

            using (QCCircleProjectDBcontext dBcontext = new QCCircleProjectDBcontext())
            {
                TeamGateway teamGateway = new TeamGateway();

                var data = teamGateway.ShowTeamForDropDown(dBcontext);
                if (data == null)
                {
                    return Json(new { error = true, message = "Data Not Found." }, JsonRequestBehavior.AllowGet);
                }
                return Json(new { error = false, data }, JsonRequestBehavior.AllowGet);

            }
        }




        [HttpPost]
        public ActionResult AddTeam([Bind(Include = "CompanyId, LocationId, TeamName, TeamActiveStatus, Remarks, TeamDetailses")] TeamMaster teamMaster)

        {
            using (QCCircleProjectDBcontext dBcontext = new QCCircleProjectDBcontext())
            {
                if (teamMaster.CompanyId <= 0 || teamMaster.LocationId <= 0)
                {
                    return Json(new { error = true, message = "Please select Company and Location." }, JsonRequestBehavior.AllowGet);
                }

                if (string.IsNullOrWhiteSpace(teamMaster.TeamName))
                    {
                        return Json(new { error = true, message = "Team Name is required." }, JsonRequestBehavior.AllowGet);
                    }
                teamMaster.TeamName = teamMaster.TeamName.Trim();

                if (teamMaster.TeamDetailses == null || teamMaster.TeamDetailses.Count == 0 ||
                    teamMaster.TeamDetailses.Any(d => string.IsNullOrWhiteSpace(d.EmployeeId)))
                {
                    return Json(new { error = true, message = "Please add at least one team member." }, JsonRequestBehavior.AllowGet);
                }
                if (teamMaster.TeamDetailses.GroupBy(d => d.EmployeeId).Any(g => g.Count() > 1))
                {
                    return Json(new { error = true, message = "Duplicate employee found in the team." }, JsonRequestBehavior.AllowGet);
                }

                teamMaster.InsertedBy = MySession.Current.UserNo;
                int currentYear = DateTime.Now.Year;

                bool isTeamNameDuplicate = dBcontext.TeamMasters
                    .Any(t => t.CompanyId == teamMaster.CompanyId &&
                      t.TeamName == teamMaster.TeamName &&
                      t.InsertedDateTime.Year == currentYear &&
                      t.TeamActiveStatus == ActiveStatus.Active);

                if (isTeamNameDuplicate)
                {
                    return Json(new { error = true, message = "A team with the same name already exists for this company in the current year." }, JsonRequestBehavior.AllowGet);
                }


                using (var dbTransaction = dBcontext.Database.BeginTransaction())
                {
                    try
                    {
                        TeamGateway teamGateway = new TeamGateway();

                        List<TeamDetails> orderQuantities = teamMaster.TeamDetailses;

                        teamMaster.TeamDetailses = null;

                        teamMaster.Id = teamGateway.AddTeamMaster(teamMaster, dBcontext);
                        if (teamMaster.Id <= 0)
                        {
                            throw new Exception("Information saving failed.");
                        }

                        foreach (TeamDetails orderQuantity in orderQuantities)
                        {
                            orderQuantity.InsertedBy = MySession.Current.UserNo;
                            orderQuantity.TeamMasterId = teamMaster.Id;

                            int autoId = dBcontext.EmplyeeInformations
                            .Where(e => e.EmployeeId == orderQuantity.EmployeeId)
                            .Select(e => e.Id)
                            .FirstOrDefault();
                            if (autoId == 0)
                            {
                                return Json(new { error = true, message = "Invalid Employee ID." }, JsonRequestBehavior.AllowGet);
                            }
                            orderQuantity.EmpUserId = autoId;

                            int CompanyId = dBcontext.EmplyeeInformations
                                .Where(e => e.EmployeeId == orderQuantity.EmployeeId)
                                .Select(e => e.CompanyId)
                                .FirstOrDefault();

                            if (CompanyId != teamMaster.CompanyId)
                            {
                                return Json(new { error = true, message = "Employees from different company can not be added." }, JsonRequestBehavior.AllowGet);
                            }


                            int rowAffected = teamGateway.AddteamDetEntry(orderQuantity, dBcontext);
                            if (rowAffected <= 0)
                            {
                                throw new Exception("Information saving failed.");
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
        public ActionResult ShowTeam(int CompanyId,
                                int LocationId,
                                int TeamId,
                                int TeamActiveStatus,
                                  string EmployeeId)
        {

            using (QCCircleProjectDBcontext dBcontext = new QCCircleProjectDBcontext())
            {
                TeamGateway teamGateway = new TeamGateway();

                var data = teamGateway.ShowTeam(CompanyId, LocationId, TeamId, TeamActiveStatus, EmployeeId, dBcontext);

                if (data == null)
                {
                    return Json(new { error = true, message = "Data Not Found." }, JsonRequestBehavior.AllowGet);
                }
                return Json(new { error = false, data }, JsonRequestBehavior.AllowGet);

            }
        }


        [HttpPost]
        public ActionResult UpdateTeam([Bind(Include = "Id, CompanyId, LocationId, TeamName, TeamActiveStatus, Remarks, TeamDetailses")]  TeamMaster teamMaster)
        {
            using (QCCircleProjectDBcontext dbContext = new QCCircleProjectDBcontext())
            {
                if (teamMaster.CompanyId <= 0 || teamMaster.LocationId <= 0)
                {
                    return Json(new { error = true, message = "Please select Company and Location." }, JsonRequestBehavior.AllowGet);
                }

                if (string.IsNullOrWhiteSpace(teamMaster.TeamName))
                {
                    return Json(new { error = true, message = "Team Name is required." }, JsonRequestBehavior.AllowGet);
                }
                teamMaster.TeamName = teamMaster.TeamName.Trim();

                if (teamMaster.TeamDetailses == null || teamMaster.TeamDetailses.Count == 0 ||
    teamMaster.TeamDetailses.Any(d => string.IsNullOrWhiteSpace(d.EmployeeId)))
                {
                    return Json(new { error = true, message = "Please add at least one team member." }, JsonRequestBehavior.AllowGet);
                }
                if (teamMaster.TeamDetailses.GroupBy(d => d.EmployeeId).Any(g => g.Count() > 1))
                {
                    return Json(new { error = true, message = "Duplicate employee found in the team." }, JsonRequestBehavior.AllowGet);
                }

                teamMaster.UpdatedBy = MySession.Current.UserNo;
                int currentYear = DateTime.Now.Year;

                bool isTeamNameDuplicate = dbContext.TeamMasters
                    .Any(t => t.CompanyId == teamMaster.CompanyId &&
                      t.Id != teamMaster.Id &&
                      t.TeamName == teamMaster.TeamName &&
                      t.InsertedDateTime.Year == currentYear &&
                      t.TeamActiveStatus == ActiveStatus.Active);

                if (isTeamNameDuplicate)
                {
                    return Json(new { error = true, message = "A team with the same name already exists for this company in the current year." }, JsonRequestBehavior.AllowGet);
                }

                using (var dbTransaction = dbContext.Database.BeginTransaction())
                {
                    try
                    {
                        TeamGateway teamGateway = new TeamGateway();

                        List<TeamDetails> incoming = teamMaster.TeamDetailses ?? new List<TeamDetails>();
                        teamMaster.TeamDetailses = null;

                        foreach (TeamDetails d in incoming)
                        {
                            var emp = dbContext.EmplyeeInformations
                                .Where(e => e.EmployeeId == d.EmployeeId)
                                .Select(e => new { e.Id, e.CompanyId })
                                .FirstOrDefault();

                            if (emp == null)
                                return Json(new { error = true, message = "Invalid Employee ID." }, JsonRequestBehavior.AllowGet);
                            if (emp.CompanyId != teamMaster.CompanyId)
                                return Json(new { error = true, message = "Employees from different company can not be added." }, JsonRequestBehavior.AllowGet);

                            d.EmpUserId = emp.Id;
                        }

                        var oldMembers = dbContext.TeamDetailses
                            .Where(x => x.TeamMasterId == teamMaster.Id)
                            .Select(x => new { x.EmpUserId, x.TeamEmpActiveStatus })
                            .ToList();

                        bool membersChanged =
                            oldMembers.Count != incoming.Count ||
                            incoming.Any(n => !oldMembers.Any(o => o.EmpUserId == n.EmpUserId && o.TeamEmpActiveStatus == n.TeamEmpActiveStatus));

                        string message;

                        if (!membersChanged)
                        {
                            if (teamGateway.UpdateTeamMaster(teamMaster, dbContext) < 0)
                                throw new Exception("Information updating failed.");
                            message = "Updated successfully.";
                        }
                        else
                        {
                            var oldTeam = dbContext.TeamMasters.Single(t => t.Id == teamMaster.Id);
                            //oldTeam.TeamActiveStatus = ActiveStatus.Inactive;
                            //oldTeam.UpdatedBy = MySession.Current.UserNo;
                            //oldTeam.UpdatedDateTime = DateTime.Now;



                            var newTeam = new TeamMaster
                            {
                                CompanyId = teamMaster.CompanyId,
                                LocationId = teamMaster.LocationId,
                                TeamName = teamMaster.TeamName,
                                TeamActiveStatus = teamMaster.TeamActiveStatus,
                                Remarks = teamMaster.Remarks,
                                InsertedBy = MySession.Current.UserNo
                            };

                            newTeam.Id = teamGateway.AddTeamMaster(newTeam, dbContext);   
                            if (newTeam.Id <= 0)
                                throw new Exception("Information saving failed.");

                            foreach (TeamDetails d in incoming)
                            {
                                d.TeamMasterId = newTeam.Id;
                                d.InsertedBy = MySession.Current.UserNo;
                                if (teamGateway.AddteamDetEntry(d, dbContext) <= 0)
                                    throw new Exception("Information saving failed.");
                            }
                            message = "Team members changed, so it was saved as a new team.";
                        }

                        dbTransaction.Commit();
                        return Json(new { error = false, message }, JsonRequestBehavior.AllowGet);

                    }
                    catch (Exception ex)
                    {
                        dbTransaction.Rollback();
                        return Json(new { error = true, message = "Oops! Saving Failed. Please try again later. " + ex.Message }, JsonRequestBehavior.AllowGet);

                    }
                }
            }
        }

        [HttpPost]
        public ActionResult DeleteTeam(int? Id, string Reason)
        {
            if (Id == null || Id <= 0)
            {
                return Json(new { error = true, message = "Error! Invalid Request detected." }, JsonRequestBehavior.AllowGet);
            }
                if (string.IsNullOrWhiteSpace(Reason))
                   {
                       return Json(new { error = true, message = "Please provide a reason for deletion." }, JsonRequestBehavior.AllowGet);
                   }

            using (QCCircleProjectDBcontext dBcontext = new QCCircleProjectDBcontext())
            {
                TeamGateway teamGateway = new TeamGateway();

                int rowAffected = teamGateway.DeleteTeam(Convert.ToInt32(Id), Reason.Trim(), MySession.Current.UserNo, dBcontext);

                if (rowAffected > 0)
                {
                    return Json(new { error = false, message = "Deleted Successfully." }, JsonRequestBehavior.AllowGet);
                }
                else if (rowAffected == -3)
                {
                    return Json(new { error = true, message = "ERROR! Invalid Request Detected. Deletation Unsuccessful." }, JsonRequestBehavior.AllowGet);
                }
                else if (rowAffected == -4)
                    {
                        return Json(new { error = true, message = "A project is already allocated with the team. Deletion is not allowed." }, JsonRequestBehavior.AllowGet);
                    }

                return Json(new { error = true, message = "Oops!! Deletation Failed. Please try again later." }, JsonRequestBehavior.AllowGet);

            }

        }
    }
}