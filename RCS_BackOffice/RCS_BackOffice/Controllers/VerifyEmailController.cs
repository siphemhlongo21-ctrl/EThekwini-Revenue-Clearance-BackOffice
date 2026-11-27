using RCS_BackOffice.Keys;
using RCS_BackOffice.Models;
using RCS_BackOffice.Models.IRCAMDBModels;
using RCS_BackOffice.Mvc.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Mvc;


namespace RCS_BackOffice.Controllers
{
    public class VerifyEmailController : Controller
    {
        // GET: VerifyEmail
        public ActionResult Index(string u)
        {
            IRCAMEntities ctx = new IRCAMEntities();
            var response = ctx.sub_users.FirstOrDefault(x => x.Guid.Equals(u));

            if (response != null)
            {
                response.email_verified = "1";
                ctx.Entry(response).State = EntityState.Modified;
                ctx.SaveChanges();

                var checkTime = ctx.EmailValidations.FirstOrDefault(o => o.guid.Equals(u));
                if (checkTime != null)
                {
                    string resetTime = DateTime.Now.ToString("HH:mm:ss", System.Globalization.DateTimeFormatInfo.InvariantInfo);
                    DateTime nowTime = DateTime.Parse(resetTime, System.Globalization.CultureInfo.CurrentCulture);
                    DateTime setTime = DateTime.Parse(checkTime.validTimeSent, System.Globalization.CultureInfo.CurrentCulture);

                    int value = DateTime.Compare(nowTime, setTime);
                    if (value != 0)
                    {
                        ViewBag.GUID = u;
                    }
                    else
                    {

                        Models.IRCAMDBModels.AppSetting RCSBaseURL = new Models.IRCAMDBModels.AppSetting();
                        Models.IRCAMDBModels.AppSetting RCSVerifyEmail = new Models.IRCAMDBModels.AppSetting();
                        Models.IRCAMDBModels.AppSetting RCSResetPasswordExpiryTime = new Models.IRCAMDBModels.AppSetting();

                        var user = ctx.sub_users.FirstOrDefault(x => x.Guid.Equals(u));

                        if (user != null)
                        {
                            var email = user.sub_Email;

                            RCSResetPasswordExpiryTime = ctx.AppSettings.FirstOrDefault(o => o.Key == AppSettingKeys.RCSResetPasswordExpiryTime);
                            int waitingPeriod = Int16.Parse(RCSResetPasswordExpiryTime.Value);

                            string resetDate = DateTime.Now.ToString("yyyy/MM/dd");
                            string newresetTime = DateTime.Now.AddMinutes(waitingPeriod).ToString("HH:mm:ss", System.Globalization.DateTimeFormatInfo.InvariantInfo);

                            var emailcheck = ctx.EmailValidations.FirstOrDefault(o => o.emailAddress.Equals(user.sub_Email));
                            if (emailcheck != null)
                            {
                                emailcheck.validDateSent = resetDate;
                                emailcheck.validTimeSent = newresetTime;
                                ctx.Entry(emailcheck).State = EntityState.Modified;
                                var insertedRec = ctx.SaveChanges();

                                if (insertedRec > 0)
                                {

                                    RCSBaseURL = ctx.AppSettings.FirstOrDefault(o => o.Key == AppSettingKeys.RCSBaseURL);
                                    RCSVerifyEmail = ctx.AppSettings.FirstOrDefault(o => o.Key == AppSettingKeys.RCSVerifyEmail);

                                    var env = ConfigurationManager.AppSettings["RCSEnvironmentfullVerifyURL"];

                                    var fullVerifyURL = ctx.AppSettings.FirstOrDefault(o => o.Key == AppSettingKeys.PFacingVerifyEMail).Value;

                                    var guid = emailcheck.guid;
                                    var fullURI = String.Format("{0}?u={1}", env, guid);

                                    var attorneyName = String.Format("{0} {1}", response.sub_First, response.sub_Last);

                                    RCSEmail mail = new RCSEmail();
                                    mail.AttVerifyEmail("12345678090", email, "Verification", attorneyName, fullURI);

                                    TempData["Error"] = "Activation time limit reached! Please check your email inbox for new email.";

                                }
                            }
                        }

                        TempData["Error"] = "Activation time limit reached! Please check your email inbox for new email.";
                    }
                }



            }

            if (TempData["Error"] != null)
            {
                var rescode = TempData["Error"].ToString();

                ViewBag.Error = rescode;
            }

            if (TempData["response"] != null)
            {
                var rescode = TempData["response"].ToString();

                ViewBag.response = rescode;
            }

            if (TempData["Sent"] != null)
            {
                var rescode = TempData["Sent"].ToString();

                ViewBag.Sent = rescode;
            }

            ViewBag.GUID = u;

            return View();
        }

        public ActionResult DoResetPassword(ResetPassword model)
        {
            var encryptPassword = ComputeSha256Hash(model.NewPassword);

            IRCAMEntities ctx = new IRCAMEntities();

            var reco = ctx.sub_users.FirstOrDefault(x => x.Guid.Equals(model.GUID));
            if (reco != null)
            {
                reco.sub_Pass = encryptPassword;
                ctx.Entry(reco).State = EntityState.Modified;
                var insertedRec = ctx.SaveChanges();

                if (insertedRec > 0)
                {
                    var subUser = ctx.sub_users.FirstOrDefault(p => p.Guid.Equals(model.GUID));
                    if (subUser != null)
                    {
                        var lawCheck = "0";
                        if (checkFFC(subUser.sub_Fcc))
                        {
                            lawCheck = "1";
                        }

                        subUser.email_verified = "1";
                        subUser.lawCheck = lawCheck;
                        ctx.Entry(subUser).State = EntityState.Modified;
                        ctx.SaveChanges();
                    }

                    TempData["Sent"] = "Your password has been created";
                }
                else
                {
                    TempData["Error"] = "Something went wrong. Please try again later";
                }
            }
            else
            {
                TempData["Error"] = "Something went wrong. Please try again later";
            }



            //return RedirectToAction("Index");
            return RedirectToAction("Index", "VerifyEmail", new { @u = model.GUID });
        }

        private bool checkFFC(string sub_Fcc)
        {
            bool checkTemp = false;

            IRCAMEntities ctx = new IRCAMEntities();
            var tempFcc = "FFC" + sub_Fcc+"/";
            var reco = ctx.lawDump1.Where(x => x.dump_FFCNo.Contains(tempFcc)).Count();
            if (reco > 0)
            {
                checkTemp = true;
            }
            else
            {
                checkTemp = false;
            }

            return checkTemp;
        }

        static string ComputeSha256Hash(string rawData)
        {
            // Create a SHA256   
            using (SHA256 sha256Hash = SHA256.Create())
            {
                // ComputeHash - returns byte array  
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(rawData));

                // Convert byte array to a string   
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }
    }
}