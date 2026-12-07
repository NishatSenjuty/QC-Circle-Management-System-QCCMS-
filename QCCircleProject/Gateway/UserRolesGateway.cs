using QCCircleProject.Context;
using QCCircleProject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QCCircleProject.Gateway
{
    public class UserRolesGateway
    {

        //For User Function
        public dynamic GetAllUserRoleList(QCCircleProjectDBcontext DbContext)
        {
            try
            {
                return DbContext.UserRoles.OrderByDescending(ur => ur.UserRoleId).ToList();

            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}