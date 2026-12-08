using QCCircleProject.Context;
using QCCircleProject.Models;
using QCCircleProject.Utilities;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace QCCircleProject.Gateway
{
    public class UsersGateway
    {
        //For QCCircleProject function - checks if the username is valid *
        public bool IsExistsUserName(string userName, QCCircleProjectDBcontext DbContext)
        {
            try
            {
                User user = DbContext.Users.Where(b => b.UserName.Equals(userName)).FirstOrDefault();
                if (user != null)
                {
                    return true;
                }
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        //For QCCircleProject function - checks if the user is active *
        public bool IsActiveUser(string username, QCCircleProjectDBcontext DbContext)
        {
            try
            {
                User result = DbContext.Users.SingleOrDefault(u => u.UserName == username && u.UserStatus == Utilities.UserStatus.active);
                if (result == null) 
                { 
                return false;
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        //For QCCircleProject function - to get the Hashpassword against one username *
        public string GetHashedPasswordByUsername(string username, QCCircleProjectDBcontext DbContext)
        {
            try
            {
                string result = DbContext.Users.Where(u => u.UserName == username).Select(u => u.PassPhrase).SingleOrDefault();
                return result;
            }
            catch (Exception)
            {
                return null;
            }
        }

        //For QCCircleProject function - to get the User  against one username *

        public dynamic GetUserInfoByUsername(string username, QCCircleProjectDBcontext DbContext)
        {
            try
            {
                var result = DbContext.Users.Where(u => u.UserName == username).Select( u => new
                { 
                 u.UserNo,
                    u.FullName,
                    u.UserName,
                    u.ContactNo,
                    u.Email,
                    u.UserRoleId,
                    u.UserRole.UserRoleTitle,
                    u.UserStatus,

                    CompaniesId = u.EnrollCompanyLocationFloors.Select(ecl => ecl.CompanyId).Distinct(),
                    LocationsId = u.EnrollCompanyLocationFloors.Select(ecl => ecl.LocationId).Distinct(),
                    FloorsId = u.EnrollCompanyLocationFloors.Select(ecl => ecl.FloorId).Distinct(),

                    MenuItemShortName = u.EnrollMenus.Select(em => em.MenuItem.MenuItemShortName),
                    NabList = u.EnrollMenus.Select(em => em.MenuItem.MenuItemShortName),
                    EnrollMenus = u.EnrollMenus.Select(em => new
                    {
                        em.MenuItem.MenuItemShortName,
                        em.MenuItem.MenuItemId,
                        em.MenuItem.MenuItemName,
                        em.MenuItem.MenuCategoryId,
                        em.MenuItem.MenuCategory.MenuCategoryTitle
                    }),

                    u.AddedDateTime
                }).SingleOrDefault();

                return result;
            }
            catch (Exception)
            {
                return null;
            }
        }

        //For User function - Show User on grid *
        public dynamic GetAllUsers(int limit, int companyId, int locationId, int floorId, string userName, int uRoleId, int page, QCCircleProjectDBcontext DbContext)
        {
            try
            {
                var users = DbContext.Users
                       .OrderByDescending(t => t.UserNo)
                       .Where(u => u.UserRoleId == uRoleId || uRoleId == -1)
                       .Where(u => u.UserName == userName || userName == "")
                       .Where(u => u.EnrollCompanyLocationFloors.Any(x => x.CompanyId == companyId) || companyId == -1)
                       .Where(u => u.EnrollCompanyLocationFloors.Any(x => x.LocationId == locationId) || locationId == -1)
                       .Where(u => u.EnrollCompanyLocationFloors.Any(x => x.FloorId == floorId) || floorId == -1)
                       .Include(b => b.UserRole)
                       .Include(b => b.EnrollMenus)
                       .Include(b => b.EnrollCompanyLocationFloors)
                       .Skip((page - 1) * limit)
                       .Take(limit)
                       .Select(u => new
                       {
                           u.UserNo,
                           u.FullName,
                           u.UserName,
                           u.ContactNo,
                           u.Email,
                           u.UserRoleId,
                           u.UserRole.UserRoleTitle,
                           u.UserStatus,
                           EnrollMenus = u.EnrollMenus.
                                        Select(em => new
                                        {
                                            em.MenuItem.MenuItemId,
                                            em.MenuItem.MenuItemName,
                                            em.MenuItem.MenuItemShortName,
                                            em.MenuItem.MenuCategoryId,
                                            em.MenuItem.MenuCategory.MenuCategoryTitle
                                        }),
                           u.AddedDateTime,
                           CompanyLocationFloors = u.EnrollCompanyLocationFloors.Select(ec => new
                           {
                               ec.CompanyId,
                               ec.Company.CompanyName,
                               ec.Company.CompanyShortName,
                               ec.LocationId,
                               ec.Location.LocationName,
                               ec.FloorId,
                               ec.Floor.FloorName
                           })
                       })
                       .ToList();
                return users;
            }
            catch (Exception)
            {
                return null;
            }
        }

        //For User function - Saving New User in database *
        public int SaveUser(User user, QCCircleProjectDBcontext DbContext)
        {
            try
            {
                DbContext.Users.Add(user);
                int rowAffected = DbContext.SaveChanges();
                if (rowAffected > 0)
                {
                    return user.UserNo;
                }
                return -3;
            }
            catch (Exception)
            {
                return -2;
            }
        }

        //For User function - checks if the User No is valid *
        public bool IsExistsUserNo(int UserNo, QCCircleProjectDBcontext DbContext)
        {
            try
            {
                User user = DbContext.Users.Where(b => b.UserNo.Equals(UserNo)).FirstOrDefault();
                if (user != null)
                {
                    return true;
                }
                return false;

            }
            catch (Exception)
            {
                return false;
            }
        }

        //For Forget Password page - checks if the User email is valid *
        public bool IsExistsEmail(string email, QCCircleProjectDBcontext db)
        {
            try
            {
                User user = db.Users.Where(b => b.Email.Equals(email)).FirstOrDefault();
                if (user != null)
                {
                    return true;
                }
                return false;

            }
            catch (Exception)
            {
                return false;
            }
        }
        //For User function - Edit and Update a User Info *
        public int UpdateUser(User user, QCCircleProjectDBcontext DbContext)
        {
            try
            {
                User currentUser = DbContext.Users.Find(user.UserNo);

                currentUser.FullName = user.FullName;
                currentUser.Email = user.Email;
                currentUser.ContactNo = user.ContactNo;
                currentUser.UserRoleId = user.UserRoleId;

                // A reactivated user starts again with no failed login attempts
                if (user.UserStatus == UserStatus.active && currentUser.UserStatus != UserStatus.active)
                {
                    var oldAttempts = DbContext.LoginAttempt.Where(a => a.UserNo == user.UserNo).ToList();
                    DbContext.LoginAttempt.RemoveRange(oldAttempts);
                }
                currentUser.UserStatus = user.UserStatus;

                DbContext.Entry(currentUser).State = EntityState.Modified;

                int rowAffected = DbContext.SaveChanges();
                if (rowAffected > 0)
                {
                    return user.UserNo;
                }
                return -2;
            }
            catch (Exception)
            {
                return -2;
            }
        }

        public dynamic GetUserInfoByEmail(string email, QCCircleProjectDBcontext dbContext)
        {
            try
            {
                var result = dbContext.Users.Where(u => u.Email == email)
                                            .Select(u => new
                                            {
                                                u.UserNo,
                                                u.FullName,
                                                u.UserName,
                                                u.ContactNo,
                                                u.Email,
                                                u.UserRoleId,
                                                u.UserRole.UserRoleTitle,
                                                u.UserStatus,
                                                u.UserEmailStatus,
                                                u.AddedDateTime
                                            }).SingleOrDefault();
                return result;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public int UpdateUserEmailStatusSetActive(int userNo, QCCircleProjectDBcontext dbContext)
        {
            try
            {
                User result = dbContext.Users.SingleOrDefault(u => u.UserNo == userNo);
                if (result == null)
                {
                    return -3;
                }
                result.UserEmailStatus = UserEmailStatus.Verified;
                return dbContext.SaveChanges();
            }
            catch (Exception)
            {
                return -2;
            }
        }

    }
}