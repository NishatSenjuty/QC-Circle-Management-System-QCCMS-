using QCCircleProject.Context;
using QCCircleProject.Models;
using QCCircleProject.Utilities;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace QCCircleProject.Gateway
{
    public class ProjectGateway
    {
        public dynamic ShowProjectForDropDown(QCCircleProjectDBcontext dBcontext)
        {
            try
            {

                var team = dBcontext.ProjectMaster
                                .Where(c => c.ProjectActiveStatus == Utilities.ActiveStatus.Active)
                                .Select(co => new
                                {
                                    co.Id,
                                    co.ProjectTitle
                                })
                                .ToArray();

                return team;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public int AddProjectFile(Project_FilesAtt project_FilesAtt, QCCircleProjectDBcontext dBcontext)
        {
            try
            {
                dBcontext.Project_FilesAtts.Add(project_FilesAtt);
                dBcontext.SaveChanges();

                return project_FilesAtt.Id;
            }
            catch
            {

                return -2;

            }
        }


        public int AddProjectMFile1(Project_FilesAtt fileAttachment, QCCircleProjectDBcontext dbContext)
        {
            if (fileAttachment == null)
            {
                throw new ArgumentNullException(nameof(fileAttachment));
            }

            if (dbContext == null)
            {
                throw new ArgumentNullException(nameof(dbContext));
            }
            dbContext.Project_FilesAtts.Add(fileAttachment);

            dbContext.SaveChanges();

            return fileAttachment.Id;
        }



        public dynamic ShowTeamOnCompany(int CompanyId,
                                  QCCircleProjectDBcontext dBcontext, int LocationId = -1)
        {
            try
            {
                var compititions = dBcontext.TeamMasters.OrderByDescending(lo => lo.Id)
                      .Where(x => x.CompanyId == CompanyId || CompanyId == -1)
                      .Where(x => LocationId == -1 || x.LocationId == LocationId)
                      .Where(x => x.TeamActiveStatus != ActiveStatus.IsDelete)
                 .Select(co => new
                 {
                     TeamId = co.Id,
                     co.TeamName,
                 }).ToList();

                return compititions;
            }

            catch (Exception)
            {
                return null;
            }
        }


        public dynamic ShowTeamWithEmployeeOnCompany(int CompanyId,
                                                 QCCircleProjectDBcontext dBcontext, int LocationId = -1)
        {
            try
            {
                var compititions = dBcontext.TeamMasters.OrderByDescending(lo => lo.Id)
                      .Where(x => x.CompanyId == CompanyId || CompanyId == -1)
                      .Where(x => LocationId == -1 || x.LocationId == LocationId)
                      .Where(x => x.TeamActiveStatus != ActiveStatus.IsDelete)
                 .Select(co => new
                 {
                     TeamId = co.Id,
                     co.TeamName,

                     orderdetails = co.TeamDetailses
                            .Where(n => n.TeamMasterId == co.Id)
                                       .Select(det => new
                                       {
                                           det.Id,
                                           det.EmpUserId,
                                           det.TeamEmpActiveStatus,

                            totissue = dBcontext.EmplyeeInformations
                            .Where(n => n.Id == det.EmpUserId)
                            .Select(co1 => new
                            {
                                co1.Id,
                                co1.EmployeeId,
                                co1.Name,
                                co1.CompanyId,
                                co1.Company.CompanyName,
                                co1.DesignationId,
                                co1.Designation.DesignationName,
                                co1.DepartmentId,
                                DepartmentName = co1.Department.Name,
                                co1.Section.SectionName,
                                co1.ContactNo,
                                co1.Gender,
                                co1.Email,
                                co1.ActiveStatus

                            }).ToList(),

                                       })
                 }).ToList();

                return compititions;
            }

            catch (Exception)
            {
                return null;
            }
        }


        //public dynamic ShowTeamWithEmployeeOnCompany(int companyId, QCCircleProjectDBcontext dBcontext)
        //{
        //    try
        //    {
        //        var teamsWithEmployees = dBcontext.TeamMasters
        //            .OrderByDescending(team => team.Id)
        //            .Where(team => (team.CompanyId == companyId || companyId == -1) && team.TeamActiveStatus != ActiveStatus.IsDelete)
        //            .Select(team => new
        //            {
        //                TeamId = team.Id,
        //                team.TeamName,
        //                OrderDetails = team.TeamDetailses
        //                    .Where(detail => detail.TeamMasterId == team.Id)
        //                    .Select(detail => new
        //                    {
        //                        detail.Id,
        //                        detail.EmployeeId,
        //                        TotIssue = detail.EmployeeInformations
        //                            .Where(empInfo => empInfo.Id == detail.EmpUserId)
        //                            .Select(empInfo => new
        //                            {
        //                                empInfo.IssueQty,
        //                                empInfo.UnitId,
        //                                empInfo.NewNeedleGroupId,
        //                                empInfo.NewNeedleSizeId,
        //                                NeedleGroupName = empInfo.NeedleGroup.NeedleGroupName,
        //                                NeedleSize = empInfo.NeedleItem.Size,
        //                                UnitName = empInfo.Unit.UnitName,
        //                                empInfo.MCEntryMachineNo,
        //                                MachineNo = empInfo.MachineEntry.MachineNo,
        //                                empInfo.RequisitionDtlsId
        //                            })
        //                            .ToList()
        //                    })
        //            })
        //            .ToList();

        //        return teamsWithEmployees;
        //    }
        //    catch (Exception ex)
        //    {
        //        // Log the exception
        //        Console.WriteLine($"An error occurred: {ex.Message}");
        //        return null;
        //    }
        //}



        public dynamic ShowProjectForDropDownOnTeam(int TeamId,
                          QCCircleProjectDBcontext dBcontext, int CompanyId = -1, int LocationId = -1)
        {
            try
            {
                var compititions = dBcontext.ProjectMaster.OrderByDescending(lo => lo.Id)
                      .Where(x => x.TeamId == TeamId || TeamId == -1)
                            .Where(x => CompanyId == -1 || x.CompanyId == CompanyId)
      .Where(x => LocationId == -1 || x.TeamMasters.LocationId == LocationId)
                      .Where(x => x.ProjectActiveStatus != ActiveStatus.IsDelete)
                 .Select(co => new
                 {
                     ProjectId = co.Id,
                     co.ProjectTitle,
                     co.StartDate, 
                     co.EndDate,
                 }).ToList();

                return compititions;
            }

            catch (Exception)
            {
                return null;
            }
        }


        public int AddProjectMaster(ProjectMaster projectMaster, QCCircleProjectDBcontext dBcontext)
        { 
            try
            {
                dBcontext.ProjectMaster.Add(projectMaster);
                int rowAffect = dBcontext.SaveChanges();
                if (rowAffect > 0)
                {
                    return projectMaster.Id;
                }
                return -3;
            }
            catch (Exception)
            {

                return -2;

            }
        }



        public int AddProjectDetEntry(ProjectDetails projectDetails, QCCircleProjectDBcontext dBcontext)
        {
            try
            {
                dBcontext.ProjectDetailses.Add(projectDetails);
                return dBcontext.SaveChanges();
            }
            catch
            {

                return -2;

            }
        }


        //public dynamic ShowProject(
        //             int CompanyId,
        //             string EmployeeId,
        //             int ProjectId,
        //             int TeamId,
        //             int ProjectActiveStatus,
        //             string StartDate,
        //             string EndDate,
        //             QCCircleProjectDBcontext dBcontext)
        //{
        //    try
        //    {

        //        DateTime? fromDate = DateParse.StringToDateTime(StartDate);
        //        DateTime? toDate = DateParse.StringToDateTime(EndDate);


        //        var data = dBcontext.ProjectMaster.OrderByDescending(Mch => Mch.Id)
        //            .Where(Mch => Mch.CompanyId == CompanyId || CompanyId == -1)
        //            .Where(Mch => Mch.Id == ProjectId || ProjectId == -1)
        //            .Where(Mch => Mch.TeamId == TeamId || TeamId == -1)
        //            .Where(Mch => Mch.StartDate >= fromDate || StartDate == "")
        //            .Where(Mch => Mch.EndDate <= toDate || EndDate == "")
        //             //.Where(Mch => Mch.ProjectActiveStatus == ActiveStatus.IsActive)
        //             .Where(x => x.ProjectActiveStatus == (ActiveStatus)ProjectActiveStatus || ProjectActiveStatus == -1)
        //             .Where(x => x.ProjectActiveStatus == (ActiveStatus)ProjectActiveStatus || ProjectActiveStatus != ActiveStatus.IsDelete)


        //        .Select(lo => new
        //        {
        //            CompanyId = lo.Company.Id,
        //            lo.Company.CompanyName,
        //            lo.Company.CompanyActiveStatus,

        //            lo.Section,
        //            lo.SectionId,
        //            lo.Section.SectionName,

        //            lo.TeamId,
        //            lo.TeamMasters.TeamName,

        //            lo.Id,
        //            lo.ProjectActiveStatus,
        //            lo.StartDate, 
        //            lo.EndDate,
        //            lo.ProjectTitle,
        //            lo.InsertedBy,
        //            lo.InsertedDateTime,
        //            lo.UpdatedBy,
        //            lo.UpdatedDateTime,
        //            lo.Remarks,
        //            lo.location,

        //            totissue = dBcontext.ProjectDetailses
        //                    .Where(n => n.ProjectMasterId == lo.Id && (EmployeeId == "" || n.EmployeeInformations.EmployeeId == EmployeeId))
        //                    .Select(co1 => new
        //                    {
        //                        co1.Id,
        //                        co1.EmpUserId,
        //                        co1.EmployeeInformations.EmployeeId,
        //                        co1.EmployeeInformations.Name,
        //                        co1.EmployeeInformations.CompanyId,
        //                        co1.EmployeeInformations.Company.CompanyName,
        //                        co1.EmployeeInformations.DesignationId,
        //                        co1.EmployeeInformations.Designation.DesignationName,
        //                        co1.EmployeeInformations.DepartmentId,
        //                        co1.EmployeeInformations.Department,
        //                        DepartmentName = co1.EmployeeInformations.Department.Name,
        //                        co1.EmployeeInformations.Section,
        //                        co1.EmployeeInformations.Section.SectionName,
        //                        co1.EmployeeInformations.ContactNo,
        //                        co1.EmployeeInformations.Gender,
        //                        co1.EmployeeInformations.Email,
        //                        co1.TeamEmpActiveStatus
        //                    }).ToList(),
        //        }).ToList();

        //        return data;
        //    }

        //    catch (Exception)
        //    {
        //        return null;
        //    }
        //}


        //    public dynamic ShowProject(
        //int CompanyId,
        //string EmployeeId,
        //int ProjectId,
        //int TeamId,
        //int ProjectActiveStatus,
        //string StartDate,
        //string EndDate,
        //QCCircleProjectDBcontext dBcontext)
        //    {
        //        try
        //        {
        //            DateTime? fromDate = DateParse.StringToDateTime(StartDate);
        //            DateTime? toDate = DateParse.StringToDateTime(EndDate);

        //            var data = dBcontext.ProjectMaster
        //                .OrderByDescending(Mch => Mch.Id)
        //                .Where(Mch => (Mch.CompanyId == CompanyId || CompanyId == -1) &&
        //                              (Mch.Id == ProjectId || ProjectId == -1) &&
        //                              (Mch.TeamId == TeamId || TeamId == -1) &&
        //                              (Mch.StartDate >= fromDate || StartDate == "") &&
        //                              (Mch.EndDate <= toDate || EndDate == "") &&
        //                              (Mch.ProjectActiveStatus == (ActiveStatus)ProjectActiveStatus || ProjectActiveStatus == -1) &&
        //                              (Mch.ProjectActiveStatus != ActiveStatus.IsDelete))
        //                .Select(lo => new
        //                {
        //                    CompanyId = lo.Company.Id,
        //                    lo.Company.CompanyName,
        //                    lo.Company.CompanyActiveStatus,

        //                    lo.Section,
        //                    lo.SectionId,
        //                    lo.Section.SectionName,

        //                    lo.TeamId,
        //                    lo.TeamMasters.TeamName,

        //                    lo.Id,
        //                    lo.ProjectActiveStatus,
        //                    lo.StartDate,
        //                    lo.EndDate,
        //                    lo.ProjectTitle,
        //                    lo.InsertedBy,
        //                    lo.InsertedDateTime,
        //                    lo.UpdatedBy,
        //                    lo.UpdatedDateTime,
        //                    lo.Remarks,
        //                    lo.location,

        //                    totissue = dBcontext.ProjectDetailses
        //                        .Where(n => n.ProjectMasterId == lo.Id && (EmployeeId == "" || n.EmployeeInformations.EmployeeId == EmployeeId))
        //                        .Select(co1 => new
        //                        {
        //                            co1.Id,
        //                            co1.EmpUserId,
        //                            co1.EmployeeInformations.EmployeeId,
        //                            co1.EmployeeInformations.Name,
        //                            co1.EmployeeInformations.CompanyId,
        //                            co1.EmployeeInformations.Company.CompanyName,
        //                            co1.EmployeeInformations.DesignationId,
        //                            co1.EmployeeInformations.Designation.DesignationName,
        //                            co1.EmployeeInformations.DepartmentId,
        //                            co1.EmployeeInformations.Department,
        //                            DepartmentName = co1.EmployeeInformations.Department.Name,
        //                            co1.EmployeeInformations.Section,
        //                            co1.EmployeeInformations.Section.SectionName,
        //                            co1.EmployeeInformations.ContactNo,
        //                            co1.EmployeeInformations.Gender,
        //                            co1.EmployeeInformations.Email,
        //                            co1.TeamEmpActiveStatus
        //                        }).ToList(),
        //                }).ToList();

        //            return data;
        //        }
        //        catch (Exception)
        //        {
        //            return null;
        //        }
        //    }


        public dynamic ShowProject(
                   int CompanyId,
                   string EmployeeId,
                   int ProjectId,
                   int TeamId,
                   int ProjectActiveStatus,
                   string StartDate,
                   string EndDate,
                   QCCircleProjectDBcontext dBcontext,
                   int LocationId = -1)
        {
            try
            {
                bool noEmp = string.IsNullOrWhiteSpace(EmployeeId);
                bool noFrom = string.IsNullOrWhiteSpace(StartDate);
                bool noTo = string.IsNullOrWhiteSpace(EndDate);
                EmployeeId = (EmployeeId ?? "").Trim();

                DateTime? fromDate = DateParse.StringToDateTime(StartDate);
                DateTime? toDate = DateParse.StringToDateTime(EndDate);

                var teams = dBcontext.ProjectMaster
                    .OrderByDescending(x => x.Id)

                .Where(Mch => (Mch.CompanyId == CompanyId || CompanyId == -1) &&
                                (Mch.Id == ProjectId || ProjectId == -1) &&
                                (Mch.TeamId == TeamId || TeamId == -1) &&
                                (LocationId == -1 || Mch.TeamMasters.LocationId == LocationId) &&
                                //(Mch.TeamMasters.TeamActiveStatus != ActiveStatus.IsDelete) &&
                                (noFrom || Mch.StartDate >= fromDate) &&
                                (noTo || Mch.EndDate <= toDate) &&
                                (Mch.ProjectActiveStatus == (ActiveStatus)ProjectActiveStatus || ProjectActiveStatus == -1) &&
                                (Mch.ProjectActiveStatus != ActiveStatus.IsDelete) &&
                                 (noEmp || dBcontext.ProjectDetailses.Any(td => td.ProjectMasterId == Mch.Id && td.EmployeeInformations.EmployeeId.Contains(EmployeeId)))
                                )
                    .Select(lo => new
                    {
                        CompanyId = lo.Company.Id,
                        lo.Company.CompanyName,
                        lo.Company.CompanyActiveStatus,

                        lo.DepartmentId,
                        DepartmentName = lo.Department.Name,

                        lo.TeamId,
                        lo.TeamMasters.TeamName,
                        lo.TeamMasters.LocationId,

                        lo.Id,
                        lo.ProjectActiveStatus,
                        lo.StartDate,
                        lo.EndDate,
                        lo.ProjectTitle,
                        lo.InsertedBy,
                        lo.InsertedDateTime,
                        lo.UpdatedBy,
                        lo.UpdatedDateTime,
                        lo.Remarks,
                        lo.location,
                        totissue = dBcontext.ProjectDetailses
                            .Where(n => n.ProjectMasterId == lo.Id)
                            .Select(co1 => new
                            {
                                co1.Id,
                                co1.EmpUserId,
                                co1.EmployeeInformations.EmployeeId,
                                co1.EmployeeInformations.Name,
                                co1.EmployeeInformations.CompanyId,
                                co1.EmployeeInformations.Company.CompanyName,
                                co1.EmployeeInformations.DesignationId,
                                co1.EmployeeInformations.Designation.DesignationName,
                                co1.EmployeeInformations.DepartmentId,
                                DepartmentName = co1.EmployeeInformations.Department.Name,
                                co1.EmployeeInformations.Section.SectionName,
                                co1.EmployeeInformations.ContactNo,
                                co1.EmployeeInformations.Gender,
                                co1.EmployeeInformations.Email,
                                co1.TeamEmpActiveStatus
                            }).ToList(),


                        FileAttData = lo.Project_FilesAtts
                            .Where(n => n.ProjectMasterId == lo.Id)
                            .Select(co1 => new
                            {
                                co1.Id,
                                co1.location,
                                co1.ProjectMasterId,
                                co1.FileName

                            }).ToList(),

                    }).ToList();

                return teams;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }

        public int UpdateProjectMaster(ProjectMaster projectMaster, QCCircleProjectDBcontext dBcontext)
        {
            if (projectMaster == null)
            {
                throw new ArgumentNullException(nameof(projectMaster));
            }

            if (dBcontext == null)
            {
                throw new ArgumentNullException(nameof(dBcontext));
            }

            var existing = dBcontext.ProjectMaster.SingleOrDefault(p => p.Id == projectMaster.Id);
            if (existing == null) return -3;
            
            existing.CompanyId = projectMaster.CompanyId;
            existing.TeamId = projectMaster.TeamId;
            existing.ProjectTitle = projectMaster.ProjectTitle;
            existing.DepartmentId = projectMaster.DepartmentId;
            existing.StartDate = projectMaster.StartDate;
            existing.EndDate = projectMaster.EndDate;
            existing.ProjectActiveStatus = projectMaster.ProjectActiveStatus;
            existing.Remarks = projectMaster.Remarks;
            existing.UpdatedBy = projectMaster.UpdatedBy;
            existing.UpdatedDateTime = DateTime.Now;

            dBcontext.SaveChanges();

            return existing.Id;
        }

        //public int UpdateProjectMaster(ProjectMaster projectMaster, QCCircleProjectDBcontext dBcontext)
        //{
        //    try
        //    {
        //        ProjectMaster searched_req = dBcontext.ProjectMaster.SingleOrDefault(c => c.Id == projectMaster.Id);

        //        if (searched_req == null)
        //        {
        //            return -3;
        //        }

        //        if (projectMaster.location == null)
        //        {
        //            projectMaster.location = searched_req.location;
        //        }

        //        dBcontext.Entry(searched_req).CurrentValues.SetValues(projectMaster);
        //        return dBcontext.SaveChanges();
        //    }

        //    catch (Exception)
        //    {
        //        return -2;
        //    }
        //}


        public int DeleteProject(int Id, QCCircleProjectDBcontext dBcontext)
        {
            try
            {
                ProjectMaster searched_compitition = dBcontext.ProjectMaster.SingleOrDefault(c => c.Id == Id);

                if (searched_compitition == null)
                {
                    return -3;
                }

                searched_compitition.ProjectActiveStatus = ActiveStatus.IsDelete;

                dBcontext.Entry(searched_compitition).CurrentValues.SetValues(searched_compitition);

                return dBcontext.SaveChanges();

            }
            catch (Exception)
            {
                return -2;
            }
        }



        public int DeleteProjectFile(int Id, QCCircleProjectDBcontext dBcontext)
        {
            try
            {
                Project_FilesAtt searched_file = dBcontext.Project_FilesAtts.SingleOrDefault(c => c.Id == Id);

                if (searched_file == null)
                {
                    return -3;
                }

                dBcontext.Project_FilesAtts.Remove(searched_file);
                return dBcontext.SaveChanges();
            }
            catch (Exception)
            {
                return -2;
            }
        }
    }
}