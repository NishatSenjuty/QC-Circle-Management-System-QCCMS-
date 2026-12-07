using QCCircleProject.Context;
using QCCircleProject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QCCircleProject.Gateway
{
    public class EnrollMenusGateway
    {
        public int SaveEnrollMenu(EnrollMenu enrollMenu, QCCircleProjectDBcontext dbContext)
        {
            try
            {
                dbContext.EnrollMenus.Add(enrollMenu);
                return dbContext.SaveChanges();
            }
            catch (Exception)
            {
                return -2;

            }
        }

        public int DeleteExistEnrollMenu(int userNo, QCCircleProjectDBcontext dbContext)
        {
            List<EnrollMenu> enrollMenus = dbContext.EnrollMenus.Where(nt => nt.UserNo.Equals(userNo)).ToList();
            try
            {
                dbContext.EnrollMenus.RemoveRange(enrollMenus);
                return dbContext.SaveChanges();
            }
            catch (Exception)
            {
                return -2;

            }
        }
    }
}