using Microsoft.Ajax.Utilities;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.SharePoint.Client;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RCS_BackOffice.Helpers;
using RCS_BackOffice.Keys;
using RCS_BackOffice.Models;
using RCS_BackOffice.Models.IRCAMDBModels;
using RCS_BackOffice.Mvc.Models;
using RCS_BackOffice.Mvc.ViewModels;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace RCS_BackOffice.Controllers
{
    public class AccountController : Controller
    {
        BaseHelper _base = new BaseHelper();
        private static int _loginId;
        // GET: Account
        public ActionResult Index()
        {
            return View();
        }
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> NLogin(LoginViewModel model, string returnUrl)
        {
            IRCAMEntities ctx = new IRCAMEntities();

            List<RCSBackOfficeLoginResponse> rcsLoginResponse = new List<RCSBackOfficeLoginResponse>();

            var rcsphpAPIURl = ConfigurationManager.AppSettings["RCSphpAPI"];

            try
            {
                var client = new RestClient(rcsphpAPIURl);

                var raw = model.Password.Trim();
                var hashedPassword = ComputeStringToSha256Hash(raw);


                var request = new RestRequest(
                    "/IRCAMAPI/LOGINTEMP.php?Username=" + model.UserName +
                    "&Password=" + hashedPassword +
                    "&callback=11",
                    Method.GET
                );

                request.RequestFormat = DataFormat.Json;

                var response = await client.ExecuteAsync(request);

                int numericStatusCode = (int)response.StatusCode;

                if (numericStatusCode == 200)
                {
                    var returnedJson = response.Content.Replace("11(", "");
                    string cleanedJson = returnedJson.Replace(")", "");

                    var apiResponse = JsonConvert.DeserializeObject<LoginApiResponse>(cleanedJson);

                    if (apiResponse != null && apiResponse.success && apiResponse.user != null)
                    {
                        var user = apiResponse.user;

                        Session["id"] = user.id;
                        Session["ServiceNo"] = user.ServiceNo;
                        Session["Username"] = user.Username;
                        Session["Department"] = user.Department;
                        Session["Role"] = user.Role;
                        Session["DepartmentID"] = user.DepartmentID;
                        Session["DepartmentName"] = user.DepartmentName;
                        Session["LastName"] = user.LastName;
                        Session["FirstName"] = user.FirstName;

                        Session["MustChangePassword"] = user.MustChangePassword;

                        if (user.MustChangePassword == true)
                        {
                            RedirectToAction("CreateNewPassword", "BOUserAccount");
                        }

                        return RedirectToAction("Dashboard", "BackOffice");
                    }
                    else
                    {
                        TempData["Error"] = apiResponse?.message ?? "Login failed";
                        return RedirectToAction("Index", "Home");
                    }


                    
                }

                ViewBag.validated = "Username or Password is incorrect";
                TempData["Error"] = "Username or Password is incorrect";

                return RedirectToAction("Index", "Account");
            }
            catch (Exception ex)
            {
                return Content(ex.ToString());

                //TempData["Error"] = "An error occurred during login. Please try again.";
                //return RedirectToAction("Index", "Account");
            }
        }

        [AllowAnonymous]
        [HttpGet]
        public ActionResult ChangePassword(string code)
        {
            if (string.IsNullOrEmpty(code))
                return RedirectToAction("Index", "Account");

            using (var ctx = new IRCAMEntities())
            {
                var user = ctx.tempUsers.FirstOrDefault(x => x.ResetToken == code);

                if (user == null)
                    return RedirectToAction("Index", "Account");

                if (user.ToDate == null || user.ToDate < DateTime.UtcNow)
                    return RedirectToAction("Index", "Account");

                ViewBag.Code = code;
                return View();
            }
        }



        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ChangePassword(string code, string newPassword)
        {
            try
            {
                if (string.IsNullOrEmpty(code))
                {
                    TempData["Error"] = "Invalid request.";
                    return RedirectToAction("Index", "Account");
                }

                if (string.IsNullOrEmpty(newPassword) || newPassword.Length < 6)
                {
                    TempData["Error"] = "Password must be at least 6 characters long.";
                    ViewBag.Code = code;
                    return View();
                }

                using (IRCAMEntities ctx = new IRCAMEntities())
                {
                    var tempUser = ctx.tempUsers
                        .FirstOrDefault(x => x.ResetToken == code);

                    string hashedPassword = ComputeStringToSha256Hash(newPassword);

                   
                    tempUser.Password = hashedPassword;
                    tempUser.ResetToken = null;
                    tempUser.FromDate = null;
                    tempUser.ToDate = null;

                    ctx.Entry(tempUser).State = EntityState.Modified;
                    ctx.SaveChanges();

                    TempData["Success"] = "Password reset successful. Please login.";

                    return RedirectToAction("Index", "Account");
                }
            }
            catch
            {
                TempData["Error"] = "Something went wrong.";
                return RedirectToAction("Index", "Account");
            }
        }

        static string ComputeStringToSha256Hash(string plainText)
        {

            using (SHA256 sha256Hash = SHA256.Create())
            {

                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(plainText));

                
                StringBuilder stringbuilder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    stringbuilder.Append(bytes[i].ToString("x2"));
                }
                return stringbuilder.ToString();
            }
        }

        #region Account Forgot Password GET
        [AllowAnonymous]
        public ActionResult ForgotPassword()
        {
            ViewBag.NetConnection = CheckForInternetConnection();
            TempData["Error"] = null;
            return View();
        }
        #endregion

        #region Account LogOff GET
        //
        // POST: /Account/LogOff
        [HttpGet]
        //[ValidateAntiForgeryToken]

        public ActionResult LogOff()
        {
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Index", "Account");
        }
        #endregion

      


        #region Account Internet Connectivity
        public static bool CheckForInternetConnection()
        {
            try
            {
                using (var client = new WebClient())
                {
                    using (client.OpenRead("http://clients3.google.com/generate_204"))
                    {
                        return true;
                    }
                }
            }
            catch
            {
                return false;
            }
        }
        #endregion

        public string GeneratePassword()
        {
            int codeCount = 8;
            string allChar = "0,1,2,3,4,5,6,7,8,9,A,B,C,D,E,F,G,H,I,J,K,L,M,N,O,P,Q,R,S,T,U,V,W,X,Y,Z,a,b,c,d,e,f,g,h,i,j,k,l,m,n,o,p,q,r,s,t,u,v,w,x,y,z";
            string[] allCharArray = allChar.Split(',');
            string randomCode = "";
            int temp = -1;

            Random rand = new Random();
            for (int i = 0; i < codeCount; i++)
            {
                if (temp != -1)
                {
                    rand = new Random(i * temp * ((int)DateTime.Now.Ticks));
                }
                int t = rand.Next(36);
                if (temp != -1 && temp == t)
                {
                    return GeneratePassword();
                }
                temp = t;
                randomCode += allCharArray[t];
            }
            return randomCode;
        }

    }

    public class LoginApiResponse
    {
        public bool success { get; set; }
        public string message { get; set; }
        public RCSBackOfficeLoginResponse user { get; set; }
    }

    public class RCSBackOfficeLoginResponse
    {
        public int id { get; set; }
        public int ServiceNo { get; set; }

        public string Username { get; set; }

        public object Password { get; set; }

        public string Department { get; set; }
        public string Role { get; set; }
        public int DepartmentID { get; set; }
        public string DepartmentName { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }

       
        public bool MustChangePassword { get; set; }

        
        public bool IsFirstLogin { get; set; }

       
        public DateTime? PasswordLastChangedDate { get; set; }

        
        public bool IsActive { get; set; }
    }
}