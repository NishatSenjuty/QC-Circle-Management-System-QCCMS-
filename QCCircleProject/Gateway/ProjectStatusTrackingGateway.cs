using QCCircleProject.Context;
using QCCircleProject.Models;
using QCCircleProject.Utilities;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Security.Cryptography;
using System.Web;

namespace QCCircleProject.Gateway
{
    public class ProjectStatusTrackingGateway
    {

        public int AddProjectTracking(ProjectStatusTracking projectStatusTracking, QCCircleProjectDBcontext dBcontext)
        {
            try
            {
                dBcontext.ProjectStatusTracking.Add(projectStatusTracking);
                dBcontext.SaveChanges();

                return projectStatusTracking.Id;
            }
            catch
            {

                return -2;

            }
        }


        public int AddProjectTrackingFile(FileAttach_ProjectStatusTracking fileAttach_ProjectStatus, QCCircleProjectDBcontext dBcontext)
        {
            try
            {
                dBcontext.FileAttach_ProjectStatusTrackings.Add(fileAttach_ProjectStatus);
                dBcontext.SaveChanges();
                
                return fileAttach_ProjectStatus.Id;
            }
            catch
            {

                return -2;

            }
        }

        public dynamic ShowProjectTracking(
                                int CompanyId,
                                int ProjectMasterId,
                                int ProjectActiveStatus,
                                int LocationId,
                                int TeamId,
                                QCCircleProjectDBcontext dBcontext)
        {
            try
            {
                var compititions = dBcontext.ProjectStatusTracking.OrderByDescending(lo => lo.Id)
                      .Where(x => x.CompanyId == CompanyId || CompanyId == -1)
                      .Where(x => x.ProjectMasterId == ProjectMasterId || ProjectMasterId == -1)
                      .Where(x => TeamId == -1 || x.TeamId == TeamId)
                     .Where(x => LocationId == -1 || (x.TeamMasters != null && x.TeamMasters.LocationId == LocationId))
                     .Where(x => x.ProjectActiveStatus != ActiveStatus.IsDelete)
                      .Where(x => x.ProjectMasters.ProjectActiveStatus != ActiveStatus.IsDelete)
                      .Where(x => ProjectActiveStatus == -1 || x.ProjectActiveStatus == (ActiveStatus)ProjectActiveStatus)
                 .Select(co => new
                 {
                     co.Id,
                     co.DataCollecting,
                     co.TargetSetting,
                     co.SOPformalization,
                     co.SOPactivation,
                     co.ProjectImprovmentAfter,
                     co.ProjectImprovmentBefore,
                     co.CompanyId,
                     co.Company.CompanyName,

                     LocationId = co.TeamMasters != null ? (int?)co.TeamMasters.LocationId : null,
                     LocationName = co.TeamMasters != null && co.TeamMasters.Location != null
    ? co.TeamMasters.Location.LocationName
    : null,

                     co.ProjectMasterId,
                     co.ProjectMasters.ProjectTitle,
                     co.TeamId,
                     TeamName = co.TeamMasters != null ? co.TeamMasters.TeamName : null,
                     co.Remarks,
                     co.ProjectActiveStatus,
                     co.StartDate,
                     co.EndDate,
                     co.SectionId,
                     co.Section.SectionName,
                     co.InsertedDateTime,
                     co.InsertedBy,
                     co.UpdatedDateTime,
                     co.UpdatedBy,

                     co.DevelopedSituation,
                     co.AuditVerifiedTangibleProfit,
                     co.AuditedOn,
                     co.TargetVsAchievement,
                     co.Achieved,

                     FileAttData = co.FileAttach_ProjectStatusTrackings
                            .Where(n => n.ProjectTrackingId == co.Id)
                            .Select(co1 => new
                            {
                                co1.Id,
                                co1.location,
                                co1.ProjectTrackingId,
                                co1.FileName

                            }).ToList(),

                 }).ToList();

                return compititions;
            }

            catch (Exception)
            {
                return null;
            }
        }



        public int DeleteProjectTracking(int Id, QCCircleProjectDBcontext dBcontext)
        {
            try
            {
                ProjectStatusTracking searched_pst = dBcontext.ProjectStatusTracking.SingleOrDefault(c => c.Id == Id);

                if (searched_pst == null)
                {
                    return -3;
                }

                searched_pst.ProjectActiveStatus = ActiveStatus.IsDelete;

                dBcontext.Entry(searched_pst).CurrentValues.SetValues(searched_pst);

                //dBcontext.ProjectStatusTracking.Remove(searched_pst);
                return dBcontext.SaveChanges();

            }
            catch (Exception)
            {
                return -2;
            }
        }


        public int UpdateProjectTracking(ProjectStatusTracking projectStatusTracking, QCCircleProjectDBcontext dBcontext)
        {
            try
            {
                ProjectStatusTracking searched_req = dBcontext.ProjectStatusTracking.SingleOrDefault(c => c.Id == projectStatusTracking.Id);

                if (searched_req == null)
                {
                    return -3;
                }

                //if (projectStatusTracking.location == null)
                //{
                //    projectStatusTracking.location = searched_req.location; 
                //}

                dBcontext.Entry(searched_req).CurrentValues.SetValues(projectStatusTracking);
                return dBcontext.SaveChanges();
            }

            catch (Exception)
            {
                return -2;
            }
        }


        public int DeleteProjectTrackingFile(int Id, QCCircleProjectDBcontext dBcontext)
        {
            try
            {
                FileAttach_ProjectStatusTracking searched_file = dBcontext.FileAttach_ProjectStatusTrackings.SingleOrDefault(c => c.Id == Id);

                if (searched_file == null)
                {
                    return -3;
                }

                //searched_file.ProjectActiveStatus = ActiveStatus.IsDelete;

                //dBcontext.Entry(searched_file).CurrentValues.SetValues(searched_file);

                dBcontext.FileAttach_ProjectStatusTrackings.Remove(searched_file);
                return dBcontext.SaveChanges();
            }
            catch (Exception)
            {
                return -2;
            }
        }

        public int AddOrUpdateProjectTracking(ProjectStatusTracking projectStatusTracking, QCCircleProjectDBcontext dbContext)
        {
            if (projectStatusTracking == null)
            {
                throw new ArgumentNullException(nameof(projectStatusTracking));
            }

            if (dbContext == null)
            {
                throw new ArgumentNullException(nameof(dbContext));
            }

            var existing = dbContext.ProjectStatusTracking.SingleOrDefault(p => p.Id == projectStatusTracking.Id);
            if (existing == null) return -3;
            
            existing.CompanyId = projectStatusTracking.CompanyId;
            existing.TeamId = projectStatusTracking.TeamId;
            existing.ProjectMasterId = projectStatusTracking.ProjectMasterId;
            existing.SectionId = projectStatusTracking.SectionId;
            existing.Remarks = projectStatusTracking.Remarks;
            existing.ProjectActiveStatus = projectStatusTracking.ProjectActiveStatus;
            existing.StartDate = projectStatusTracking.StartDate;
            existing.EndDate = projectStatusTracking.EndDate;
            existing.DataCollecting = projectStatusTracking.DataCollecting;
            existing.TargetSetting = projectStatusTracking.TargetSetting;
            existing.SOPformalization = projectStatusTracking.SOPformalization;
            existing.SOPactivation = projectStatusTracking.SOPactivation;
            existing.ProjectImprovmentBefore = projectStatusTracking.ProjectImprovmentBefore;
            existing.ProjectImprovmentAfter = projectStatusTracking.ProjectImprovmentAfter;
            existing.DevelopedSituation = projectStatusTracking.DevelopedSituation;
            existing.AuditVerifiedTangibleProfit = projectStatusTracking.AuditVerifiedTangibleProfit;
            existing.AuditedOn = projectStatusTracking.AuditedOn;
            existing.TargetVsAchievement = projectStatusTracking.TargetVsAchievement;
            existing.Achieved = projectStatusTracking.Achieved;
            existing.UpdatedBy = projectStatusTracking.UpdatedBy;
            existing.UpdatedDateTime = DateTime.Now;
            dbContext.SaveChanges();
            return existing.Id;
        }

        public int AddProjectTrackingFile1(FileAttach_ProjectStatusTracking fileAttachment, QCCircleProjectDBcontext dbContext)
        {
            if (fileAttachment == null)
            {
                throw new ArgumentNullException(nameof(fileAttachment));
            }

            if (dbContext == null) 
            {
                throw new ArgumentNullException(nameof(dbContext));
            }
            dbContext.FileAttach_ProjectStatusTrackings.Add(fileAttachment);

            dbContext.SaveChanges();

            return fileAttachment.Id;
        }
    }
}