using QCCircleProject.Context;
using QCCircleProject.Gateway;
using QCCircleProject.Models;
using QCCircleProject.Utilities;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QCCircleProject.WorkStations.Controllers
{
    public class ProjectTrackingController : Controller
    {
        // GET: ProjectTracking

        [Route("a/projectTracking")]

        public ActionResult Index()
        {
            if (MySession.Current.UserNo <= 0 || MySession.Current.UserRoleId <= 0)
            {
                return Redirect("~/admin/sign_in");
            }
            if (!MySession.Current.NavList.Contains("projectTracking")) 
            {
                return Json(new { error = true, message = "Invalid request detected! You are not authorized to access." }, JsonRequestBehavior.AllowGet);
            }
            return View("~/WorkStations/Views/ProjectStatusTracking/Index.cshtml");
        }




        [HttpPost]
        public ActionResult AddProjectTracking([Bind(Include = "CompanyId, TeamId, ProjectMasterId, SectionId, Remarks," +
            "ProjectActiveStatus, StartDateStr, EndDateStr, DataCollecting, TargetSetting, SOPformalization, SOPactivation, " +
            "ProjectImprovmentBefore, ProjectImprovmentAfter, DevelopedSituation, " +
            "AuditVerifiedTangibleProfit, AuditedOnStr, TargetVsAchievement, Achieved")] ProjectStatusTracking projectStatusTracking)
        {
            if (!ModelState.IsValid)
            {
                return Json(new { error = true, message = "Please input all the information properly." }, JsonRequestBehavior.AllowGet);
            }

            using (QCCircleProjectDBcontext dBcontext = new QCCircleProjectDBcontext())
            {

                if (projectStatusTracking.ProjectMasterId <= 0)
                    return Json(new { error = true, message = "Please select a Project." }, JsonRequestBehavior.AllowGet);
                if (projectStatusTracking.SectionId <= 0)
                    return Json(new { error = true, message = "Please select a Section." }, JsonRequestBehavior.AllowGet);
                if (projectStatusTracking.ProjectActiveStatus != ActiveStatus.Active &&
                    projectStatusTracking.ProjectActiveStatus != ActiveStatus.Inactive)
                    return Json(new { error = true, message = "Please select Active Status." }, JsonRequestBehavior.AllowGet);
                if (DateParse.IsEndBeforeStart(projectStatusTracking.StartDateStr, projectStatusTracking.EndDateStr))
                    return Json(new { error = true, message = "End date cannot be before start date." }, JsonRequestBehavior.AllowGet);

                var proj = dBcontext.ProjectMaster
                    .Where(p => p.Id == projectStatusTracking.ProjectMasterId && p.ProjectActiveStatus != ActiveStatus.IsDelete)
                    .Select(p => new { p.CompanyId, p.TeamId })
                    .FirstOrDefault();
                if (proj == null)
                    return Json(new { error = true, message = "Selected project was not found." }, JsonRequestBehavior.AllowGet);

                projectStatusTracking.CompanyId = proj.CompanyId;
                projectStatusTracking.TeamId = proj.TeamId;

                using (var dbTransaction = dBcontext.Database.BeginTransaction())
                {
                    try
                    {
                        projectStatusTracking.StartDate = string.IsNullOrWhiteSpace(projectStatusTracking.StartDateStr)
                            ? (DateTime?)null
                            : DateParse.StringToDateTime(projectStatusTracking.StartDateStr);

                        projectStatusTracking.EndDate = string.IsNullOrWhiteSpace(projectStatusTracking.EndDateStr)
                            ? (DateTime?)null
                            : DateParse.StringToDateTime(projectStatusTracking.EndDateStr);

                        projectStatusTracking.AuditedOn = string.IsNullOrWhiteSpace(projectStatusTracking.AuditedOnStr)
                            ? (DateTime?)null
                            : DateParse.StringToDateTime(projectStatusTracking.AuditedOnStr);

                        ProjectStatusTrackingGateway projectStatusTrackingGateway = new ProjectStatusTrackingGateway();

                        projectStatusTracking.Id = projectStatusTrackingGateway.AddProjectTracking(projectStatusTracking, dBcontext);

                        if (projectStatusTracking.Id <= 0)
                        {
                            throw new Exception("Saving failed.");
                        }

                        if (Request.Files.Count > 0)
                        {
                            try
                            {
                                if (projectStatusTracking.Id <= 0)
                                {
                                    throw new Exception("Saving project status tracking failed.");
                                }

                                for (int i = 0; i < Request.Files.Count; i++)
                                {
                                    if (Request.Files.AllKeys[i] == "Files")
                                    {
                                        HttpPostedFileBase files = Request.Files[i];

                                        if (files == null || files.ContentLength <= 0)
                                        {
                                            continue;
                                        }

                                        FileAttach_ProjectStatusTracking fileAttach_ProjectStatusTracking = new FileAttach_ProjectStatusTracking
                                        {
                                            ProjectTrackingId = projectStatusTracking.Id,
                                            FileName = "Files",
                                            InsertedBy = MySession.Current.UserNo,
                                            UpdatedBy = MySession.Current.UserNo
                                        };

                                        fileAttach_ProjectStatusTracking = SaveOrderFile(files, fileAttach_ProjectStatusTracking);

                                        if (fileAttach_ProjectStatusTracking == null || fileAttach_ProjectStatusTracking.ProjectTrackingId <= 0)
                                        {
                                            throw new Exception("File saving failed.");
                                        }

                                        int newFileId = projectStatusTrackingGateway.AddProjectTrackingFile(fileAttach_ProjectStatusTracking, dBcontext);

                                        if (newFileId <= 0)
                                        {
                                            throw new Exception("File information saving failed.");
                                        }
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                dbTransaction.Rollback();
                                return Json(new { error = true, message = "File upload failed. " + ex.Message }, JsonRequestBehavior.AllowGet);
                            }
                        }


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


        [HttpPost]
        public ActionResult UpdateProjectTracking([Bind(Include = "Id, CompanyId, TeamId, ProjectMasterId, SectionId, Remarks," +
        "ProjectActiveStatus, StartDateStr, EndDateStr, DataCollecting, TargetSetting, SOPformalization, SOPactivation, " +
        "ProjectImprovmentBefore, ProjectImprovmentAfter, DevelopedSituation, " +
        "AuditVerifiedTangibleProfit, AuditedOnStr, TargetVsAchievement, Achieved")] ProjectStatusTracking projectStatusTracking)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return Json(new { error = true, message = "Please input all the information properly." }, JsonRequestBehavior.AllowGet);
                }

                using (QCCircleProjectDBcontext dBcontext = new QCCircleProjectDBcontext())
                {
                    if (projectStatusTracking.CompanyId <= 0)
                        return Json(new { error = true, message = "Please select a Company." }, JsonRequestBehavior.AllowGet);
                    if (projectStatusTracking.TeamId <= 0)
                        return Json(new { error = true, message = "Please select a Team." }, JsonRequestBehavior.AllowGet);
                    if (projectStatusTracking.ProjectMasterId <= 0)
                        return Json(new { error = true, message = "Please select a Project." }, JsonRequestBehavior.AllowGet);
                    if (projectStatusTracking.SectionId <= 0)
                        return Json(new { error = true, message = "Please select a Section." }, JsonRequestBehavior.AllowGet);
                    if (DateParse.IsEndBeforeStart(projectStatusTracking.StartDateStr, projectStatusTracking.EndDateStr))
                        return Json(new { error = true, message = "End date cannot be before start date." }, JsonRequestBehavior.AllowGet);


                    var proj = dBcontext.ProjectMaster
                        .Where(p => p.Id == projectStatusTracking.ProjectMasterId && p.ProjectActiveStatus != ActiveStatus.IsDelete)
                        .Select(p => new { p.CompanyId, p.TeamId })
                        .FirstOrDefault();
                    if (proj == null)
                        return Json(new { error = true, message = "Selected project was not found." }, JsonRequestBehavior.AllowGet);

                    projectStatusTracking.CompanyId = proj.CompanyId;
                    projectStatusTracking.TeamId = proj.TeamId;

                    using (var dbTransaction = dBcontext.Database.BeginTransaction())
                    {
                        try
                        {
                            projectStatusTracking.StartDate = string.IsNullOrWhiteSpace(projectStatusTracking.StartDateStr)
                                ? (DateTime?)null
                                : DateParse.StringToDateTime(projectStatusTracking.StartDateStr);

                            projectStatusTracking.EndDate = string.IsNullOrWhiteSpace(projectStatusTracking.EndDateStr)
                                ? (DateTime?)null
                                : DateParse.StringToDateTime(projectStatusTracking.EndDateStr);

                            projectStatusTracking.AuditedOn = string.IsNullOrWhiteSpace(projectStatusTracking.AuditedOnStr)
                                ? (DateTime?)null
                                : DateParse.StringToDateTime(projectStatusTracking.AuditedOnStr);

                            ProjectStatusTrackingGateway projectStatusTrackingGateway = new ProjectStatusTrackingGateway();
                            projectStatusTracking.UpdatedBy = MySession.Current.UserNo;

                            int result = projectStatusTrackingGateway.AddOrUpdateProjectTracking(projectStatusTracking, dBcontext);

                            if (result == -3)
                            {
                                throw new Exception("Record not found. It may have been deleted.");
                            }
                            if (result <= 0)
                            {
                                throw new Exception("Information updating failed.");
                            }

                            projectStatusTracking.Id = result;

                            if (Request.Files.Count > 0)
                            {
                                HandleFileAttachments(Request.Files, projectStatusTracking.Id, MySession.Current.UserNo, dBcontext);
                            }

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


        private void HandleFileAttachments(
    HttpFileCollectionBase files,
    int projectTrackingId,
    int userNo,
    QCCircleProjectDBcontext dbContext)
        {
            var gateway = new ProjectStatusTrackingGateway();

            for (int i = 0; i < files.Count; i++)
            {
                if (files.AllKeys[i] != "Files")
                    continue;

                HttpPostedFileBase file = files[i];

                if (file == null || file.ContentLength <= 0)
                    continue;

                var attachment = new FileAttach_ProjectStatusTracking
                {
                    ProjectTrackingId = projectTrackingId,
                    InsertedBy = userNo,
                    UpdatedBy = userNo
                };

                attachment = SaveOrderFile(file, attachment);

                int result = gateway.AddProjectTrackingFile1(
                    attachment, dbContext);

                if (result <= 0)
                    throw new Exception(
                        "Database failed to save attachment: " + file.FileName);
            }
        }


        public FileAttach_ProjectStatusTracking SaveOrderFile(
            HttpPostedFileBase file,
            FileAttach_ProjectStatusTracking attachment)
        {
            if (file == null || file.ContentLength <= 0)
                throw new Exception("The uploaded file is empty.");

            string directoryPath =
                Server.MapPath("~/WorkStations/Assets/Files");

            Directory.CreateDirectory(directoryPath);

            string fileName;

            do
            {
                fileName = Guid.NewGuid().ToString("N")
                         + Path.GetExtension(Path.GetFileName(file.FileName));
            }
            while (System.IO.File.Exists(
                Path.Combine(directoryPath, fileName)));

            string serverPath = Path.Combine(directoryPath, fileName);

            attachment.FileName = fileName;
            attachment.location = "/WorkStations/Assets/Files/" + fileName;

            file.SaveAs(serverPath);

            return attachment;
        }



        [HttpPost]
        public ActionResult ShowProjectTracking(
            int CompanyId = -1,
            int ProjectMasterId = -1,
            int ProjectActiveStatus = -1,
            int LocationId = -1,
            int TeamId = -1)
        {
            using (QCCircleProjectDBcontext dBcontext = new QCCircleProjectDBcontext())
            {
                ProjectStatusTrackingGateway projectStatusTrackingGateway = new ProjectStatusTrackingGateway();
                var data = projectStatusTrackingGateway.ShowProjectTracking(CompanyId, ProjectMasterId, ProjectActiveStatus, LocationId, TeamId, dBcontext);
                if (data == null)
                {
                    return Json(new { error = true, message = "Data Not Found." }, JsonRequestBehavior.AllowGet);
                }
                return Json(new { error = false, data }, JsonRequestBehavior.AllowGet);
            }
        }


        public ActionResult DeleteProjectTracking(int? Id)
        {
            if (Id == null || Id <= 0)
            {
                return Json(new { error = true, message = "Error! Invalid Request detected." }, JsonRequestBehavior.AllowGet);
            }

            using (QCCircleProjectDBcontext dBcontext = new QCCircleProjectDBcontext())
            {
                ProjectStatusTrackingGateway projectStatusTrackingGateway = new ProjectStatusTrackingGateway();

                int rowAffected = projectStatusTrackingGateway.DeleteProjectTracking(Convert.ToInt32(Id), dBcontext);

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


        public ActionResult DeleteProjectTrackingFile(int? Id)
        {
            if (Id == null || Id <= 0)
            {
                return Json(new { error = true, message = "Error! Invalid Request detected." }, JsonRequestBehavior.AllowGet);
            }

            using (QCCircleProjectDBcontext dBcontext = new QCCircleProjectDBcontext())
            {
                ProjectStatusTrackingGateway projectStatusTrackingGateway = new ProjectStatusTrackingGateway();

                int rowAffected = projectStatusTrackingGateway.DeleteProjectTrackingFile(Convert.ToInt32(Id), dBcontext);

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
