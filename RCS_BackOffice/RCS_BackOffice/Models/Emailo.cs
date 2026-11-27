using RCS_BackOffice.Models.CesarModels;
using RCS_BackOffice.Models.IRCAMDBModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RCS_BackOffice.Mvc.Models
{
    public class Emailo
    {
        private IRCAMEntities db = new IRCAMEntities();
        private CesarEntities core = new CesarEntities();

        public void ApplicationFee(string recipientName, string recipientEmail, string appnumber, string payinslip)
        {
            try
            {

                //TODO: Change to class keys
                var emailApplication = db.AppSettings.FirstOrDefault(a => a.Key == "key_mr_application");
                var emailTemplate = db.AppSettings.FirstOrDefault(a => a.Key == "key_ApplicationFee");
                var emailAccount = db.AppSettings.FirstOrDefault(a => a.Key == "key_mr_email_account");
                var subject = db.AppSettings.FirstOrDefault(a => a.Key == "key_ApplicationFee_Subject");

                if (emailApplication == null) throw new Exception("Invalid or missing email application.");

                if (emailAccount != null && emailTemplate != null)
                {
                    var emailBody = emailTemplate.Value;
                    emailBody = emailBody.Replace("#pname#", recipientName);
                    emailBody = emailBody.Replace("#pappname#", appnumber);
                    emailBody = emailBody.Replace("#ppayslip#", payinslip);
                    emailBody = emailBody.Replace("#ppayslips#", payinslip);


                    var email = new tb_EmailQueue
                    {
                        ApplicationId = Convert.ToInt32(emailApplication.Value),
                        QueueDateTime = DateTime.Now,
                        EmailAccountId = Convert.ToInt32(emailAccount.Value),
                        ToList = recipientEmail,
                        CcList = null,
                        BccList = null,
                        Subject = subject.Value,
                        Body = emailBody,
                        IsHtml = true,
                        FailureCount = 0,
                        ReferenceId = "RCSV001",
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
    }
}