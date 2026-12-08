using QCCircleProject.Context;
using QCCircleProject.Models;
using QCCircleProject.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Xml.Linq;

namespace QCCircleProject.Gateway
{
    public class EmployeeInformationsGateway
    {
        //Saving in DB
        public int AddEmployeeInformation(EmployeeInformation employeeInformation, QCCircleProjectDBcontext dBcontext)
        {
            try
            {
                dBcontext.EmplyeeInformations.Add(employeeInformation);
                return dBcontext.SaveChanges();
            }
            catch
            {

                return -2;

            }
        }

        //public dynamic GetEmpInfo(int CompanyId,
        //    int LocationId,
        //                                int DepartmentId, 
        //                                int DesignationId, 
        //                                string EmployeeId, 
        //                                string Name, 
        //                                int ActiveStatus,
        //                                  int page, 
        //                                  int limit, 
        //                                  QCCircleProjectDBcontext dBcontext)
        //{
        //    try
        //    {
        //        var employee = dBcontext.EmplyeeInformations.OrderByDescending(lo => lo.Id)
        //             .Where(x => (EmployeeId == "" || x.EmployeeId.Contains(EmployeeId)) && x.EmployeeId != null)
        //             .Where(x => x.Name.Contains(Name) || Name == "")
        //             .Where(x => x.CompanyId == CompanyId || CompanyId == -1)
        //             .Where(x => x.LocationId == LocationId || LocationId == -1)
        //             .Where(x => x.DepartmentId == DepartmentId || DepartmentId == -1)
        //             .Where(x => x.DesignationId == DesignationId || DesignationId == -1)
        //             .Where(x => (int)x.ActiveStatus == ActiveStatus || ActiveStatus == -1)


        //            .Skip((page - 1) * limit)
        //            .Take(limit)

        //        .Select(lo => new
        //        {
        //            CompanyId = (int?)lo.Company.Id,
        //            CompanyName = lo.Company != null ? lo.Company.CompanyName : null,
        //            CompanyActiveStatus = lo.Company != null ? (ActiveStatus?)lo.Company.CompanyActiveStatus : null,

        //            LocationId = (int?)lo.Location.Id,
        //            LocationName = lo.Location != null ? lo.Location.LocationName : null,
        //            LocationActiveStatus = lo.Location != null ? (ActiveStatus?)lo.Location.LocationActiveStatus : null,

        //            DepartmentId = (int?)lo.Department.Id,
        //            DepartmentName = lo.Department != null ? lo.Department.Name : null,
        //            DepartmentActiveStatus = lo.Department != null ? (ActiveStatus?)lo.Department.ActiveStatus : null,

        //            DesignationId = (int?)lo.Designation.Id,
        //            DesignationName = lo.Designation != null ? lo.Designation.DesignationName : null,
        //            DesignationActiveStatus = lo.Designation != null ? (ActiveStatus?)lo.Designation.DesignationActiveStatus : null,

        //            lo.SectionId,
        //            SectionName = lo.Section != null ? lo.Section.SectionName : null,


        //            lo.Id,                                         
        //            lo.EmployeeId,
        //            lo.Name,
        //            lo.JD,
        //            lo.ContactNo,
        //            lo.Gender,
        //            lo.Grade,
        //            lo.Email,
        //            lo.Remarks,
        //            lo.Religion,
        //            lo.ActiveStatus,
        //            lo.InsertedDateTime,
        //            lo.InsertedBy,
        //            lo.UpdatedDateTime,
        //            lo.UpdatedBy                         
        //        }).ToList();

        //                    return employee;
        //    }

        //    catch (Exception ex)
        //    {
        //        return null;
        //    }
        //}


        public dynamic GetEmpInfo(int CompanyId,
    int LocationId,
    int DepartmentId,
    int DesignationId,
    string EmployeeId,
    string Name,
    int ActiveStatus,
    int page,
    int limit,
    QCCircleProjectDBcontext dBcontext)
        {
            try
            {
                EmployeeId = (EmployeeId ?? "").Trim();
                Name = (Name ?? "").Trim();

                var query = dBcontext.EmplyeeInformations.OrderByDescending(lo => lo.Id)
                    .Where(x => (EmployeeId == "" || x.EmployeeId.Contains(EmployeeId)) && x.EmployeeId != null)
                    .Where(x => x.Name.Contains(Name) || Name == "")
                    .Where(x => x.CompanyId == CompanyId || CompanyId == -1)
                    .Where(x => x.LocationId == LocationId || LocationId == -1)
                    .Where(x => x.DepartmentId == DepartmentId || DepartmentId == -1)
                    .Where(x => x.DesignationId == DesignationId || DesignationId == -1)
                    .Where(x => (int)x.ActiveStatus == ActiveStatus || ActiveStatus == -1);

                if (limit > 0)
                {
                    query = query.Skip((page - 1) * limit).Take(limit);
                }

                var employee = query
                    .Select(lo => new
                    {
                        CompanyId = (int?)lo.Company.Id,
                        CompanyName = lo.Company != null ? lo.Company.CompanyName : null,
                        CompanyActiveStatus = lo.Company != null ? (ActiveStatus?)lo.Company.CompanyActiveStatus : null,

                        LocationId = (int?)lo.Location.Id,
                        LocationName = lo.Location != null ? lo.Location.LocationName : null,
                        LocationActiveStatus = lo.Location != null ? (ActiveStatus?)lo.Location.LocationActiveStatus : null,

                        DepartmentId = (int?)lo.Department.Id,
                        DepartmentName = lo.Department != null ? lo.Department.Name : null,
                        DepartmentActiveStatus = lo.Department != null ? (ActiveStatus?)lo.Department.ActiveStatus : null,

                        DesignationId = (int?)lo.Designation.Id,
                        DesignationName = lo.Designation != null ? lo.Designation.DesignationName : null,
                        DesignationActiveStatus = lo.Designation != null ? (ActiveStatus?)lo.Designation.DesignationActiveStatus : null,

                        lo.SectionId,
                        SectionName = lo.Section != null ? lo.Section.SectionName : null,

                        lo.Id,
                        lo.EmployeeId,
                        lo.Name,
                        lo.JD,
                        lo.ContactNo,
                        lo.Gender,
                        lo.Grade,
                        lo.Email,
                        lo.Remarks,
                        lo.Religion,
                        lo.ActiveStatus,
                        lo.InsertedDateTime,
                        lo.InsertedBy,
                        lo.UpdatedDateTime,
                        lo.UpdatedBy
                    }).ToList();

                return employee;
            }
            catch (Exception)
            {
                return null;
            }
        }


        //Delete EmpInfo
        public int DeleteEmployee(int Id, QCCircleProjectDBcontext dBcontext)
        {
            try
            {
                EmployeeInformation searched_EmpInfo = dBcontext.EmplyeeInformations.SingleOrDefault(c => c.Id == Id);

                if (searched_EmpInfo == null)
                {
                    return -3;
                }

                if (dBcontext.TeamDetailses.Any(t => t.EmpUserId == Id) ||
                    dBcontext.ProjectDetailses.Any(p => p.EmpUserId == Id))
                {
                    searched_EmpInfo.ActiveStatus = ActiveStatus.Inactive;
                    searched_EmpInfo.UpdatedDateTime = DateTime.Now;
                    dBcontext.SaveChanges();
                    return -4;
                }

                dBcontext.EmplyeeInformations.Remove(searched_EmpInfo);
                return dBcontext.SaveChanges();

            }
            catch (Exception)
            {
                return -2;
            }
        }



        //Edit EmpInfo
        public int EditEmpInfo(EmployeeInformation employeeInformation, QCCircleProjectDBcontext dBcontext)
        {
            try
            {
                EmployeeInformation searched_EmpInfo = dBcontext.EmplyeeInformations.SingleOrDefault(c => c.Id == employeeInformation.Id);

                if (searched_EmpInfo == null)
                {
                    return -3;
                }

                employeeInformation.InsertedBy = searched_EmpInfo.InsertedBy;
                employeeInformation.UpdatedBy = searched_EmpInfo.UpdatedBy;
                dBcontext.Entry(searched_EmpInfo).CurrentValues.SetValues(employeeInformation);
                return dBcontext.SaveChanges();
            }

            catch (Exception)
            {
                return -2;
            }
        }


        public dynamic FilterEmployees(string EmployeeId, string name, string company, string department, string designation, QCCircleProjectDBcontext dBcontext)

        {
            try
            {
                var employee = dBcontext.EmplyeeInformations.OrderByDescending(lo => lo.Id)
                    .Where(x => (EmployeeId == "" || x.EmployeeId.Contains(EmployeeId)) && x.EmployeeId != null)
                    .Where(x => x.Name.Contains(name) || name == "")
                    .Where(x => x.Company.CompanyName.Contains(company) || company == "")
                    .Where(x => x.Department.Name.Contains(department) || department == "")
                    .Where(x => x.Designation.DesignationName.Contains(designation) || designation == "")

               .Select(lo => new
               {
                   CompanyId = lo.Company.Id,            
                   lo.Company.CompanyName,
                   lo.Company.CompanyActiveStatus,   

                   DepartmentId = lo.Department.Id,               
                   DepartmentName = lo.Department.Name,
                   DepartmentActiveStatus = lo.Department.ActiveStatus,    

                   DesignationId = lo.Designation.Id,          
                   lo.Designation.DesignationName,
                   lo.Designation.DesignationActiveStatus,      
                   lo.Id,                         
                   lo.EmployeeId,
                   EmployeeName = lo.Name,
                   lo.JD,
                   lo.ContactNo,
                   lo.Gender,
                   EmployeeActiveStatus = lo.ActiveStatus,
                   lo.InsertedDateTime,
                   lo.InsertedBy,
                   lo.UpdatedDateTime,
                   lo.UpdatedBy     
               }).ToList();

                return employee;
            }

            catch (Exception)
            {
                return null;
            }
        }

        public int GetEmpInfoTableRecords(int ActiveStatus, QCCircleProjectDBcontext dBcontext)
        {
            try
            {
                var totalRecords = dBcontext.EmplyeeInformations.OrderByDescending(c => c.Id)
                .Where(c => c.ActiveStatus == (Utilities.ActiveStatus)ActiveStatus || ActiveStatus == -1)
                .Count();
                return Convert.ToInt32(totalRecords);
            }
            catch (Exception)
            {
                return -1;
            }
        }

        public int GetEmpInfoTotalRecords(int CompanyId, int LocationId, int DepartmentId, int DesignationId,
                                  string EmployeeId, string Name, int ActiveStatus,
                                  QCCircleProjectDBcontext dBcontext)
        {
            try
            {
                EmployeeId = (EmployeeId ?? "").Trim();
                Name = (Name ?? "").Trim();

                return dBcontext.EmplyeeInformations
                    .Where(x => x.EmployeeId.Contains(EmployeeId) || EmployeeId == "")
                    .Where(x => x.Name.Contains(Name) || Name == "")
                    .Where(x => x.CompanyId == CompanyId || CompanyId == -1)
                    .Where(x => x.LocationId == LocationId || LocationId == -1)
                    .Where(x => x.DepartmentId == DepartmentId || DepartmentId == -1)
                    .Where(x => x.DesignationId == DesignationId || DesignationId == -1)
                    .Where(x => x.ActiveStatus == (ActiveStatus)ActiveStatus || ActiveStatus == -1)
                    .Count();
            }
            catch { return -1; }
        }


        public dynamic GetLocationsByCompany(int companyId, QCCircleProjectDBcontext dBcontext)
        {
            try
            {
                if (companyId <= 0) return new List<object>();

                var locations = dBcontext.Locations
                    .Where(l => l.CompanyId == companyId)
                    .OrderBy(l => l.LocationName)
                    .Select(l => new
                    {
                        l.Id,
                        l.LocationName
                    })
                    .ToList();

                return locations;
            }
            catch
            {
                return null;
            }
        }


        public dynamic ShowCompaniesAccordingToUserPermission(QCCircleProjectDBcontext dBcontext)
        {
            try
            {
                int userNo = MySession.Current.UserNo;
                var companyIdList = dBcontext.EnrollCompanyLocationFloors
                                    .Where(gp => gp.UserNo == userNo)
                                    .Select(g => g.CompanyId)
                                    .ToList();

                var companies = dBcontext.Companies
                    .Where(Mch => companyIdList.Contains(Mch.Id))
                    .Where(c => c.CompanyActiveStatus == Utilities.ActiveStatus.Active)
                    .OrderByDescending(Mch => Mch.Id)
                    .Select(lo => new
                    {
                        lo.Id,
                        lo.CompanyName,
                        lo.CompanyShortName,
                        lo.CompanyActiveStatus
                    })
                    .ToList();

                return companies;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}