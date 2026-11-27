using iTextSharp.text;
using RCS_BackOffice.Keys;
using RCS_BackOffice.Models;
using RCS_BackOffice.Models.IRCAMDBModels;
using RCS_BackOffice.Mvc.Models;
using RCS_BackOffice.Mvc.ViewModels;
using System;
using System.Data.Entity;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace RCS_BackOffice.Controllers
{
    public class BOUserAccountController : Controller
    {
        private IRCAMEntities ctx = new IRCAMEntities();


        public ActionResult Index()
        {
            return View();
        }


        [HttpGet]
        [AllowAnonymous]
        public ActionResult CreateNewPassword(string u)
        {
            if (string.IsNullOrEmpty(u))
            {
                TempData["Error"] = "Invalid reset link.";
                return RedirectToAction("Index", "Account");
            }

            var token = HttpUtility.UrlDecode(u);

            var tempUser = ctx.tempUsers
                .FirstOrDefault(x => x.ResetToken == token);

            if (tempUser == null)
            {
                TempData["Error"] = "Invalid or expired reset link.";
                return RedirectToAction("Index", "Account");
            }

            if (tempUser.ToDate == null || tempUser.ToDate < DateTime.UtcNow)
            {
                TempData["Error"] = "Reset link expired.";
                return RedirectToAction("Index", "Account");
            }

            ViewBag.Code = token;
            return View("CreateNewPassword");
        }


        [HttpGet]
        [AllowAnonymous]
        public ActionResult ResetPassword(string u)
        {
            return CreateNewPassword(u);
        }


        [HttpPost]
        [AllowAnonymous]
        public ActionResult DoResetPassword(ResetPassword model)
        {
            try
            {
                if (model == null || string.IsNullOrEmpty(model.GUID))
                    return Json(0);

                var token = HttpUtility.UrlDecode(model.GUID);

                var tempUser = ctx.tempUsers
                    .FirstOrDefault(x => x.ResetToken == token);

                if (tempUser == null)
                    return Json(0);

                if (tempUser.ToDate == null || tempUser.ToDate < DateTime.UtcNow)
                    return Json(0);

                if (string.IsNullOrEmpty(model.NewPassword) || model.NewPassword.Length < 6)
                    return Json(0);


                tempUser.Password = ComputeSha256Hash(model.NewPassword);


                tempUser.ResetToken = null;
                tempUser.FromDate = null;
                tempUser.ToDate = null;


                tempUser.IsFirstLogin = false;

                ctx.Entry(tempUser).State = EntityState.Modified;
                int result = ctx.SaveChanges();

                return Json(result > 0 ? 1 : 0);
            }
            catch
            {
                return Json(0);
            }
        }


        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult ForgotMyPassword(LoginViewModel model)
        {
            try
            {
                var email = model.Email;

                var user = ctx.SubUserAccounts
                    .FirstOrDefault(x => x.EmailAddress == email);

                if (user == null)
                {
                    TempData["Sent"] = "If the email exists, a reset link has been sent.";
                    return View();
                }
                // Check if the user belongs to one of the allowed departments
                int departmentId = Convert.ToInt32(user.DepartmentID);
                if (departmentId == (int)Department.Accounts ||
                    departmentId == (int)Department.Water ||
                    departmentId == (int)Department.Electricity ||
                    departmentId == (int)Department.SIE)
                {
                    TempData["Sent"] = "If the email exists, a reset link has been sent.";
                    return View();
                }
                var username = email.Split('@')[0];

                var tempUser = ctx.tempUsers
                    .FirstOrDefault(x => x.Username == username);

                if (tempUser == null)
                {
                    TempData["Sent"] = "If the email exists, a reset link has been sent.";
                    return View();
                }

                int expiryMinutes = int.Parse(
                       ctx.AppSettings.FirstOrDefault(x =>
                           x.Key == AppSettingKeys.RCSResetPasswordExpiryTime
                       ).Value
                   );

                string token = Guid.NewGuid().ToString();

                tempUser.ResetToken = token;
                tempUser.FromDate = DateTime.UtcNow;
                tempUser.ToDate = DateTime.UtcNow.AddMinutes(expiryMinutes);

                ctx.Entry(tempUser).State = EntityState.Modified;
                ctx.SaveChanges();

                string url = Url.Action("CreateNewPassword", "BOUserAccount", new { u = token }, Request.Url.Scheme);

                RCSEmail mail = new RCSEmail();
                mail.GenerateReseteEmail(
                    user.DepartmentID,
                    email,
                    "Reset Password",
                    $"{user.FirstName} {user.LastName}",
                    url
                );

                TempData["Sent"] = "If the email exists, a reset link has been sent.";
                return View();
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;

                return View();
            }
        }


        private string ComputeSha256Hash(string input)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));

                StringBuilder sb = new StringBuilder();

                foreach (var b in bytes)
                    sb.Append(b.ToString("x2"));

                return sb.ToString();
            }
        }
    }
}