using QCCircleProject.Utilities;
using System;
using System.Configuration;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Net.Mail;
using System.Runtime.Remoting.Lifetime;
using System.Web;

namespace QCCircleProject.Models
{
    public class User
    {
        [Key]
        public int UserNo { get; set; }

        [Required]
        [Column(TypeName = "nvarchar")]
        [MaxLength(255)]
        public string FullName { get; set; }

        [Required]
        [Column(TypeName = "nvarchar")]
        [MinLength(4)]
        [MaxLength(255)]
        [Index("UK_User_UserName", IsUnique = true)]
        public string UserName { get; set; }

        [Column(TypeName = "nvarchar")]
        [MaxLength(255)]
        public string Email { get; set; }

        [Column(TypeName = "nvarchar")]
        [MaxLength(20)]
        public string ContactNo { get; set; }

        [Index("FK_User_UserRoleId")]
        public int UserRoleId { get; set; }

        [Required]
        [Column(TypeName = "nvarchar(MAX)")]
        public string PassPhrase { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime AddedDateTime { get; set; } = TimeZone.CurrentTimeZone.ToLocalTime(DateTime.Now);
        public UserStatus UserStatus { get; set; } = UserStatus.active;
        public UserEmailStatus UserEmailStatus { get; set; } = UserEmailStatus.NotVerified;
        public int? InsertedBy { get; set; }
        [NotMapped]
        public int[] MenuList { get; set; }

        //navigation property
        [ForeignKey("UserRoleId")]
        public UserRole UserRole { get; set; }
        [ForeignKey("InsertedBy")]
        public List<User> InsertedByUser { get; set; }
        public List<EnrollCompanyLocationFloor> EnrollCompanyLocationFloors { get; set; }
        public List<EnrollMenu> EnrollMenus { get; set; }

        public int SendEmail(string email, string username, string verificationCode)
        {
            try
            {
                SmtpClient mySmtpClient = new SmtpClient(ConfigurationManager.AppSettings["SmtpHost"]);

                // set smtp-client with basicAuthentication
                mySmtpClient.UseDefaultCredentials = false;
                System.Net.NetworkCredential basicAuthenticationInfo = new
                   System.Net.NetworkCredential(
                       ConfigurationManager.AppSettings["SmtpUser"],
                       ConfigurationManager.AppSettings["SmtpPassword"]);
                mySmtpClient.Credentials = basicAuthenticationInfo;

                // add from,to mailaddresses
                MailAddress from = new MailAddress("no_reply@urmigroup.net", "Urmi Group");
                MailAddress to = new MailAddress(email, username);
                MailMessage myMail = new System.Net.Mail.MailMessage(from, to);

                // add ReplyTo
                //MailAddress replyTo = new MailAddress("mohammad.ishaque@urmigroup.net");
                //myMail.ReplyToList.Add(replyTo);

                // set subject and encoding
                myMail.Subject = "System Administrator - Standard Framework Project Setup";
                myMail.SubjectEncoding = System.Text.Encoding.UTF8;

                // set body-message and encoding
                //myMail.Body = "Hello <b>" + username+"</b><br>";
                //myMail.Body += "Your Booking System Verification Code<br>";
                //myMail.Body += "<b>123456</b>";
                string title = "Hello";
                string message = "You are currently banned from the system. You entered the invalid password many times.<br/>  Please contact the administrator.";
                //string message2 = "Please note, if you enter invalid password more than 2 times, you will be BANNED from the system.";
                string code = verificationCode;


                myMail.Body = CreateEmailBodyHtml(username, title, message, code);
                myMail.BodyEncoding = System.Text.Encoding.UTF8;
                // text or html
                myMail.IsBodyHtml = true;

                mySmtpClient.Send(myMail);

                return 1;
            }
            catch (Exception ex)
            {
                return -1;
                //throw ex;
            }
        }

        public string CreateEmailBodyHtml(string userName, string title, string message, string code)
        {
            string body = "<!doctype html><html lang='en-US'>" +
                "<head>" +
                "<meta content='text/html; charset=utf-8' http-equiv='Content-Type' />" +
                "<title>Email Confirmation</title>" +
                "<meta name='description' content='Email Confirmation'>" +
                "<style type='text/css'>a:hover {text-decoration: underline !important;}" +
                "</style>" +
                "</head>" +

                "<body marginheight='0' topmargin='0' marginwidth='0' style='margin: 0px; background-color: #f2f3f8;' leftmargin='0'>" +
                //<!-- 100% body table -->
                "<table cellspacing='0' border='0' cellpadding='0' width='100%' bgcolor='#f2f3f8' style='@import url(https://fonts.googleapis.com/css?family=Rubik:300,400,500,700|Open+Sans:300,400,600,700); font-family: 'Open Sans', sans-serif;'>" +
                "<tr>" +
                    "<td>" +
                        "<table style='background-color: #f2f3f8; max-width:670px; margin:0 auto;' width='100%' border='0'align='center' cellpadding='0' cellspacing='0'>" +
                            "<tr>" +
                                "<td style='height:80px;'>&nbsp;</td>" +
                            "</tr>" +
                            "<tr>" +
                                "<td style='text-align:center;'>" +
                                    "<a href='#' title='logo' target='_blank'>" +
                                        "<img width='60' src='http://192.168.31.250:9090/Content/assets/images/logo/urmi_logo.png' title='logo' alt='logo'>" +
                                    "</a>" +
                                "</td>" +
                            "</tr>" +
                            "<tr>" +
                                "<td style='height:20px;'>&nbsp;</td>" +
                            "</tr>" +
                            "<tr>" +
                                "<td>" +
                                    "<table width='95%' border='0' align='center' cellpadding='0' cellspacing='0' style='max-width:670px; background:#fff; border-radius:3px; text-align:center;-webkit-box-shadow:0 6px 18px 0 rgba(0,0,0,.06);-moz-box-shadow:0 6px 18px 0 rgba(0,0,0,.06);box-shadow:0 6px 18px 0 rgba(0,0,0,.06);'>" +
                                        "<tr>" +
                                            "<td style='height:40px;'>&nbsp;</td>" +
                                        "</tr>" +
                                        "<tr>" +
                                            "<td style='padding:0 35px;'>" +
                                                "<h1 style='color:#1e1e2d; font-weight:500; margin:0;font-size:32px;font-family:'Rubik',sans-serif;'>Hello " + userName + "</h1>" +
                                                "<p style='font-size:15px; color:#455056; margin:8px 0 0; line-height:24px;'>" +
                                                    "<strong>" + message + "</strong>" +
                                                "</p>" +
                                                "<h1 style='background:#20e277;text-decoration:none !important; display:inline-block; font-weight:500; margin-top:24px; color:#fff;text-transform:uppercase; font-size:20px;padding:10px 24px;display:inline-block;border-radius:50px;'>" + code + "</h1>" +
                                                "<p style='font-size:15px; color:#455056; margin:8px 0 0; line-height:24px;'>" +
                                                    "<strong>Urmi Group, IT Team</strong>" +
                                                "</p>" +
                                             "</td>" +
                                         "</tr>" +
                                         "<tr>" +
                                            "<td style='height:40px;'>&nbsp;</td>" +
                                         "</tr>" +
                                    "</table>" +
                                "</td>" +
                             "</tr>" +
                             "<tr>" +
                                "<td style='height:20px;'>&nbsp;</td>" +
                             "</tr>" +
                             "<tr>" +
                                "<td style='text-align:center;'>" +
                                    "<p style='font-size:14px; color:rgba(69, 80, 86, 0.7411764705882353); line-height:18px; margin:0 0 0;'>&copy; <strong> Standard Framework Project Setup | Urmi Group </strong> </p>" +
                                "</td>" +
                             "</tr>" +
                             "<tr>" +
                                "<td style='height:80px;'>&nbsp;</td>" +
                             "</tr>" +
                        "</table>" +
                     "</td>" +
                 "</tr>" +
            "</table>" +
            "</body>" +
            "</html>";

            return body;

        }

        public int SendPasswordChangeEmail(string email, string username, string verificationCode)
        {
            try
            {
                SmtpClient mySmtpClient = new SmtpClient(ConfigurationManager.AppSettings["SmtpResetHost"]);

                //SmtpClient mySmtpClient = new SmtpClient("mail.urmigroup.net");
                //SmtpClient mySmtpClient = new SmtpClient("192.168.21.30");
                //SmtpClient mySmtpClient = new SmtpClient("203.82.196.20");

                // set smtp-client with basicAuthentication
                mySmtpClient.UseDefaultCredentials = false;
                System.Net.NetworkCredential basicAuthenticationInfo = new
                   System.Net.NetworkCredential(
                       ConfigurationManager.AppSettings["SmtpUser"],
                       ConfigurationManager.AppSettings["SmtpPassword"]);
                mySmtpClient.Credentials = basicAuthenticationInfo;

                // add from,to mailaddresses
                MailAddress from = new MailAddress("no_reply@urmigroup.net", "Urmi Group");
                MailAddress to = new MailAddress(email, username);
                MailMessage myMail = new System.Net.Mail.MailMessage(from, to);

                // add ReplyTo
                //MailAddress replyTo = new MailAddress("mohammad.ishaque@urmigroup.net");
                //myMail.ReplyToList.Add(replyTo);

                // set subject and encoding
                myMail.Subject = "Your System Password Change Verification Code";
                myMail.SubjectEncoding = System.Text.Encoding.UTF8;

                // set body-message and encoding
                //myMail.Body = "Hello <b>" + username+"</b><br>";
                //myMail.Body += "Your Booking System Verification Code<br>";
                //myMail.Body += "<b>123456</b>";
                string title = "Hello";
                string message = "Your System Password Change Verification Code";
                string code = verificationCode;


                myMail.Body = CreateEmailBodyHtml(username, title, message, code);
                myMail.BodyEncoding = System.Text.Encoding.UTF8;
                // text or html
                myMail.IsBodyHtml = true;

                mySmtpClient.Send(myMail);

                return 1;
            }
            catch (Exception ex)
            {
                return -1;
                //throw ex;
            }
        }

    }
}