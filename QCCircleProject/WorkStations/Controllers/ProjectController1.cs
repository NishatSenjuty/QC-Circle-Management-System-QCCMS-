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
    public class ProjectController1 : Controller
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

                if (projectMaster.CompanyId <= 0 || projectMaster.TeamId <= 0 || projectMaster.DepartmentId <= 0 ||
    string.IsNullOrWhiteSpace(projectMaster.ProjectTitle))
                {
                    return Json(new { error = true, message = "Company, Team, Department and Project Title are required." }, JsonRequestBehavior.AllowGet);
                }
                projectMaster.ProjectTitle = projectMaster.ProjectTitle.Trim();

                if (projectMaster.ProjectDetailses == null || projectMaster.ProjectDetailses.Count == 0 ||
                    projectMaster.ProjectDetailses.Any(d => string.IsNullOrWhiteSpace(d.EmployeeId)))
                {
                    return Json(new { error = true, message = "Please add at least one team member." }, JsonRequestBehavior.AllowGet);
                }
                if (projectMaster.ProjectDetailses.GroupBy(d => d.EmployeeId).Any(g => g.Count() > 1))
                {
                    return Json(new { error = true, message = "Duplicate employee found in the project." }, JsonRequestBehavior.AllowGet);
                }

                if (!dBcontext.TeamMasters.Any(t => t.Id == projectMaster.TeamId && t.CompanyId == projectMaster.CompanyId && t.TeamActiveStatus != ActiveStatus.IsDelete))
                {
                    return Json(new { error = true, message = "Selected team does not belong to the selected company." }, JsonRequestBehavior.AllowGet);
                }

                if (dBcontext.ProjectMaster.Any(p => p.Id != projectMaster.Id && p.ProjectTitle == projectMaster.ProjectTitle && p.ProjectActiveStatus != ActiveStatus.IsDelete))
                {
                    return Json(new { error = true, message = "A project with this name already exists." }, JsonRequestBehavior.AllowGet);
                }

                projectMaster.InsertedBy = MySession.Current.UserNo;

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


                        if (Request.Files.Count > 0)
                        {
                            Project_FilesAtt project_FilesAtt = new Project_FilesAtt();
                            project_FilesAtt.ProjectMasterId = projectMaster.Id;

                            try
                            {
                                if (projectMaster.Id <= 0)
                                {
                                    throw new Exception("Saving project status tracking failed.");
                                }

                                for (int i = 0; i < Request.Files.Count; i++)
                                {
                                    if (Request.Files.AllKeys[i] == "Files")
                                    {
                                        HttpPostedFileBase files = Request.Files[i];
                                        project_FilesAtt.FileName = "Files";
                                        project_FilesAtt.InsertedBy = MySession.Current.UserNo;
                                        project_FilesAtt.UpdatedBy = MySession.Current.UserNo;

                                        project_FilesAtt = SaveOrderFile(files, project_FilesAtt);

                                        if (project_FilesAtt == null || project_FilesAtt.ProjectMasterId <= 0)
                                        {
                                            throw new Exception("File saving failed.");
                                        }

                                        int rowAffected = projectGateway.AddProjectFile(project_FilesAtt, dBcontext);

                                        if (rowAffected <= 0)
                                        {
                                            throw new Exception("File information saving failed.");
                                        }
                                    }
                                }
                            }
                            catch (Exception ex)
                            {

                            }
                        }



                        foreach (ProjectDetails orderQuantity in orderQuantities)
                        {
                            orderQuantity.InsertedBy = MySession.Current.UserNo;
                            orderQuantity.ProjectMasterId = projectMaster.Id;

                            int autoId = dBcontext.EmplyeeInformations
                            .Where(e => e.EmployeeId == orderQuantity.EmployeeId)
                            .Select(e => e.Id)
                            .FirstOrDefault();
                            if (autoId == 0)
                            {
                                return Json(new { error = true, message = "Invalid Employee ID." }, JsonRequestBehavior.AllowGet);
                            }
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
                        return Json(new { error = true, message = "Oops! Saving failed. Please try again later. " + ex.Message }, JsonRequestBehavior.AllowGet);

                    }
                }
            }
        }


        public Project_FilesAtt SaveOrderFile(HttpPostedFileBase file, Project_FilesAtt project_FilesAtt)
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

                            if (Request.Files.Count > 0)
                            {
                                HandleFileAttachments(Request.Files, projectMaster.Id, MySession.Current.UserNo, dBcontext);
                            }

                            var details = dBcontext.ProjectDetailses.Where(x => x.ProjectMasterId == projectMaster.Id).ToList();
                            dBcontext.ProjectDetailses.RemoveRange(details); //details delete
                            int rowAffected2 = dBcontext.SaveChanges();
                            if (rowAffected2 < 1)
                            {
                                throw new Exception("Information updating failed.");
                            }

                            foreach (ProjectDetails orderQuantity in orderQuantities)
                            {
                                int autoId = dBcontext.EmplyeeInformations
                                    .Where(e => e.EmployeeId == orderQuantity.EmployeeId)
                                    .Select(e => e.Id)
                                    .FirstOrDefault();

                                if (autoId == 0)
                                {
                                    return Json(new { error = true, message = "Invalid Employee ID." }, JsonRequestBehavior.AllowGet);
                                }
                                orderQuantity.EmpUserId = autoId;
                                orderQuantity.InsertedBy = MySession.Current.UserNo;
                                orderQuantity.UpdatedBy = MySession.Current.UserNo;
                                orderQuantity.ProjectMasterId = projectMaster.Id;

                                int rowAffected = projectGateway.AddProjectDetEntry(orderQuantity, dBcontext);
                                if (rowAffected <= 0)
                                {
                                    throw new Exception("Order Quantity information saving failed.");
                                }
                            }

                            dBcontext.SaveChanges();

                            dbTransaction.Commit();

                            return Json(new { error = false, message = "Saved Successfully." }, JsonRequestBehavior.AllowGet);
                        }
                        catch (Exception ex)
                        {
                            dbTransaction.Rollback();
                            return Json(new { error = true, message = "Oops! Project tracking is not saved. " + ex.Message }, JsonRequestBehavior.AllowGet);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { error = true, message = "An unexpected error occurred. " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }


        private void HandleFileAttachments(HttpFileCollectionBase files, int ProjectMasterId, int userNo, QCCircleProjectDBcontext dBcontext)
        {

            if (Request.Files.Count == 0)
            {
                Project_FilesAtt project_FilesAtt = new Project_FilesAtt();
                dBcontext.Entry(project_FilesAtt).Property("location").IsModified = false;

            }

            if (Request.Files.Count > 0)
            {
                for (int i = 0; i < files.Count; i++)
                {
                    if (files.AllKeys[i] == "Files")
                    {
                        HttpPostedFileBase file = files[i];

                        Project_FilesAtt fileAttachment = new Project_FilesAtt
                        {
                            ProjectMasterId = ProjectMasterId,
                            FileName = "Files",
                            InsertedBy = userNo,
                            UpdatedBy = userNo
                        };

                        try
                        {
                            fileAttachment = SaveOrderFile(file, fileAttachment);

                            if (fileAttachment == null || fileAttachment.ProjectMasterId <= 0)
                            {
                                throw new Exception("File saving failed.");
                            }

                            ProjectGateway projectGateway = new ProjectGateway();
                            int rowAffected = projectGateway.AddProjectMFile1(fileAttachment, dBcontext);

                            if (rowAffected <= 0)
                            {
                                throw new Exception("File information saving failed.");
                            }
                        }
                        catch (Exception ex)
                        {
                        }
                    }
                }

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