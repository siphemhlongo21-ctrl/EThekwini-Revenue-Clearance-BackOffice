//using C8.eServices.Mvc.DataAccessLayer;
using RCS_BackOffice.Models.CesarModels;
using RCS_BackOffice.Models.IRCAMDBModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using RCS_BackOffice.Models;

namespace RCS_BackOffice.Mvc.Models
{
    public class RCSEmail
    {
        private IRCAMEntities db = new IRCAMEntities();
        private CesarEntities core = new CesarEntities();

        public void GenerateEmail(string recipientName, string recipientEmail, string subject, string departmentName, string referenceId, string stts)
        {
            try
            {

                //TODO: Change to class keys
                var emailApplication = db.AppSettings.FirstOrDefault(a => a.Key == "key_mr_application");
                var emailTemplate = db.AppSettings.FirstOrDefault(a => a.Key == "key_department_approval_template");
                var emailAccount = db.AppSettings.FirstOrDefault(a => a.Key == "key_mr_email_account");

                if (emailApplication == null) throw new Exception("Invalid or missing email application.");

                if (emailAccount != null && emailTemplate != null)
                {
                    var emailBody = emailTemplate.Value;
                    emailBody = emailBody.Replace("#NAME#", recipientName);
                    emailBody = emailBody.Replace("#RCANO#", referenceId);
                    emailBody = emailBody.Replace("#Department#", departmentName);
                    emailBody = emailBody.Replace("#DStatus#", stts);


                    var email = new tb_EmailQueue
                    {
                        ApplicationId = Convert.ToInt32(emailApplication.Value),
                        QueueDateTime = DateTime.Now,
                        EmailAccountId = Convert.ToInt32(emailAccount.Value),
                        ToList = recipientEmail,
                        CcList = null,
                        BccList = null,
                        Subject = subject,
                        Body = emailBody,
                        IsHtml = true,
                        FailureCount = 0,
                        ReferenceId = referenceId,
                        HasAttachments = false
                    };
                    //core.Entry(email).State = EntityState.Added;
                    core.tb_EmailQueue.Add(email);
                  
                    core.SaveChanges();
                }


            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        internal void GenerateReseteEmail(string VolNo, string recipientEmail, string subject, string Aname, string fulURL)
        {
            try
            {

                //TODO: Change to class keys
                var emailApplication = db.AppSettings.FirstOrDefault(a => a.Key == "key_mr_application");
                var emailTemplate = db.AppSettings.FirstOrDefault(a => a.Key == "key_resetpassword_app_template");
                var emailAccount = db.AppSettings.FirstOrDefault(a => a.Key == "key_mr_email_account");

                if (emailApplication == null) throw new Exception("Invalid or missing email application.");

                if (emailAccount != null && emailTemplate != null)
                {
                    var emailBody = emailTemplate.Value;
                    emailBody = emailBody.Replace("#NAME#", Aname);
                    emailBody = emailBody.Replace("#LINK", fulURL);


                    var email = new tb_EmailQueue
                    {
                        ApplicationId = Convert.ToInt32(emailApplication.Value),
                        QueueDateTime = DateTime.Now,
                        EmailAccountId = Convert.ToInt32(emailAccount.Value),
                        ToList = recipientEmail,
                        CcList = null,
                        BccList = null,
                        Subject = subject,
                        Body = emailBody,
                        IsHtml = true,
                        FailureCount = 0,
                        ReferenceId = VolNo,
                        HasAttachments = false
                    };
                    //core.Entry(email).State = EntityState.Added;
                    core.tb_EmailQueue.Add(email);
                    core.SaveChanges();
                }


            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        internal void AttVerifyEmail(string rateNumber, string recipientReEmail, string subject, string attname, string link)
        {
            try
            {

                //TODO: Change to class keys
                var emailApplication = db.AppSettings.FirstOrDefault(a => a.Key == "key_mr_application");
                var emailTemplate = db.AppSettings.FirstOrDefault(a => a.Key == "key_verifyemal_attorney");
                var emailAccount = db.AppSettings.FirstOrDefault(a => a.Key == "key_mr_email_account");

                if (emailApplication == null) throw new Exception("Invalid or missing email application.");

                if (emailAccount != null && emailTemplate != null)
                {
                    var emailBody = emailTemplate.Value;
                    emailBody = emailBody.Replace("#NAME#", attname);
                    emailBody = emailBody.Replace("#LINK", link);


                    var email = new tb_EmailQueue
                    {
                        ApplicationId = Convert.ToInt32(emailApplication.Value),
                        QueueDateTime = DateTime.Now,
                        EmailAccountId = Convert.ToInt32(emailAccount.Value),
                        ToList = recipientReEmail,
                        CcList = null,
                        BccList = null,
                        Subject = subject,
                        Body = emailBody,
                        IsHtml = true,
                        FailureCount = 0,
                        ReferenceId = rateNumber,
                        HasAttachments = false
                    };
                    //core.Entry(email).State = EntityState.Added;
                    core.tb_EmailQueue.Add(email);
                    core.SaveChanges();
                }


            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        internal void GenerateAttorneyEmail(string rateNumber, string recipientEmail, string subject, string aname, string aemail)
        {
            try
            {

                //TODO: Change to class keys
                var emailApplication = db.AppSettings.FirstOrDefault(a => a.Key == "key_mr_application");
                var emailTemplate = db.AppSettings.FirstOrDefault(a => a.Key == "key_valuationerror_att_template");
                var emailAccount = db.AppSettings.FirstOrDefault(a => a.Key == "key_mr_email_account");

                if (emailApplication == null) throw new Exception("Invalid or missing email application.");

                if (emailAccount != null && emailTemplate != null)
                {
                    var emailBody = emailTemplate.Value;
                    emailBody = emailBody.Replace("#Name#", aname);
                    emailBody = emailBody.Replace("#RTN#", rateNumber);
                    //emailBody = emailBody.Replace("#volNo#", VolNo);


                    var email = new tb_EmailQueue
                    {
                        ApplicationId = Convert.ToInt32(emailApplication.Value),
                        QueueDateTime = DateTime.Now,
                        EmailAccountId = Convert.ToInt32(emailAccount.Value),
                        ToList = recipientEmail,
                        CcList = null,
                        BccList = null,
                        Subject = subject,
                        Body = emailBody,
                        IsHtml = true,
                        FailureCount = 0,
                        ReferenceId = rateNumber,
                        HasAttachments = false
                    };
                    //core.Entry(email).State = EntityState.Added;
                    core.tb_EmailQueue.Add(email);
                    core.SaveChanges();
                }


            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        internal void Withdraw(string applicationnumber, string recipientEmail, string subject, string aname, string clerkname, string status)
        {
            try
            {

                //TODO: Change to class keys
                var emailApplication = db.AppSettings.FirstOrDefault(a => a.Key == "key_mr_application");
                var emailTemplate = db.AppSettings.FirstOrDefault(a => a.Key == "key_withdraw_app_template");
                var emailAccount = db.AppSettings.FirstOrDefault(a => a.Key == "key_mr_email_account");

                if (emailApplication == null) throw new Exception("Invalid or missing email application.");

                if (emailAccount != null && emailTemplate != null)
                {
                    var emailBody = emailTemplate.Value;
                    emailBody = emailBody.Replace("#NAME#", aname);
                    emailBody = emailBody.Replace("#PCNAME#", clerkname);
                    emailBody = emailBody.Replace("#STATUS#", status);
                    emailBody = emailBody.Replace("#RCANO#", applicationnumber);
                    //emailBody = emailBody.Replace("#volNo#", VolNo);


                    var email = new tb_EmailQueue
                    {
                        ApplicationId = Convert.ToInt32(emailApplication.Value),
                        QueueDateTime = DateTime.Now,
                        EmailAccountId = Convert.ToInt32(emailAccount.Value),
                        ToList = recipientEmail,
                        CcList = null,
                        BccList = null,
                        Subject = subject,
                        Body = emailBody,
                        IsHtml = true,
                        FailureCount = 0,
                        ReferenceId = applicationnumber,
                        HasAttachments = false
                    };
                    //core.Entry(email).State = EntityState.Added;
                    core.tb_EmailQueue.Add(email);
                    core.SaveChanges();
                }


            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void GenerateVolNumberEmail(string VolNo, string recipientEmail, string subject, string Aname, string Aemail)
        {
            try
            {

                //TODO: Change to class keys
                var emailApplication = db.AppSettings.FirstOrDefault(a => a.Key == "key_mr_application");
                var emailTemplate = db.AppSettings.FirstOrDefault(a => a.Key == "key_volumenumber_template");
                var emailAccount = db.AppSettings.FirstOrDefault(a => a.Key == "key_mr_email_account");

                if (emailApplication == null) throw new Exception("Invalid or missing email application.");

                if (emailAccount != null && emailTemplate != null)
                {
                    var emailBody = emailTemplate.Value;
                    emailBody = emailBody.Replace("#Name#", Aname);
                    emailBody = emailBody.Replace("#Email#", Aemail);
                    emailBody = emailBody.Replace("#volNo#", VolNo);


                    var email = new tb_EmailQueue
                    {
                        ApplicationId = Convert.ToInt32(emailApplication.Value),
                        QueueDateTime = DateTime.Now,
                        EmailAccountId = Convert.ToInt32(emailAccount.Value),
                        ToList = recipientEmail,
                        CcList = null,
                        BccList = null,
                        Subject = subject,
                        Body = emailBody,
                        IsHtml = true,
                        FailureCount = 0,
                        ReferenceId = VolNo,
                        HasAttachments = false
                    };
                    //core.Entry(email).State = EntityState.Added;
                    core.tb_EmailQueue.Add(email);
                    core.SaveChanges();
                }


            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void GenerateBackOfficeNewUserEmail(string VolNo, string recipientEmail, string subject, string Aname, string fulURL, string Password)
        {
            try
            {

                //TODO: Change to class keys
                var emailApplication = db.AppSettings.FirstOrDefault(a => a.Key == "key_mr_application");
                var emailTemplate = db.AppSettings.FirstOrDefault(a => a.Key == "key_send_backoffice_new_user_email");
                var emailAccount = db.AppSettings.FirstOrDefault(a => a.Key == "key_mr_email_account");

                if (emailApplication == null) throw new Exception("Invalid or missing email application.");

                if (emailAccount != null && emailTemplate != null)
                {
                    var emailBody = emailTemplate.Value;
                    emailBody = emailBody.Replace("#NAME#", Aname);
                    emailBody = emailBody.Replace("#LINK#", fulURL);
                    emailBody = emailBody.Replace( "#Password", Password);



                    var email = new tb_EmailQueue
                    {
                        ApplicationId = Convert.ToInt32(emailApplication.Value),
                        QueueDateTime = DateTime.Now,
                        EmailAccountId = Convert.ToInt32(emailAccount.Value),
                        ToList = recipientEmail,
                        CcList = null,
                        BccList = null,
                        Subject = subject,
                        Body = emailBody,
                        IsHtml = true,
                        FailureCount = 0,
                        ReferenceId = VolNo,
                        HasAttachments = false
                    };
                    //core.Entry(email).State = EntityState.Added;
                    core.tb_EmailQueue.Add(email);
                    core.SaveChanges();
                }


            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void GeneretaVeriefiedAttorneyEmail(string VolNo, string recipientEmail, string subject,  string fulURL)
        {
            try
            {

                //TODO: Change to class keys
                var emailApplication = db.AppSettings.FirstOrDefault(a => a.Key == "key_mr_application");
                var emailTemplate = db.AppSettings.FirstOrDefault(a => a.Key == "key_send_verified_attonry_email");
                var emailAccount = db.AppSettings.FirstOrDefault(a => a.Key == "key_mr_email_account");

                if (emailApplication == null) throw new Exception("Invalid or missing email application.");

                if (emailAccount != null && emailTemplate != null)
                {
                    var emailBody = emailTemplate.Value;
                    emailBody = emailBody.Replace("#NAME#", VolNo);
                    emailBody = emailBody.Replace("#LINK#", fulURL);



                    var email = new tb_EmailQueue
                    {
                        ApplicationId = Convert.ToInt32(emailApplication.Value),
                        QueueDateTime = DateTime.Now,
                        EmailAccountId = Convert.ToInt32(emailAccount.Value),
                        ToList = recipientEmail,
                        CcList = null,
                        BccList = null,
                        Subject = subject,
                        Body = emailBody,
                        IsHtml = true,
                        FailureCount = 0,
                        ReferenceId = VolNo,
                        HasAttachments = false
                    };
                    //core.Entry(email).State = EntityState.Added;
                    core.tb_EmailQueue.Add(email);
                    core.SaveChanges();
                }


            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void GeneretaAttorneyQueryEmail(string VolNo, string recipientEmail, string subject, string fulURL, string appno)
        {
            try
            {

                //TODO: Change to class keys
                var emailApplication = db.AppSettings.FirstOrDefault(a => a.Key == "key_mr_application");
                var emailTemplate = db.AppSettings.FirstOrDefault(a => a.Key == "key_send_query_resolved_email");
                var emailAccount = db.AppSettings.FirstOrDefault(a => a.Key == "key_mr_email_account");

                if (emailApplication == null) throw new Exception("Invalid or missing email application.");

                if (emailAccount != null && emailTemplate != null)
                {
                    var emailBody = emailTemplate.Value;
                    emailBody = emailBody.Replace("#NAME#", VolNo);
                    emailBody = emailBody.Replace("#LINK#", fulURL);
                    emailBody= emailBody.Replace("#APP#",appno);



                    var email = new tb_EmailQueue
                    {
                        ApplicationId = Convert.ToInt32(emailApplication.Value),
                        QueueDateTime = DateTime.Now,
                        EmailAccountId = Convert.ToInt32(emailAccount.Value),
                        ToList = recipientEmail,
                        CcList = null,
                        BccList = null,
                        Subject = subject,
                        Body = emailBody,
                        IsHtml = true,
                        FailureCount = 0,
                        ReferenceId = VolNo,
                        HasAttachments = false
                    };
                    //core.Entry(email).State = EntityState.Added;
                    core.tb_EmailQueue.Add(email);
                    core.SaveChanges();
                }


            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void GenerateFirmDeclineEmail(string VolNo, string recipientEmail, string subject, string Aname)
        {
            try
            {

                //TODO: Change to class keys
                var emailApplication = db.AppSettings.FirstOrDefault(a => a.Key == "key_mr_application");
                var emailTemplate = db.AppSettings.FirstOrDefault(a => a.Key == "key_send_decline_lawfirm");
                var emailAccount = db.AppSettings.FirstOrDefault(a => a.Key == "key_mr_email_account");

                if (emailApplication == null) throw new Exception("Invalid or missing email application.");

                if (emailAccount != null && emailTemplate != null)
                {
                    var emailBody = emailTemplate.Value;
                    emailBody = emailBody.Replace("#NAME#", VolNo);
                    emailBody = emailBody.Replace("#BODY#", Aname);



                    var email = new tb_EmailQueue
                    {
                        ApplicationId = Convert.ToInt32(emailApplication.Value),
                        QueueDateTime = DateTime.Now,
                        EmailAccountId = Convert.ToInt32(emailAccount.Value),
                        ToList = recipientEmail,
                        CcList = null,
                        BccList = null,
                        Subject = subject,
                        Body = emailBody,
                        IsHtml = true,
                        FailureCount = 0,
                        ReferenceId = VolNo,
                        HasAttachments = false
                    };
                    //core.Entry(email).State = EntityState.Added;
                    core.tb_EmailQueue.Add(email);
                    core.SaveChanges();
                }


            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public List<string> ExtractEmails(string text)
        {
            List<string> emailList = new List<string>();
            const string MatchEmailPattern =
           @"(([\w-]+\.)+[\w-]+|([a-zA-Z]{1}|[\w-]{2,}))@"
           + @"((([0-1]?[0-9]{1,2}|25[0-5]|2[0-4][0-9])\.([0-1]?[0-9]{1,2}|25[0-5]|2[0-4][0-9])\."
             + @"([0-1]?[0-9]{1,2}|25[0-5]|2[0-4][0-9])\.([0-1]?[0-9]{1,2}|25[0-5]|2[0-4][0-9])){1}|"
           + @"([a-zA-Z]+[\w-]+\.)+[a-zA-Z]{2,4})";
            Regex rx = new Regex(MatchEmailPattern, RegexOptions.Compiled | RegexOptions.IgnoreCase);
            // Find matches.
            MatchCollection matches = rx.Matches(text);
            // Report the number of matches found.
            int noOfMatches = matches.Count;
            // Report on each match.

            foreach (Match match in matches)
            {
                emailList.Add(match.Value.ToString());
            }
            return emailList;
        }
    }
}