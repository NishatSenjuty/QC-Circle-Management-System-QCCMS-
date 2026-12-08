using QCCircleProject.Context;
using QCCircleProject.Gateway;
using QCCircleProject.Models;
using QCCircleProject.Utilities;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QCCircleProject.WorkStations.Controllers
{
    public class ProjectController : Controller
    {
        // GET: Project

        [Route("a/projects")]

        public ActionResult Index()
        {
            if (MySession.Current.UserNo <= 0 || MySession.Current.UserRoleId <= 0)
            {
                return Redirect("~/admin/sign_in");
            }
            if (!MySession.Current.NavList.Contains("projects"))
            {
                return Json(new { error = true, message = "Invalid request detected! You are not authorized to access." }, JsonRequestBehavior.AllowGet);
            }
            return View("~/WorkStations/Views/Project/Index.cshtml");
        }


        [HttpPost]
        public ActionResult ShowProjectForDropDown()
        {

            using (QCCircleProjectDBcontext dBcontext = new QCCircleProjectDBcontext())
            {
                ProjectGateway projectGateway = new ProjectGateway();

                var data = projectGateway.ShowProjectForDropDown(dBcontext);
                if (data == null)
                {
                    return Json(new { error = true, message = "Data Not Found." }, JsonRequestBehavior.AllowGet);
                }
                return Json(new { error = false, data }, JsonRequestBehavior.AllowGet);

            }
        }



        [HttpPost]
        public ActionResult ShowTeamOnCompany(int CompanyId, int LocationId = -1)
        {

            using (QCCircleProjectDBcontext dBcontext = new QCCircleProjectDBcontext())
            {
                ProjectGateway projectGateway = new ProjectGateway();

                var data = projectGateway.ShowTeamOnCompany(CompanyId, dBcontext, LocationId);

                if (data == null)
                {
                    return Json(new { error = true, message = "Data Not Found." }, JsonRequestBehavior.AllowGet);
                }
                return Json(new { error = false, data }, JsonRequestBehavior.AllowGet);

            }
        }

        [HttpPost]
        public ActionResult ShowTeamWithEmployeeOnCompany(int CompanyId, int LocationId = -1)
        {

            using (QCCircleProjectDBcontext dBcontext = new QCCircleProjectDBcontext())
            {
                ProjectGateway projectGateway = new ProjectGateway();

                var data = projectGateway.ShowTeamWithEmployeeOnCompany(CompanyId, dBcontext, LocationId);

                if (data == null)
                {
                    return Json(new { error = true, message = "Data Not Found." }, JsonRequestBehavior.AllowGet);
                }
                return Json(new { error = false, data }, JsonRequestBehavior.AllowGet);

            }
        }

        [HttpPost]
        public ActionResult ShowProjectForDropDownOnTeam(int TeamId, int CompanyId = -1, int LocationId = -1)
        {

            using (QCCircleProjectDBcontext dBcontext = new QCCircleProjectDBcontext())
            {
                ProjectGateway projectGateway = new ProjectGateway();

                var data = projectGateway.ShowProjectForDropDownOnTeam(TeamId, dBcontext, CompanyId, LocationId);

                if (data == null)
                {
                    return Json(new { error = true, message = "Data Not Found." }, JsonRequestBehavior.AllowGet);
                }
                return Json(new { error = false, data }, JsonRequestBehavior.AllowGet);

            }
        }



        [HttpPost]
        public ActionResult AddProject([Bind(Include = "CompanyId, TeamId, ProjectTitle, " +
            " DepartmentId, StartDateStr, EndDateStr, ProjectActiveStatus, Remarks, ProjectDetailses")] ProjectMaster projectMaster)

        {
            using (QCCircleProjectDBcontext dBcontext = new QCCircleProjectDBcontext())
            {

                string problem = CheckProject(projectMaster, dBcontext);
                if (problem != null)
                {
                    return Json(new { error = true, message = problem }, JsonRequestBehavior.AllowGet);
                }

                projectMaster.InsertedBy = MySession.Current.UserNo;

                var savedFiles = new List<string>();

                using (var dbTransaction = dBcontext.Database.BeginTransaction())
                {
                    try
                    {

                        projectMaster.StartDate = DateParse.StringToDateTime(projectMaster.StartDateStr);
                        projectMaster.EndDate = DateParse.StringToDateTime(projectMaster.EndDateStr);


                        ProjectGateway projectGateway = new ProjectGateway();

                        List<ProjectDetails> orderQuantities = projectMaster.ProjectDetailses;

                        projectMaster.ProjectDetailses = null;

                        projectMaster.Id = projectGateway.AddProjectMaster(projectMaster, dBcontext);
                        if (projectMaster.Id <= 0)
                        {
                            throw new Exception("Information saving failed.");
                        }


                        SaveAttachments(projectMaster.Id, MySession.Current.UserNo, dBcontext, savedFiles);


                        foreach (ProjectDetails orderQuantity in orderQuantities)
                        {
                            orderQuantity.InsertedBy = MySession.Current.UserNo;
                            orderQuantity.ProjectMasterId = projectMaster.Id;

                            int autoId = dBcontext.EmplyeeInformations
                            .Where(e => e.EmployeeId == orderQuantity.EmployeeId)
                            .Select(e => e.Id)
                            .FirstOrDefault();
                            orderQuantity.EmpUserId = autoId;


                            int rowAffected = projectGateway.AddProjectDetEntry(orderQuantity, dBcontext);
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
                        DeleteSavedFiles(savedFiles);
                        return Json(new { error = true, message = "Oops! Saving failed. Please try again later. " + ex.Message }, JsonRequestBehavior.AllowGet);

                    }
                }
            }
        }


        // Rules shared by Add and Update. Returns null when the project is fine.
        private string CheckProject(ProjectMaster projectMaster, QCCircleProjectDBcontext dBcontext)
        {
            if (projectMaster.CompanyId <= 0 || projectMaster.TeamId <= 0 || projectMaster.DepartmentId <= 0 ||
                string.IsNullOrWhiteSpace(projectMaster.ProjectTitle))
            {
                return "Company, Team, Department and Project Title are required.";
            }
            projectMaster.ProjectTitle = projectMaster.ProjectTitle.Trim();

            if (projectMaster.ProjectDetailses == null || projectMaster.ProjectDetailses.Count == 0 ||
                projectMaster.ProjectDetailses.Any(d => string.IsNullOrWhiteSpace(d.EmployeeId)))
            {
                return "Please add at least one team member.";
            }
            if (projectMaster.ProjectDetailses.GroupBy(d => d.EmployeeId).Any(g => g.Count() > 1))
            {
                return "Duplicate employee found in the project.";
            }
            foreach (ProjectDetails detail in projectMaster.ProjectDetailses)
            {
                if (!dBcontext.EmplyeeInformations.Any(e => e.EmployeeId == detail.EmployeeId))
                {
                    return "Invalid Employee ID.";
                }
            }

            if (DateParse.IsEndBeforeStart(projectMaster.StartDateStr, projectMaster.EndDateStr))
            {
                return "End date cannot be before start date.";
            }

            // An old project may keep its team even if that team was deleted later.
            bool sameTeam = dBcontext.ProjectMaster.Any(p => p.Id == projectMaster.Id &&
                p.TeamId == projectMaster.TeamId && p.CompanyId == projectMaster.CompanyId);
            if (!sameTeam && !dBcontext.TeamMasters.Any(t => t.Id == projectMaster.TeamId &&
                t.CompanyId == projectMaster.CompanyId && t.TeamActiveStatus != ActiveStatus.IsDelete))
            {
                return "Selected team does not belong to the selected company.";
            }

            // Titles are unique in the database, so deleted projects count too.
            var otherStatus = dBcontext.ProjectMaster
                .Where(p => p.Id != projectMaster.Id && p.ProjectTitle == projectMaster.ProjectTitle)
                .Select(p => (ActiveStatus?)p.ProjectActiveStatus)
                .FirstOrDefault();
            if (otherStatus == ActiveStatus.IsDelete)
            {
                return "A deleted project already used this name. Please choose a different name.";
            }
            if (otherStatus != null)
            {
                return "A project with this name already exists.";
            }

            return null;
        }

        // Members are never deleted. Anyone taken off the project is kept and marked Inactive.
        private void SaveMembersKeepingHistory(int projectMasterId, List<ProjectDetails> posted, int userNo, QCCircleProjectDBcontext dBcontext)
        {
            ProjectGateway projectGateway = new ProjectGateway();
            var saved = dBcontext.ProjectDetailses.Where(x => x.ProjectMasterId == projectMasterId).ToList();
            var stillListed = new List<ProjectDetails>();

            foreach (ProjectDetails member in posted)
            {
                var ids = dBcontext.EmplyeeInformations
                    .Where(e => e.EmployeeId == member.EmployeeId)
                    .Select(e => e.Id)
                    .ToList();
                var row = saved.FirstOrDefault(x => ids.Contains(x.EmpUserId));

                if (row == null)
                {
                    member.EmpUserId = ids.First();
                    member.ProjectMasterId = projectMasterId;
                    member.InsertedBy = userNo;
                    member.UpdatedBy = userNo;
                    if (projectGateway.AddProjectDetEntry(member, dBcontext) <= 0)
                        throw new Exception("Member information saving failed.");
                }
                else
                {
                    row.TeamEmpActiveStatus = member.TeamEmpActiveStatus;
                    row.UpdatedBy = userNo;
                    row.UpdatedDateTime = DateTime.Now;
                    stillListed.Add(row);
                }
            }

            foreach (var row in saved.Where(x => !stillListed.Contains(x) && x.TeamEmpActiveStatus != ActiveStatus.Inactive))
            {
                row.TeamEmpActiveStatus = ActiveStatus.Inactive;
                row.UpdatedBy = userNo;
                row.UpdatedDateTime = DateTime.Now;
            }
        }

        // Saves every posted attachment. Throws if any of them fails, so the caller can roll back.
        private void SaveAttachments(int projectMasterId, int userNo, QCCircleProjectDBcontext dBcontext, List<string> savedFiles)
        {
            ProjectGateway projectGateway = new ProjectGateway();

            for (int i = 0; i < Request.Files.Count; i++)
            {
                if (Request.Files.AllKeys[i] != "Files")
                    continue;

                HttpPostedFileBase file = Request.Files[i];
                if (file == null || file.ContentLength <= 0)
                    throw new Exception("An attachment is empty.");

                Project_FilesAtt attachment = SaveOrderFile(file, new Project_FilesAtt
                {
                    ProjectMasterId = projectMasterId,
                    InsertedBy = userNo,
                    UpdatedBy = userNo
                });
                if (attachment == null)
                    throw new Exception("Attachment could not be saved: " + Path.GetFileName(file.FileName));

                savedFiles.Add(Server.MapPath(attachment.location));

                if (projectGateway.AddProjectFile(attachment, dBcontext) <= 0)
                    throw new Exception("Attachment could not be saved: " + Path.GetFileName(file.FileName));
            }
        }

        // Removes files written to disk when the database change was rolled back.
        private static void DeleteSavedFiles(List<string> paths)
        {
            foreach (string path in paths)
            {
                try { System.IO.File.Delete(path); }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
            }
        }

        private Project_FilesAtt SaveOrderFile(HttpPostedFileBase file, Project_FilesAtt project_FilesAtt)
        {
            try
            {
                BaseClassUtility baseClassUtility = new BaseClassUtility();

                project_FilesAtt.FileName = "File_" + baseClassUtility.RandomString(6) + Path.GetExtension(file.FileName);
                string directoryPath = Server.MapPath("/WorkStations/Assets/Files");
                if (!Directory.Exists(directoryPath))
                {
                    Directory.CreateDirectory(directoryPath);
                }
                string serverPath = Path.Combine(Server.MapPath("/WorkStations/Assets/Files"), project_FilesAtt.FileName);
                string location = "/WorkStations/Assets/Files/" + project_FilesAtt.FileName;
                project_FilesAtt.location = location;
                bool fileExist = System.IO.File.Exists(serverPath);
                if (fileExist)
                {
                    throw new Exception();
                }
                file.SaveAs(serverPath);

                return project_FilesAtt;

            }
            catch (Exception ex)
            {
                return null;
            }
        }



        [HttpPost]
        public ActionResult ShowProject(
                     int CompanyId,
                     string EmployeeId,
                     int ProjectId,
                     int TeamId,
                     int ProjectActiveStatus,
                     string StartDate,
                     string EndDate,
                     int LocationId = -1
                     )
        {
            using (QCCircleProjectDBcontext dBcontext = new QCCircleProjectDBcontext())
            {
                ProjectGateway projectGateway = new ProjectGateway();

                var data = projectGateway.ShowProject(
                                                 CompanyId,
                                                 EmployeeId,
                                                 ProjectId,
                                                 TeamId,
                                                 ProjectActiveStatus,
                                                 StartDate,
                                                 EndDate,
                                                 dBcontext,
                                                 LocationId);

                if (data == null)
                {
                    return Json(new { error = true, message = "Data Not Found." }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { error = false, data }, JsonRequestBehavior.AllowGet);

            }
        }


        //[HttpPost]
        //public ActionResult UpdateProject([Bind(Include = "Id, CompanyId, TeamId, ProjectTitle, " +
        //    "DepartmentId, StartDateStr, EndDateStr, ProjectActiveStatus, Remarks, ProjectDetailses")] ProjectMaster projectMaster)
        //{
        //    using (QCCircleProjectDBcontext dbContext = new QCCircleProjectDBcontext())
        //    {

        //        projectMaster.UpdatedBy = MySession.Current.UserNo;

        //        //bool isOtherTeamExists = dbContext.TeamMasters.Any(t => t.CompanyId == teamMaster.CompanyId && t.Id != teamMaster.Id);
        //        //if (isOtherTeamExists)
        //        //{
        //        //    return Json(new { error = true, message = "Another team already exists for the selected company. You cannot have more than one team for a company." }, JsonRequestBehavior.AllowGet);
        //        //}

        //        using (var dbTransaction = dbContext.Database.BeginTransaction())
        //        {
        //            try
        //            {
        //                projectMaster.StartDate = DateParse.StringToDateTime(projectMaster.StartDateStr);
        //                projectMaster.EndDate = DateParse.StringToDateTime(projectMaster.EndDateStr);


        //                ProjectGateway projectGateway = new ProjectGateway();

        //                if (Request.Files.Count > 0)
        //                {

        //                    for (int i = 0; i < Request.Files.Count; i++)
        //                    {
        //                        if (Request.Files.AllKeys[i] == "Files")
        //                        {
        //                            HttpPostedFileBase file = Request.Files[i];

        //                          //  string _filename = SaveOrderFile(file, "Files");

        //                          //  projectMaster.location = _filename;

        //                        }
        //                    }
        //                }

        //                List<ProjectDetails> orderQuantities = projectMaster.ProjectDetailses;
        //                projectMaster.ProjectDetailses = null;

        //                int rowAffected1 = projectGateway.UpdateProjectMaster(projectMaster, dbContext);
        //                if (rowAffected1 < 1)
        //                {
        //                    throw new Exception("Information updating failed.");
        //                }
        //                var details = dbContext.ProjectDetailses.Where(x => x.ProjectMasterId == projectMaster.Id).ToList();
        //                dbContext.ProjectDetailses.RemoveRange(details); //details delete
        //                int rowAffected2 = dbContext.SaveChanges();
        //                if (rowAffected2 < 1)
        //                {
        //                    throw new Exception("Information updating failed.");
        //                }

        //                foreach (ProjectDetails orderQuantity in orderQuantities)
        //                {
        //                    int autoId = dbContext.EmplyeeInformations
        //                        .Where(e => e.EmployeeId == orderQuantity.EmployeeId)
        //                        .Select(e => e.Id)
        //                        .FirstOrDefault();

        //                    if (autoId == 0)
        //                    {
        //                        return Json(new { error = true, message = "Invalid Employee ID." }, JsonRequestBehavior.AllowGet);
        //                    }
        //                    orderQuantity.EmpUserId = autoId;
        //                    orderQuantity.InsertedBy = MySession.Current.UserNo;
        //                    orderQuantity.UpdatedBy = MySession.Current.UserNo;
        //                    orderQuantity.ProjectMasterId = projectMaster.Id;

        //                    int rowAffected = projectGateway.AddProjectDetEntry(orderQuantity, dbContext);
        //                    if (rowAffected <= 0)
        //                    {
        //                        throw new Exception("Order Quantity information saving failed.");
        //                    }
        //                }

        //                dbContext.SaveChanges();
        //                dbTransaction.Commit();
        //                return Json(new { error = false, message = "Updated successfully." }, JsonRequestBehavior.AllowGet);

        //            }
        //            catch (Exception ex)
        //            {
        //                dbTransaction.Rollback();
        //                return Json(new { error = true, message = "Oops! Saving Failed. Please try again later. " + ex.Message }, JsonRequestBehavior.AllowGet);

        //            }
        //        }
        //    }
        //}


        [HttpPost]
        public ActionResult UpdateProject([Bind(Include = "Id, CompanyId, TeamId, ProjectTitle, " +
           "DepartmentId, StartDateStr, EndDateStr, ProjectActiveStatus, Remarks, ProjectDetailses")] ProjectMaster projectMaster)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return Json(new { error = true, message = "Please input all the information properly." }, JsonRequestBehavior.AllowGet);
                }

                using (QCCircleProjectDBcontext dBcontext = new QCCircleProjectDBcontext())
                {
                    string problem = CheckProject(projectMaster, dBcontext);
                    if (problem != null)
                    {
                        return Json(new { error = true, message = problem }, JsonRequestBehavior.AllowGet);
                    }

                    var savedFiles = new List<string>();

                    using (var dbTransaction = dBcontext.Database.BeginTransaction())
                    {
                        try
                        {
                            projectMaster.UpdatedBy = MySession.Current.UserNo;


                            projectMaster.StartDate = DateParse.StringToDateTime(projectMaster.StartDateStr);
                            projectMaster.EndDate = DateParse.StringToDateTime(projectMaster.EndDateStr);


                            ProjectGateway projectGateway = new ProjectGateway();

                            List<ProjectDetails> orderQuantities = projectMaster.ProjectDetailses;
                            projectMaster.ProjectDetailses = null;

                            int rowAffected1 = projectGateway.UpdateProjectMaster(projectMaster, dBcontext);
                            if (rowAffected1 < 1)
                            {
                                throw new Exception("Information updating failed.");
                            }

                            SaveAttachments(projectMaster.Id, MySession.Current.UserNo, dBcontext, savedFiles);

                            SaveMembersKeepingHistory(projectMaster.Id, orderQuantities, MySession.Current.UserNo, dBcontext);

                            dBcontext.SaveChanges();

                            dbTransaction.Commit();

                            return Json(new { error = false, message = "Saved Successfully." }, JsonRequestBehavior.AllowGet);
                        }
                        catch (Exception ex)
                        {
                            dbTransaction.Rollback();
                            DeleteSavedFiles(savedFiles);
                            return Json(new { error = true, message = "Oops! Project is not saved. " + ex.Message }, JsonRequestBehavior.AllowGet);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { error = true, message = "An unexpected error occurred. " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }


        public ActionResult DeleteProject(int? Id)
        {
            if (Id == null || Id <= 0)
            {
                return Json(new { error = true, message = "Error! Invalid Request detected." }, JsonRequestBehavior.AllowGet);
            }

            using (QCCircleProjectDBcontext dBcontext = new QCCircleProjectDBcontext())
            {
                ProjectGateway projectGateway = new ProjectGateway();

                int rowAffected = projectGateway.DeleteProject(Convert.ToInt32(Id), dBcontext);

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




        public ActionResult DeleteProjectFile(int? Id)
        {
            if (Id == null || Id <= 0)
            {
                return Json(new { error = true, message = "Error! Invalid Request detected." }, JsonRequestBehavior.AllowGet);
            }

            using (QCCircleProjectDBcontext dBcontext = new QCCircleProjectDBcontext())
            {
                ProjectGateway projectGateway = new ProjectGateway();

                int rowAffected = projectGateway.DeleteProjectFile(Convert.ToInt32(Id), dBcontext);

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
    }
}