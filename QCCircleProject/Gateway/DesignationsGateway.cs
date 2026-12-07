using QCCircleProject.Context;
using QCCircleProject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QCCircleProject.Gateway
{
    public class DesignationsGateway
    {
        // Function For Designations Page - Saving New Designation in database *

        public int AddDesignation(Designation designation, QCCircleProjectDBcontext dBcontext)
        {
            try
            {
                dBcontext.Designations.Add(designation);
                return dBcontext.SaveChanges();
            }
            catch
            {

                return -2;

            }
        }


        //Function for Designations Page - Showing data on Designation List Table in view *
        public dynamic GetDesignation(QCCircleProjectDBcontext dBcontext)
        {
            try
            {
                var designations = dBcontext.Designations.OrderByDescending(lo => lo.Id)
                .Select(lo => new
                {

                    lo.Id,                         
                    lo.DesignationName,
                    lo.DesignationActiveStatus,
                    lo.InsertedDateTime,
                    lo.InsertedBy,
                    lo.UpdatedDateTime,
                    lo.UpdatedBy                   
                }).ToList();

                return designations;
            }

            catch (Exception)
            {
                return null;
            }
        }

        //Function for Designations Page - Delete Designation by Delete Button Icon in Action on Designation List Table *
        public int DeleteDesignation(int Id, QCCircleProjectDBcontext dBcontext)
        {
            try
            {
                Designation searched_designation = dBcontext.Designations.SingleOrDefault(c => c.Id == Id);

                if (searched_designation == null)
                {
                    return -3;
                }
                dBcontext.Designations.Remove(searched_designation);
                return dBcontext.SaveChanges();

            }
            catch (Exception)
            {
                return -2;
            }
        }


        //Function for Designations Page - Edit Designation by Edit Button Icon in Action on Designation List Table *

        public int EditDesignation(Designation designation, QCCircleProjectDBcontext dBcontext)
        {
            try
            {
                Designation searched_designation = dBcontext.Designations.SingleOrDefault(c => c.Id == designation.Id);

                if (searched_designation == null)
                {
                    return -3;
                }

                designation.InsertedBy = searched_designation.InsertedBy;
                dBcontext.Entry(searched_designation).CurrentValues.SetValues(designation);
                return dBcontext.SaveChanges();
            }

            catch (Exception)
            {
                return -2;
            }
        }

        //Function for EmployeeInformation Page - Showing list of Designations in DropDown  *
        public dynamic ShowDesignationsForDropDownInEmpInfo(QCCircleProjectDBcontext dBcontext)
        {
            try
            {
                var designation = dBcontext.Designations.Where(x => x.DesignationActiveStatus == Utilities.ActiveStatus.Active).Select(x => new
                {
                    DesignationName = x.DesignationName,
                    x.Id
                }).ToList();

                return designation;
            }
            catch (Exception)
            {
                return null;
            }

        }
    }
}