using QCCircleProject.Context;
using QCCircleProject.Models;
using QCCircleProject.Utilities;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Xml.Linq;

namespace QCCircleProject.Gateway
{

    public class CompaniesGateway
    {

        // Function For Companies Page - Saving New Company in database *
        public int AddCompany(Company company, QCCircleProjectDBcontext dBcontext)
        {
            try
            {
                dBcontext.Companies.Add(company);
                return dBcontext.SaveChanges();
            }
            catch { 

            return -2;

            }
        }

        //Function for Companies Page - Showing data on Company List Table in view *
        public dynamic GetCompanies(QCCircleProjectDBcontext dBcontext)
        {
            try
            {
                var companies = dBcontext.Companies.OrderByDescending(c => c.Id)
                .Select(co => new
                {
                    co.Id,
                    co.CompanyName,
                    co.CompanyShortName,
                    co.CompanyActiveStatus,
                    co.InsertedDateTime,
                    co.InsertedBy,
                    co.UpdatedDateTime,
                    co.UpdatedBy
                }).ToList();

                return companies;
            }

            catch (Exception)
            {
                return null;
            }
        }


        //Function for Companies Page - Edit Company by Edit Button Icon in Action on Company List Table *
        public int EditCompany(Company company, QCCircleProjectDBcontext dBcontext)
        {
            try
            {
                Company searched_company = dBcontext.Companies.SingleOrDefault(c => c.Id == company.Id);

                if (searched_company == null)
                {
                    return -3;
                }

                company.InsertedBy = searched_company.InsertedBy;
                dBcontext.Entry(searched_company).CurrentValues.SetValues(company);
                return dBcontext.SaveChanges();
            }

            catch (Exception)
            {
                return -2;
            }
        }

        //Function for Companies Page - Delete Company by Delete Button Icon in Action on Company List Table *
        public int DeleteCompany(int Id, QCCircleProjectDBcontext dBcontext)
        {
            try
            {
                Company searched_company = dBcontext.Companies.SingleOrDefault(c => c.Id == Id);

                if (searched_company == null)
                {
                    return -3;
                }
                dBcontext.Companies.Remove(searched_company);
                return dBcontext.SaveChanges() ;

            }
            catch (Exception)
            {
                return -2;
            }
        }

        // For Employee Information page - with session - to get the data of company, floor and location *
        public dynamic GetCompanyLocationFloorsForDropdownByArr(int[] companiesId, int[] locationsId, int[] floorsId, QCCircleProjectDBcontext dBcontext)
        {
            try
            {
               
                var companies = dBcontext.Companies
                                .Where(c => companiesId.Contains(c.Id))
                                .Where(c => c.CompanyActiveStatus == Utilities.ActiveStatus.Active)
                                .Include(c => c.Locations)
                                .Select(co => new
                                {
                                    co.Id,
                                    co.CompanyName,
                                    Locations = co.Locations
                                        .Where(loc => locationsId.Contains(loc.Id))
                                        .Where(loc => loc.LocationActiveStatus == Utilities.ActiveStatus.Active)
                                        .Select(locc => new
                                        {
                                            locc.Id,
                                            locc.LocationName,
                                            Floors = locc.Floors
                                                .Where(fl => floorsId.Contains(fl.Id))
                                                .Where(fl => fl.FloorActiveStatus == Utilities.ActiveStatus.Active)
                                                .Select(floor => new
                                                {
                                                    floor.Id,
                                                    floor.FloorName

                                                })
                                        })
                                })
                                .ToArray();

                return companies; 
            }
            catch (Exception)
            {
                return null;
            }
        }


        // Getting Company For location part
        public dynamic GetCompanyLocationFloorsForDropdownByArrLocation(QCCircleProjectDBcontext dBcontext)
        {
            try
            {

                var companies = dBcontext.Companies
                               // .Where(c => companiesId.Contains(c.Id))
                                .Where(c => c.CompanyActiveStatus == Utilities.ActiveStatus.Active)
                                .Include(c => c.Locations)
                                .Select(co => new
                                {
                                    co.Id,
                                    co.CompanyName,
                                    Locations = co.Locations
                                     //   .Where(loc => locationsId.Contains(loc.Id))
                                        .Where(loc => loc.LocationActiveStatus == Utilities.ActiveStatus.Active)
                                        .Select(locc => new
                                        {
                                            locc.Id,
                                            locc.LocationName,
                                            Floors = locc.Floors
                                            //    .Where(fl => floorsId.Contains(fl.Id))
                                            //    .Where(fl => floorsId.Contains(fl.Id))
                                                .Where(fl => fl.FloorActiveStatus == Utilities.ActiveStatus.Active)
                                                .Select(floor => new
                                                {
                                                    floor.Id,
                                                    floor.FloorName

                                                })
                                        })
                                })
                                .ToArray();

                return companies;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}