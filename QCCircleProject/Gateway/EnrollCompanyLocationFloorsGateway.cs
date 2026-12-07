using QCCircleProject.Context;
using QCCircleProject.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace QCCircleProject.Gateway
{
    public class EnrollCompanyLocationFloorsGateway
    {
       // Function For User Page - Saving the data of the permission of Company, Location, Floor *

        public int SaveEnrollCompanyLocationFloor(EnrollCompanyLocationFloor enrollCompanyLocationFloor, QCCircleProjectDBcontext dbContext)
        {
            try
            {
                dbContext.EnrollCompanyLocationFloors.Add(enrollCompanyLocationFloor);
                return dbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                return -2;

            }
        }

        // Function For User Page - Deleting the data of the permission of Company, Location, Floor *

        public int DeleteExistEnrollCompanyLocationFloor(int userNo, QCCircleProjectDBcontext dbContext)
        {
            List<EnrollCompanyLocationFloor> enrollCompanyLocationFloors = dbContext.EnrollCompanyLocationFloors.Where(nt => nt.UserNo.Equals(userNo)).ToList();
            try
            {
                dbContext.EnrollCompanyLocationFloors.RemoveRange(enrollCompanyLocationFloors);
                return dbContext.SaveChanges();
            }
            catch (Exception)
            {
                return -2;

            }
        }

      

    }
}