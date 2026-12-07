using QCCircleProject.Context;
using QCCircleProject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QCCircleProject.Gateway
{
    public class SectionsGateway
    {

        // Function For Sections Page - Saving New Section in database *

        public int AddSection(Section Section, QCCircleProjectDBcontext dBcontext)
        {
            try
            {
                dBcontext.Sections.Add(Section);
                return dBcontext.SaveChanges();
            }
            catch
            {

                return -2;

            }
        }


        //Function for Sections Page - Showing data on Section List Table in view *
        public dynamic GetSection(QCCircleProjectDBcontext dBcontext)
        {
            try
            {
                var Sections = dBcontext.Sections.OrderByDescending(lo => lo.Id)
                .Select(lo => new
                {

                    lo.Id,
                    lo.SectionName,
                    lo.SectionActiveStatus,
                    lo.InsertedDateTime,
                    lo.InsertedBy,
                    lo.UpdatedDateTime, 
                    lo.UpdatedBy
                }).ToList();

                return Sections;
            }

            catch (Exception)
            {
                return null;
            }
        }

        //Function for Sections Page - Delete Section by Delete Button Icon in Action on Section List Table *
        public int DeleteSection(int Id, QCCircleProjectDBcontext dBcontext)
        {
            try
            {
                Section searched_Section = dBcontext.Sections.SingleOrDefault(c => c.Id == Id);

                if (searched_Section == null)
                {
                    return -3;
                }
                dBcontext.Sections.Remove(searched_Section);
                return dBcontext.SaveChanges();

            }
            catch (Exception)
            {
                return -2;
            }
        }


        //Function for Sections Page - Edit Section by Edit Button Icon in Action on Section List Table *

        public int EditSection(Section Section, QCCircleProjectDBcontext dBcontext)
        {
            try
            {
                Section searched_Section = dBcontext.Sections.SingleOrDefault(c => c.Id == Section.Id);

                if (searched_Section == null)
                {
                    return -3;
                }

                Section.InsertedBy = searched_Section.InsertedBy;
                dBcontext.Entry(searched_Section).CurrentValues.SetValues(Section);
                return dBcontext.SaveChanges();
            }

            catch (Exception)
            {
                return -2;
            }
        }


        //Function for EmployeeInformation Page - Showing list of Departments in DropDown  *
        public dynamic ShowSectionsForDropDownInEmpInfo(QCCircleProjectDBcontext dBcontext)
        {
            try
            {
                var section = dBcontext.Sections.Where(x => x.SectionActiveStatus == Utilities.ActiveStatus.Active)
                    .Select(x => new
                {
                    x.SectionName,
                    x.Id
                }).ToList();

                return section;
            }
            catch (Exception)
            {
                return null;
            }

        }
    }
}