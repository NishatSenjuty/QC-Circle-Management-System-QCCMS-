using QCCircleProject.Context;
using QCCircleProject.Gateway;
using QCCircleProject.Models;
using QCCircleProject.Utilities;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Web;
using System.Web.Mvc;

namespace QCCircleProject.Users.Controllers
{
    public class ForgotPasswordsController : Controller
    {
        private const int CodeLifetimeMinutes = 10;
        private const int MaxCodeAttempts = 5;
        private const int MaxCodeRequests = 3;
        private const int CodeRequestWindowMinutes = 15;

        // GET: ForgotPasswords
        [Route("acc/forgot_password")]
        public ActionResult FindYourAccount()
        {
            Session.Abandon();
            ViewBag.Sitekey = System.Web.Configuration.WebConfigurationManager.AppSettings["recaptchaSitekey"];
            return View("~/Users/Views/ForgotPasswords/FindYourAccount.cshtml");
        }


        [HttpPost]
        public JsonResult FindYourQCCircleProjectendMail(FormCollection loginCollection)
        {
            if (!IsCaptchaValid(loginCollection["response"]))
            {
                return Fail("Your response to the recaptcha appears to be invalid!");
            }

            string email = (loginCollection["Email"] ?? "").Trim();
            if (email.Length == 0)
            {
                return Fail("Please give the information properly.");
            }

            using (var dbContext = new QCCircleProjectDBcontext())
            {
                UsersGateway usersGateway = new UsersGateway();
                if (!usersGateway.IsExistsEmail(email, dbContext))
                {
                    return Fail("We couldn't find an account with that email address. Please try again with another email.");
                }

                var getUser = usersGateway.GetUserInfoByEmail(email, dbContext);
                if (getUser == null)
                {
                    return Fail("Invalid request detected!");
                }
                if (getUser.UserStatus != UserStatus.active)
                {
                    return Fail("Your account has been banned or deactivated. Please contact the administrator.");
                }

                int userNo = getUser.UserNo;
                DateTime windowStart = DateTime.Now.AddMinutes(-CodeRequestWindowMinutes);
                int recentRequests = dbContext.SessionHistories.Count(h => h.UserNo == userNo
                    && h.SessionType == "PassChange"
                    && h.CreatedDateTime >= windowStart);
                if (recentRequests >= MaxCodeRequests)
                {
                    return Fail("Too many code requests. Please try again later.");
                }

                // Count the request before sending, so failed sends are limited too
                SessionHistory mySessionHistory = new SessionHistory();
                mySessionHistory.UserNo = userNo;
                mySessionHistory.Browser = InputText.Limit(loginCollection["browser"], 55);
                mySessionHistory.OperatingSystem = InputText.Limit(loginCollection["operatingSystem"], 55);
                mySessionHistory.IPaddress = InputText.Limit(loginCollection["ipAddress"], 25);
                mySessionHistory.SessionType = "PassChange";
                if (new SessionHistoriesGateway().AddMySessionHistory(mySessionHistory, dbContext) <= 0)
                {
                    return Fail("Access is denied. Please try again later.");
                }

                string verificationCode = NewVerificationCode();
                if (new User().SendPasswordChangeEmail(email, email.Split('@')[0], verificationCode) <= 0)
                {
                    return Fail("The email could not be sent. Please try again later.");
                }

                MySession.Current.ResetUserNo = userNo;
                MySession.Current.Email = getUser.Email;
                MySession.Current.PasswordChangeVerificationCode = verificationCode;
                MySession.Current.PasswordChangeStatus = PasswordChangeStatus.NotVerified;
                MySession.Current.ResetExpiresAt = DateTime.Now.AddMinutes(CodeLifetimeMinutes);
                MySession.Current.ResetFailedAttempts = 0;

                return Json(new { error = false, url = "/acc/forgot_password_verify" }, JsonRequestBehavior.AllowGet);
            }
        }

        //
        [Route("acc/forgot_password_verify")]
        public ActionResult FindYourAccountVerify()
        {
            if (!HasPendingReset())
            {
                return Redirect("/acc/forgot_password");
            }
            ViewBag.Email = MySession.Current.Email;
            ViewBag.Sitekey = System.Web.Configuration.WebConfigurationManager.AppSettings["recaptchaSitekey"];
            return View("~/Users/Views/ForgotPasswords/FindYourAccountVerify.cshtml");
        }


        [HttpPost]
        public ActionResult ForgotPasswordVerify(FormCollection loginCollection)
        {
            if (!HasPendingReset())
            {
                // Code expired or never requested: start again
                return Json(new { error = false, url = "/acc/forgot_password" }, JsonRequestBehavior.AllowGet);
            }
            if (!IsCaptchaValid(loginCollection["response"]))
            {
                return Fail("Your response to the recaptcha appears to be invalid!");
            }

            string verificationCode = loginCollection["verificationCode"];
            if (string.IsNullOrEmpty(verificationCode))
            {
                return Fail("Please give the information properly.");
            }
            if (verificationCode != MySession.Current.PasswordChangeVerificationCode)
            {
                MySession.Current.ResetFailedAttempts++;
                if (MySession.Current.ResetFailedAttempts >= MaxCodeAttempts)
                {
                    ClearReset();
                    return Fail("Too many wrong attempts. Please request a new code.");
                }
                return Fail("The verification code you entered is incorrect.");
            }

            MySession.Current.PasswordChangeStatus = PasswordChangeStatus.Verified;
            return Json(new { error = false, url = "/acc/password_change" }, JsonRequestBehavior.AllowGet);
        }
        //
        [Route("acc/password_change")]
        public ActionResult PasswordChange()
        {
            if (!HasVerifiedReset())
            {
                return Redirect("/acc/forgot_password");
            }
            ViewBag.Sitekey = System.Web.Configuration.WebConfigurationManager.AppSettings["recaptchaSitekey"];
            return View("~/Users/Views/ForgotPasswords/PasswordChange.cshtml");
        }

        [HttpPost]
        public JsonResult UserPasswordChange(FormCollection loginCollection)
        {
            if (!HasVerifiedReset())
            {
                return Fail("Please verify the code sent to your email first.");
            }
            if (!IsCaptchaValid(loginCollection["response"]))
            {
                return Fail("Your response to the recaptcha appears to be invalid!");
            }

            string passPhrase = loginCollection["Password"];
            if (string.IsNullOrEmpty(passPhrase)
                || passPhrase.Length < 5
                || passPhrase != loginCollection["ConfirmPassword"])
            {
                return Fail("Please give the information properly.");
            }

            using (var dbContext = new QCCircleProjectDBcontext())
            {
                int userNo = MySession.Current.ResetUserNo;
                User user = dbContext.Users.SingleOrDefault(u => u.UserNo == userNo);
                if (user == null || user.UserStatus != UserStatus.active)
                {
                    return Fail("Error! Invalid request detected");
                }

                user.PassPhrase = new SecurePaswwordHasher().Hash(passPhrase);
                if (dbContext.SaveChanges() <= 0)
                {
                    return Fail("Password is not updated.");
                }
            }

            // End the reset session; the user signs in normally and gets the menu
            Session.Clear();
            Session.Abandon();
            return Json(new { error = false, url = "/admin/sign_in" }, JsonRequestBehavior.AllowGet);
        }

        private JsonResult Fail(string message)
        {
            return Json(new { error = true, message }, JsonRequestBehavior.AllowGet);
        }

        private static bool HasPendingReset()
        {
            return MySession.Current.ResetUserNo > 0
                && !string.IsNullOrEmpty(MySession.Current.PasswordChangeVerificationCode)
                && DateTime.Now <= MySession.Current.ResetExpiresAt;
        }

        private static bool HasVerifiedReset()
        {
            return HasPendingReset()
                && MySession.Current.PasswordChangeStatus == PasswordChangeStatus.Verified;
        }

        private static void ClearReset()
        {
            MySession.Current.ResetUserNo = 0;
            MySession.Current.PasswordChangeVerificationCode = null;
            MySession.Current.PasswordChangeStatus = PasswordChangeStatus.NotVerified;
        }

        private static string NewVerificationCode()
        {
            var bytes = new byte[4];
            using (var rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(bytes);
            }
            return (BitConverter.ToUInt32(bytes, 0) % 1000000).ToString("D6");
        }

        private static bool IsCaptchaValid(string response)
        {
            if (string.IsNullOrEmpty(response))
            {
                return false;
            }
            try
            {
                string secretKey = System.Web.Configuration.WebConfigurationManager.AppSettings["recaptchaSecretkey"];
                using (var client = new WebClient())
                {
                    var result = client.DownloadString(string.Format(
                        "https://www.google.com/recaptcha/api/siteverify?secret={0}&response={1}",
                        HttpUtility.UrlEncode(secretKey), HttpUtility.UrlEncode(response)));
                    return (bool)JObject.Parse(result).SelectToken("success");
                }
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
