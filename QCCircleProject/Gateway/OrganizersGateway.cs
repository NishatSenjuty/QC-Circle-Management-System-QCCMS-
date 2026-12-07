using QCCircleProject.Context;
using QCCircleProject.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace QCCircleProject.Gateway
{
    public class OrganizersGateway
    {

        //Function for Companies Page - Showing data on Company List Table in view *
        public dynamic ShowOrganizers(QCCircleProjectDBcontext dBcontext)
        {
            try
            {
                var organizers = dBcontext.Organizers.OrderByDescending(c => c.Id)
                .Select(co => new
                {
                    co.Id,
                    co.OrganizerName,
                    co.Venue,
                    co.EventName,
                    co.EventDate,
                    co.OrganizerType,
                    co.ActiveStatus,
                    co.InsertedDateTime,
                    co.InsertedBy,
                    co.UpdatedDateTime,
                    co.UpdatedBy
                }).ToList();

                return organizers;
            }

            catch (Exception)
            {
                return null;
            }
        }

        public int SaveOrganizers(Organizer organizer, QCCircleProjectDBcontext dBcontext)
        {
            try
            {
                dBcontext.Organizers.Add(organizer);
                return dBcontext.SaveChanges();
            }
            catch
            {

                return -2;

            }
        }

        public int DeleteOrganizers(int Id, QCCircleProjectDBcontext dBcontext)
        {
            try
            {
                Organizer searched_org = dBcontext.Organizers.SingleOrDefault(c => c.Id == Id);

                if (searched_org == null)
                {
                    return -3;
                }
                dBcontext.Organizers.Remove(searched_org);
                return dBcontext.SaveChanges();

            }
            catch (Exception)
            {
                return -2;
            }
        }


        public int EditOrganizers(Organizer organizer, QCCircleProjectDBcontext dBcontext)
        {
            try
            {
                Organizer searched_org = dBcontext.Organizers.SingleOrDefault(c => c.Id == organizer.Id);

                if (searched_org == null)
                {
                    return -3;
                }

                dBcontext.Entry(searched_org).CurrentValues.SetValues(organizer);
                return dBcontext.SaveChanges();
            }

            catch (Exception)
            {
                return -2;
            }
        }


        public dynamic ShowOrganizersForDropDown(QCCircleProjectDBcontext dBcontext)
        {
            try
            {

                var orgs = dBcontext.Organizers
                                .Where(c => c.ActiveStatus == Utilities.ActiveStatus.Active)
                                .Select(co => new
                                {
                                    co.Id,
                                    co.OrganizerName,
                                    co.EventName,
                                    co.Venue,
                                    co.EventDate
                                })
                                .ToArray();

                return orgs;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}