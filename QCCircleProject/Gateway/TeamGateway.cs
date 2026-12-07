using QCCircleProject.Context;
using QCCircleProject.Models;
using QCCircleProject.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Xml.Linq;

namespace QCCircleProject.Gateway
{
    public class TeamGateway
    {

        public dynamic ShowTeamForEmployee(
                            int CompanyId,
                            int LocationId,
                            int DepartmentId,
                            int DesignationId,
                            string EmployeeId,
                            string Name,
                            QCCircleProjectDBcontext dBcontext)
        {
            try
            {
                bool noEmpId = string.IsNullOrWhiteSpace(EmployeeId);
                bool noName = string.IsNullOrWhiteSpace(Name);
                EmployeeId = (EmployeeId ?? "").Trim();
                Name = (Name ?? "").Trim();

                var employee = dBcontext.EmplyeeInformations.OrderByDescending(Mch => Mch.Id)
                    .Where(Mch => noEmpId || (Mch.EmployeeId != null && Mch.EmployeeId.Contains(EmployeeId)))
                    .Where(Mch => Mch.CompanyId == CompanyId || CompanyId == -1)
                    .Where(Mch => Mch.LocationId == LocationId || LocationId == -1)
                    .Where(Mch => Mch.DepartmentId == DepartmentId || DepartmentId == -1)
                    .Where(Mch => Mch.DesignationId == DesignationId || DesignationId == -1)
                    .Where(Mch => noName || (Mch.Name != null && Mch.Name.Contains(Name)))
                    .Where(Mch => Mch.ActiveStatus == ActiveStatus.Active)

                .Select(lo => new
                {
                    lo.Id,
                    lo.CompanyId,
                    lo.Company.CompanyName,
                    lo.LocationId,                  
                    lo.Location.LocationName,
                    lo.DepartmentId,
                    Departmentname = lo.Department.Name,
                    lo.Designation.DesignationName,
                    lo.DesignationId,
                    lo.SectionId,
                    lo.Section.SectionName,
                    lo.EmployeeId,
                    lo.Gender,
                    lo.Name,
                    lo.InsertedBy,
                    lo.InsertedDateTime,
                    lo.UpdatedBy,
                    lo.UpdatedDateTime,
                    lo.Email,
                    lo.ContactNo

                }).ToList();

                return employee;
            }

            catch (Exception)
            {
                return null;
            }
        }


        public dynamic ShowTeamForDropDown(QCCircleProjectDBcontext dBcontext)
        {
            try
            {

                var team = dBcontext.TeamMasters
                                .Where(c => c.TeamActiveStatus == Utilities.ActiveStatus.Active)
                                .Where(Mch => Mch.TeamActiveStatus != ActiveStatus.IsDelete)
                                .Select(co => new
                                {
                                    co.Id,
                                    co.TeamName
                                })
                                .ToArray();

                return team;
            }
            catch (Exception)
            {
                return null;
            }
        }

         
        public int AddTeamMaster(TeamMaster teamMaster, QCCircleProjectDBcontext dBcontext)
        {
            try
            {
                dBcontext.TeamMasters.Add(teamMaster);
                int rowAffect = dBcontext.SaveChanges();
                if (rowAffect > 0)
                {
                    return teamMaster.Id;
                }
                return -3;
            }
            catch (Exception)
            {

                return -2;

            }
        }


        public int AddteamDetEntry(TeamDetails teamDetails, QCCircleProjectDBcontext dBcontext)
        {
            try
            {
                dBcontext.TeamDetailses.Add(teamDetails);
                return dBcontext.SaveChanges();
            }
            catch
            {

                return -2;

            }
        }

        //public dynamic ShowTeam(int CompanyId,
        //                int TeamId,
        //                int TeamActiveStatus,
        //                 string EmployeeId,
        //                  QCCircleProjectDBcontext dBcontext)
        //{
        //    try
        //    {

        //        //int autoId = dBcontext.EmplyeeInformations
        //        //    .Where(e => e.EmployeeId == EmployeeId)
        //        //    .Select(e => e.Id)
        //        //    .FirstOrDefault();


        //        var compititions = dBcontext.TeamMasters.OrderByDescending(x => x.Id)

        //             //.Where(x => dBcontext.EmployeeInformations.EmployeeId.Contains(EmployeeId) || EmployeeId == "")

        //             //.Where(x => dBcontext.TeamDetailses.EmpUserId == autoId || autoId == 0)

        //              .Where(x => x.CompanyId == CompanyId || CompanyId == -1)
        //              .Where(x => x.Id == TeamId || TeamId == -1)
        //              .Where(x => x.TeamActiveStatus == (ActiveStatus)TeamActiveStatus || TeamActiveStatus == -1)

        //         .Select(co => new
        //         {

        //             co.TeamName,
        //             co.TeamActiveStatus,
        //             co.Remarks,
        //             co.InsertedDateTime,
        //             co.InsertedBy,
        //             co.UpdatedDateTime,
        //             co.UpdatedBy,


        //             totissue = dBcontext.TeamDetailses
        //            .Where(n => n.TeamMasterId == co.Id)
        //            .Select(co1 => new
        //            {
        //                co1.Id,
        //                co1.EmpUserId,
        //                co1.EmployeeInformations.EmployeeId,
        //                co1.EmployeeInformations.Name,
        //                co1.EmployeeInformations.DesignationId,
        //                co1.EmployeeInformations.Designation.DesignationName,
        //                co1.EmployeeInformations.ContactNo
        //            }).ToList(),
        //         }).ToList();

        //        return compititions;
        //    }

        //    catch (Exception)
        //    {
        //        return null;
        //    }
        //}



        //public dynamic ShowTeam(int CompanyId,
        //    int TeamId,
        //    int TeamActiveStatus,
        //    string EmployeeId,
        //    QCCircleProjectDBcontext dBcontext)
        //{
        //    try
        //    {
        //        var compititions = dBcontext.TeamMasters.OrderByDescending(x => x.Id)
        //            .Where(x => x.CompanyId == CompanyId || CompanyId == -1)
        //            .Where(x => x.Id == TeamId || TeamId == -1)
        //            .Where(x => x.TeamActiveStatus == (ActiveStatus)TeamActiveStatus || TeamActiveStatus == -1)
        //            .Where(x => x.TeamActiveStatus != ActiveStatus.IsDelete)

        //            .Select(co => new
        //            {
        //                co.Id,
        //                co.CompanyId,
        //                co.Company.CompanyName,
        //                co.TeamName,
        //                co.TeamActiveStatus,
        //                co.Remarks,
        //                co.InsertedDateTime,
        //                co.InsertedBy,
        //                co.UpdatedDateTime,
        //                co.UpdatedBy,
        //                totissue = dBcontext.TeamDetailses
        //                    //.Where(n => n.TeamMasterId == co.Id && n.EmployeeInformations.EmployeeId == EmployeeId)
        //                    .Where(n => n.TeamMasterId == co.Id && (EmployeeId == "" || n.EmployeeInformations.EmployeeId == EmployeeId))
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
        //            }).ToList();

        //        return compititions; 
        //    }
        //    catch (Exception)
        //    {
        //        return null;
        //    }
        //}

        public dynamic ShowTeam(int CompanyId, int LocationId, int TeamId, int TeamActiveStatus, string EmployeeId, QCCircleProjectDBcontext dBcontext)
        {
            try
            {
                bool noEmp = string.IsNullOrWhiteSpace(EmployeeId);
                EmployeeId = (EmployeeId ?? "").Trim();

                var teams = dBcontext.TeamMasters
                    .OrderByDescending(x => x.Id)
                    .Where(x => (CompanyId == -1 || x.CompanyId == CompanyId) &&
                                 (LocationId == -1 || x.LocationId == LocationId) &&
                                (TeamId == -1 || x.Id == TeamId) &&
                                (TeamActiveStatus == -1 || x.TeamActiveStatus == (ActiveStatus)TeamActiveStatus) &&
                                x.TeamActiveStatus != ActiveStatus.IsDelete &&
                                (noEmp || dBcontext.TeamDetailses.Any(td => td.TeamMasterId == x.Id && td.EmployeeInformations.EmployeeId.Contains(EmployeeId))))
                    .Select(co => new
                    {
                        co.Id,
                        co.CompanyId,
                        co.Company.CompanyName,
                        co.LocationId,
                        co.Location.LocationName,
                        co.TeamName,
                        co.TeamActiveStatus,
                        co.Remarks,
                        co.InsertedDateTime,
                        co.InsertedBy,
                        co.UpdatedDateTime,
                        co.UpdatedBy,

                        projectdetect = dBcontext.ProjectMaster
                    .Where(e => e.TeamId == co.Id)
                    //.Select(e => e.Id)
                    .Select(e => new { Id = e.Id, ProjectActiveStatus = e.ProjectActiveStatus })
                    .FirstOrDefault(),


                totissue = dBcontext.TeamDetailses
                            //.Where(n => n.TeamMasterId == co.Id && (EmployeeId == "" || n.EmployeeInformations.EmployeeId == EmployeeId))
                            .Where(n => n.TeamMasterId == co.Id)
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
                                //co1.EmployeeInformations.Section,
                                //co1.EmployeeInformations.Section.Id,
                                co1.EmployeeInformations.Section.SectionName,
                                co1.EmployeeInformations.ContactNo,
                                co1.EmployeeInformations.Gender,
                                co1.EmployeeInformations.Email,
                                co1.TeamEmpActiveStatus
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



        public int UpdateTeamMaster(TeamMaster teamMaster, QCCircleProjectDBcontext dBcontext)
        {
            try
            {
                TeamMaster searched_req = dBcontext.TeamMasters.SingleOrDefault(c => c.Id == teamMaster.Id);

                if (searched_req == null)
                {
                    return -3;
                }
                searched_req.CompanyId = teamMaster.CompanyId;
                searched_req.LocationId = teamMaster.LocationId;
                searched_req.TeamName = teamMaster.TeamName;
                searched_req.TeamActiveStatus = teamMaster.TeamActiveStatus;
                searched_req.Remarks = teamMaster.Remarks;
                searched_req.UpdatedBy = teamMaster.UpdatedBy;
                searched_req.UpdatedDateTime = DateTime.Now;
                return dBcontext.SaveChanges();
            }

            catch (Exception)
            {
                return -2;
            }
        }


        public int DeleteTeam(int Id, string Reason, int userNo, QCCircleProjectDBcontext dBcontext)
        {
            try
            {
                TeamMaster searched_compitition = dBcontext.TeamMasters.SingleOrDefault(c => c.Id == Id);

                if (searched_compitition == null)
                {
                    return -3;
                }

                if (dBcontext.ProjectMaster.Any(p => p.TeamId == Id && p.ProjectActiveStatus != ActiveStatus.IsDelete))
                    {
                        return -4;
                    }

                searched_compitition.TeamActiveStatus = ActiveStatus.IsDelete;

                searched_compitition.Reason = Reason;
                searched_compitition.UpdatedBy = userNo;
                searched_compitition.UpdatedDateTime = DateTime.Now;

                return dBcontext.SaveChanges();

            }
            catch (Exception)
            {
                return -2;
            }
        }
    }
}