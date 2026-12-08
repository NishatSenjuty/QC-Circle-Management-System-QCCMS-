using QCCircleProject.Context;
using QCCircleProject.Models;
using QCCircleProject.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.UI;
using System.Xml.Linq;

namespace QCCircleProject.Gateway
{
    public class CompititionGateway
    {
        public int AddCompitition(CompititionsMaster master, QCCircleProjectDBcontext dBcontext)
        {
            try
            {
                dBcontext.CompititionsMasters.Add(master);
                dBcontext.SaveChanges();
                return master.Id;
            }
            catch { return -2; }
        }

        public int AddCompititionDet(CompititionDetails compititionDetails, QCCircleProjectDBcontext dBcontext)
        {
            try
            {
                dBcontext.CompititionDetailses.Add(compititionDetails);
                return 1;
            }
            catch
            {
                return -2;
            }
        }


        public dynamic ShowCompitition(int OrganizerId,
                                        int CompitionActiveStatus,
                                          int limit,
                                          QCCircleProjectDBcontext dBcontext)
        {
            try
            {
                var query = dBcontext.CompititionsMasters.OrderByDescending(lo => lo.Id)
                      .Where(x => x.OrganizerId == OrganizerId || OrganizerId == -1)
                      .Where(x => x.CompitionActiveStatus == (ActiveStatus)CompitionActiveStatus || CompitionActiveStatus == -1)
                      .Where(Mch => Mch.CompitionActiveStatus != ActiveStatus.IsDelete);

                    if (limit > 0)
                    {
                        query = query.Take(limit);
                    }

                    var compititions = query
                     .Select(co => new
                 {
                     co.Id,
                     co.OrganizerId,
                     co.Organizer.OrganizerName,
                     co.Organizer.Venue,
                     co.Organizer.EventName,
                     co.Organizer.EventDate,
                     co.CompitionActiveStatus,
                     co.Information,
                     co.Remarks,
                     co.InsertedDateTime,
                     co.InsertedBy,
                     co.UpdatedDateTime,
                     co.UpdatedBy,

                     totissue = dBcontext.CompititionDetailses
                                 .Where(n => n.CompititionMasterId == co.Id)
                                 .Select(co1 => new
                                 {
                                     co1.Id,
                                     co1.TeamId,
                                     co1.CompanyId,
                                     co1.CompititionMasterId,
                                     co1.Position,
                                     co1.Remarks
                                 }).ToList(),

                 }).ToList();

                return compititions;
            }

            catch (Exception)
            {
                return null;
            }
        }


        public int DeleteCompitition(int Id, QCCircleProjectDBcontext dBcontext)
        {
            try
            {
                CompititionsMaster searched_compitition = dBcontext.CompititionsMasters.SingleOrDefault(c => c.Id == Id);

                if (searched_compitition == null)
                {
                    return -3;
                }

                searched_compitition.CompitionActiveStatus = ActiveStatus.IsDelete;

                dBcontext.Entry(searched_compitition).CurrentValues.SetValues(searched_compitition);

                return dBcontext.SaveChanges();

            }
            catch (Exception)
            {
                return -2;
            }
        }


        public int UpdateRequisition(CompititionsMaster compititionsMaster, QCCircleProjectDBcontext dBcontext)
        {
            try
            {
                CompititionsMaster searched_req = dBcontext.CompititionsMasters.SingleOrDefault(c => c.Id == compititionsMaster.Id);

                if (searched_req == null)
                {
                    return -3;
                }

                compititionsMaster.InsertedBy = searched_req.InsertedBy;
                compititionsMaster.InsertedDateTime = searched_req.InsertedDateTime;
                compititionsMaster.CompititionDetailses = null;

                dBcontext.Entry(searched_req).CurrentValues.SetValues(compititionsMaster);
                return dBcontext.SaveChanges();
            }
            catch (Exception)
            {
                return -2;
            }
        }
    }
}