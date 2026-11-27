using iTextSharp.text;
using iTextSharp.text.pdf;
using Microsoft.AspNet.Identity;
using Microsoft.ProjectServer.Client;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Client.RecordsRepository;
using Microsoft.SharePoint.News.DataModel;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RCS_BackOffice.Helpers;
using RCS_BackOffice.Keys;
using RCS_BackOffice.Models;
using RCS_BackOffice.Models.IRCAMDBModels;
using RCS_BackOffice.Mvc.Models;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.Data.Entity.Migrations;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using System.Web.Services.Description;
using System.Xml.Linq;
using static RCS_BackOffice.Controllers.AttorneysController;
using Document = iTextSharp.text.Document;

namespace RCS_BackOffice.Controllers
{
    public class BackOfficeController : Controller
    {

        [HttpGet]
        public JsonResult GetUserRoles(string departmentName)
        {
            using (var db = new IRCAMEntities())
            {
                List<object> roles = new List<object>();

                if (!string.IsNullOrEmpty(departmentName))
                {
                    if (departmentName == "Water")
                    {
                        roles = db.tbl_MasterDataUserRoles
                                  .Where(r => r.isActive && !r.isDeleted && r.Water)
                                  .Select(r => new { r.id, r.Name })
                                  .ToList<object>();
                    }
                    else if (departmentName == "SIE")
                    {
                        roles = db.tbl_MasterDataUserRoles
                                  .Where(r => r.isActive && !r.isDeleted && r.SIE)
                                  .Select(r => new { r.id, r.Name })
                                  .ToList<object>();
                    }
                    else if (departmentName == "Electricity")
                    {
                        roles = db.tbl_MasterDataUserRoles
                                  .Where(r => r.isActive && !r.isDeleted && r.Electricity)
                                  .Select(r => new { r.id, r.Name })
                                  .ToList<object>();
                    }
                    else if (departmentName == "Real Estates")
                    {
                        roles = db.tbl_MasterDataUserRoles
                                  .Where(r => r.isActive && !r.isDeleted && r.RealEstate)
                                  .Select(r => new { r.id, r.Name })
                                  .ToList<object>();
                    }
                    else if (departmentName == "BO")
                    {
                        roles = db.tbl_MasterDataUserRoles
                                  .Where(r => r.isActive && !r.isDeleted && r.BO)
                                  .Select(r => new { r.id, r.Name })
                                  .ToList<object>();
                    }
                    else if (departmentName == "Accounts Management")
                    {
                        roles = db.tbl_MasterDataUserRoles
                                  .Where(r => r.isActive && !r.isDeleted && r.Accounts)
                                  .Select(r => new { r.id, r.Name })
                                  .ToList<object>();
                    }
                }

                return Json(roles, JsonRequestBehavior.AllowGet);
            }
        }



        // GET: BackOffice
        public ActionResult Dashboard()
        {
            return View();
        }

        public ActionResult DeletedLawFirm()
        {
            return View();
        }
        public ActionResult ApplicationAduit()
        {
            return View();
        }

        public ActionResult ReadOnlyView()
        {
            return View();
        }
        public ActionResult ArchivedView()
        {
            return View();
        }

        public ActionResult IssuedRcc()
        {
            return View();
        }

        public ActionResult AssesmentBankGuarantees()
        {
            return View();
        }
        public ActionResult AssesmentDash()
        {
            return View();
        }

        public ActionResult BOReAssign()
        {
            return View();
        }
        public ActionResult ManageRoundRobin()
        {
            return View();
        }
        public ActionResult SystemUsers()
        {
            return View();
        }
        public ActionResult Inbox()
        {
            IRCAMEntities db = new IRCAMEntities();

            string serviceNo = Session["ServiceNo"].ToString();

            var user = db.SubUserAccounts
                         .FirstOrDefault(x => x.ServiceNo == serviceNo);

            string role = user != null ? user.UserRole : "";

            List<InboxViewModel> data = new List<InboxViewModel>();


            // ===============================
            // PRINCIPAL CLERK
            // ===============================
            if (role == "Admin")
            {
                data = db.CommunicationBOATTs
                    .Where(x => x.BadgeCountBO > 0)
                    .OrderByDescending(x => x.TimeStampss)
                   .Select(c => new InboxViewModel
                   {
                       Id = c.id,
                       ApplicationNumber = c.ApplicationNumber,
                       Sender = c.Sender,
                       Message = c.Message,
                       TimeStamp = c.TimeStampss,
                       ReadStatus = c.ReadStatus
                   })
                    .Distinct()
                    .ToList();
            }

            // ===============================
            // NORMAL USERS
            // ===============================
            else
            {
                var latestAssignments = db.BO_RoundRobin
                    .GroupBy(x => x.ApplicationNumber)
                    .Select(g => g.OrderByDescending(x => x.Timestamp).FirstOrDefault());

                data = (from c in db.CommunicationBOATTs
                        join rr in latestAssignments
                        on c.ApplicationNumber equals rr.ApplicationNumber
                        where rr.ServiceNo == serviceNo
                              && c.BadgeCountBO > 0
                        orderby c.TimeStampss descending
                        select new InboxViewModel
                        {
                            Id = c.id,
                            ApplicationNumber = c.ApplicationNumber,
                            Sender = c.Sender,
                            Message = c.Message,
                            TimeStamp = c.TimeStampss,
                            ReadStatus = c.ReadStatus
                        }).Distinct().ToList();
            }

            return View(data);
        }
        public ActionResult VerifyLawFirm()
        {
            return View();
        }
        public ActionResult DeclineLawFirm() 
        {
           
            return View();
        }
        public ActionResult Declined()
        {

            return View();
        }

        public ActionResult VerifiedLawFirm()
        {
            return View();
        }
        public ActionResult SystemUsersCurator()
        {
            return View();
        }

        public ActionResult AllCommunication()
        {
            return View();
        }
        public ActionResult FailureReason()
        {
            return View();
        }

        public ActionResult assessmentPDFViewer(string applicationNo)
        {
            ViewBag.ApplicationNumber = applicationNo;
            return View();
        }

        public ActionResult PrevassessmentPDFViewer(string applicationNo)
        {
            ViewBag.ApplicationNumber = applicationNo;
            return View();
        }
        public ActionResult PrevAssesmentDash(string applicationNoPrevA)
        {
            ViewBag.ApplicationNumber = applicationNoPrevA;
            return View();
        }

        public ContentResult CheckCurator(string callback, string ffc, string subUId)
        {
            IRCAMEntities ctx = new IRCAMEntities();
            var rvalue = "";
            var reco = ctx.CuratorAccounts.Where(x => x.FCCNo.Equals(ffc) || x.IDnumber.Equals(subUId)).Count();


            if (reco > 0)
            {
                rvalue = "1";
            }
            else
            {
                rvalue = "0";
            }

            return Content(String.Format("{0}({1});",
             callback,
             new JavaScriptSerializer().Serialize(new { response = rvalue })),
             "application/javascript");
        }

        [HttpPost]
        public ActionResult Escalations(string var1ApplicationNo, string var1RateNo, string var1ERFDesc, string var1Attorney, string var1AssignedTo)
        {
            ViewBag.ApplicationNumber = var1ApplicationNo;
            ViewBag.RateNumber = var1RateNo;
            ViewBag.ERFDescription = var1ERFDesc;
            ViewBag.Attorney = var1Attorney;
            ViewBag.AssignedTo = var1AssignedTo;


            using (var ctx = new IRCAMEntities())
            {
                var application = ctx.DepartmentApprovals
                               .FirstOrDefault(a => a.ApplicationNumber == var1ApplicationNo);


                var departments = new List<DepartmentViewModel>
        {
            new DepartmentViewModel { DepartmentName = "Water", DepartmentId = 2, IsApprovalPending = application.Water.Equals("0") },
            new DepartmentViewModel { DepartmentName = "Electricity", DepartmentId = 3, IsApprovalPending = application.Electricity == 0 },
            new DepartmentViewModel { DepartmentName = "Real Estate", DepartmentId = 1, IsApprovalPending = application.RealEstates == 0 },
            new DepartmentViewModel { DepartmentName = "SIE", DepartmentId = 4, IsApprovalPending = application.SIE == 0 },
            new DepartmentViewModel { DepartmentName = "Accounts Management", DepartmentId = 5, IsApprovalPending = application.Accounts == 0 }
         };

                // Get EscLevel and EscDays based on department and application
                foreach (var department in departments)
                {
                    var escalation = ctx.DepartmentEscalationsDays
                                        .FirstOrDefault(e => e.ApplicationNumber == var1ApplicationNo && e.DepartmentID == department.DepartmentId);
                    department.EscLevel = escalation?.level_of_escalation ?? 0;
                    department.EscDays = escalation?.no_of_days_in_escalation ?? 0;
                }

                var model = new EscalationsViewModel
                {
                    ApplicationNumber = var1ApplicationNo,
                    Departments = departments
                };

                return View(model);
            }
        }

     

        public ActionResult OverrideFailures(string departmentName, string ApplicationNumber)
        {
            IRCAMEntities ctx = new IRCAMEntities();
            var reco = ctx.DepartmentApprovals.FirstOrDefault(x => x.ApplicationNumber.Equals(ApplicationNumber));
            if (reco != null)
            {
                // reco.
            }
            return null;
        }
        public ActionResult CommunicationToDepartment(string var1DepartmentName, string var2ApplicationRef, string var1DepartmentID)
        {
            IRCAMEntities ctx = new IRCAMEntities();

            var record = (from d in ctx.transferInfoTables
                          join c in ctx.sub_users on d.sub_AgentData equals c.id
                          where d.AppNumber.Equals(var2ApplicationRef)
                          select new
                          {
                              trans_info_id = d.trans_info_id,
                              propertyType = d.propertyType,
                              transferType = d.transferType,
                              ratesNumber = d.ratesNumber,
                              sellingPrice = d.sellingPrice,
                              propertyKey = d.propertyKey,
                              organOfState = d.organOfState,
                              dateOfFinal = d.dateOfFinal,
                              newSubConfirm = d.newSubConfirm,
                              consolidation = d.consolidation,
                              Division_dec = d.Division_dec,
                              Portion_dec = d.Portion_dec,
                              deeds_info = d.deeds_info,
                              executorName = d.executorName,
                              executorID = d.executorID,
                              executorCell = d.executorCell,
                              executorEmail = d.executorEmail,
                              executorDeceased = d.executorDeceased,
                              executorDeceasedID = d.executorDeceasedID,
                              followOnLinked = d.followOnLinked,
                              erfDescription = d.erfDescription,
                              extent = d.extent,
                              category = d.category,
                              physicalAddress = d.physicalAddress,
                              Real_Rights = d.Real_Rights,
                              Exclusive_UserArea = d.Exclusive_UserArea,
                              realRightConfirm = d.realRightConfirm,
                              schemeName = d.schemeName,
                              originalSsNo = d.originalSsNo,
                              newSsNo = d.newSsNo,
                              realRightDescription = d.realRightDescription,
                              deedsTown = d.deedsTown,
                              propertyOwnerConfirm = d.propertyOwnerConfirm,
                              AppNumber = d.AppNumber,
                              Property_info = d.Property_info,
                              rate_numEntered = d.rate_numEntered,
                              sub_AgentData = d.sub_AgentData,
                              App_Status = d.App_Status,
                              firm_owner = d.firm_owner,
                              con_Com = d.con_Com,
                              saleDate = d.saleDate,
                              VolumeNumber = d.VolumeNumber,
                              useCode = d.useCode,
                              sub_First = c.sub_First,
                              sub_Last = c.sub_Last
                          }).FirstOrDefault();

            ViewBag.ApplicationNumber = record.AppNumber;
            ViewBag.rateNumber = record.ratesNumber;
            ViewBag.ERFDescription = record.erfDescription;
            ViewBag.Attorney = record.sub_First + " " + record.sub_Last;

            int DepartmentID = Convert.ToInt32(var1DepartmentID);

            var reco = ctx.CommunicationBODEPARTMENTs.Where(x => x.ApplicationNumber.Equals(var2ApplicationRef) && x.DepartmentID == DepartmentID).ToList().OrderByDescending(s => s.id);


            ViewBag.ApplicationNumber = var2ApplicationRef;
            ViewBag.Department = var1DepartmentName;
            ViewBag.DepartmentID = var1DepartmentID;

            return View(reco);
        }

        //==============EMAILS ATT DEP=========================//
        public ContentResult SaveDepartmentsBOEmailsRedone(string callback, Deptobj obj)
        {
            string baseURL = ConfigurationManager.AppSettings["RCSphpAPI"];
            var apixz = obj;

            var paramts = "Sender=" + obj.Sender +
                           "&Reciever=" + obj.Reciever +
                           "&BadgeCountBO=" + obj.BadgeCountBO +
                           //"&BadgeCountATT=1" +
                           "&Message=" + obj.Message +
                           "&ApplicationNumber=" + obj.ApplicationNumber +
                           "&SenderEmailAddress=" + obj.SenderEmailAddress +
                           "&RecieverEmailAddress=" + obj.RecieverEmailAddress +
                           "&Role=" + obj.Role +
                           "&DPID=" + obj.DPID +
                           //"&DocType=" + obj.DocType +
                           "&callback=" + callback;

            var path = "/IRCAMAPI/AdministratorIRCAM/SaveBODepartmentsEmails.php?" + paramts;


            var Returnedjson = "";

            var client = new RestClient(baseURL);
            var request = new RestRequest(path, Method.GET);
            request.RequestFormat = DataFormat.Json;


            var response = client.Execute(request);

            var status = response.StatusCode;

            HttpStatusCode statusCode = response.StatusCode;
            int numericStatusCode = (int)statusCode;

            if (numericStatusCode == 200)
            {
                Returnedjson = response.Content;
            }
            else
            {
                Content(String.Format("{0}({1});",
            callback,
            new JavaScriptSerializer().Serialize(new { a = 1 })),
            "application/javascript");
            }


            return Content(Returnedjson, "application/javascript");

        }
        //========================END==================//

        //==========SEND EMAIL AdministratorIRCAMsaveMail2 =====//
        public ContentResult AdministratorIRCAMsaveMail2(string callback, obj obj)
        {

            string baseURL = ConfigurationManager.AppSettings["RCSphpAPI"];
            var apixz = obj;

            var paramts = "Sender=" + obj.Sender +
                           "&Reciever=" + obj.Reciever +
                           "&BadgeCountBO=" + obj.BadgeCountBO +
                           //"&BadgeCountBO=0" +
                           "&BadgeCountATT=1" + obj.BadgeCountATT +
                           "&Message=" + obj.Message +
                           "&ApplicationNumber=" + obj.ApplicationNumber +
                           "&SenderEmailAddress=" + obj.SenderEmailAddress +
                           "&RecieverEmailAddress=" + obj.RecieverEmailAddress +
                           "&Role=" + obj.Role +
                           "&callback=" + callback;

            var path = "/IRCAMAPI/AdministratorIRCAM/saveMail2.php?" + paramts;


            var Returnedjson = "";

            var client = new RestClient(baseURL);
            var request = new RestRequest(path, Method.GET);
            request.RequestFormat = DataFormat.Json;


            var response = client.Execute(request);

            var status = response.StatusCode;

            HttpStatusCode statusCode = response.StatusCode;
            int numericStatusCode = (int)statusCode;

            if (numericStatusCode == 200)
            {
                Returnedjson = response.Content;
            }
            else
            {
                Content(String.Format("{0}({1});",
            callback,
            new JavaScriptSerializer().Serialize(new { a = 1 })),
            "application/javascript");
            }


            return Content(Returnedjson, "application/javascript");

        }

        //==============EMAILS ATT DEP=========================//


        public ActionResult deleteDocDB(string objectID)
        {
            IRCAMEntities ctx = new IRCAMEntities();
            var jso = "1";

            var reco = ctx.CommunicationBODEPARTMENTs.FirstOrDefault(x => x.Message.Contains(objectID));
            if (reco != null)
            {
                ctx.CommunicationBODEPARTMENTs.Remove(reco);
                ctx.SaveChanges();
            }

            return Content(jso, "application/json");
        }
        public ActionResult deleteDocDATT(string objectID)
        {
            IRCAMEntities ctx = new IRCAMEntities();
            var jso = "1";

            var reco = ctx.CommunicationBOATTs.FirstOrDefault(x => x.Message.Contains(objectID));
            if (reco != null)
            {
                ctx.CommunicationBOATTs.Remove(reco);
                ctx.SaveChanges();
            }

            return Content(jso, "application/json");
        }
       

        public ActionResult CommunicationToAttorney(string _q)
        {
            IRCAMEntities ctx = new IRCAMEntities();

            var record = (from d in ctx.transferInfoTables
                          join c in ctx.sub_users on d.sub_AgentData equals c.id
                          where d.AppNumber.Equals(_q)
                          select new
                          {
                              trans_info_id = d.trans_info_id,
                              propertyType = d.propertyType,
                              transferType = d.transferType,
                              ratesNumber = d.ratesNumber,
                              sellingPrice = d.sellingPrice,
                              propertyKey = d.propertyKey,
                              organOfState = d.organOfState,
                              dateOfFinal = d.dateOfFinal,
                              newSubConfirm = d.newSubConfirm,
                              consolidation = d.consolidation,
                              Division_dec = d.Division_dec,
                              Portion_dec = d.Portion_dec,
                              deeds_info = d.deeds_info,
                              executorName = d.executorName,
                              executorID = d.executorID,
                              executorCell = d.executorCell,
                              executorEmail = d.executorEmail,
                              executorDeceased = d.executorDeceased,
                              executorDeceasedID = d.executorDeceasedID,
                              followOnLinked = d.followOnLinked,
                              erfDescription = d.erfDescription,
                              extent = d.extent,
                              category = d.category,
                              physicalAddress = d.physicalAddress,
                              Real_Rights = d.Real_Rights,
                              Exclusive_UserArea = d.Exclusive_UserArea,
                              realRightConfirm = d.realRightConfirm,
                              schemeName = d.schemeName,
                              originalSsNo = d.originalSsNo,
                              newSsNo = d.newSsNo,
                              realRightDescription = d.realRightDescription,
                              deedsTown = d.deedsTown,
                              propertyOwnerConfirm = d.propertyOwnerConfirm,
                              AppNumber = d.AppNumber,
                              Property_info = d.Property_info,
                              rate_numEntered = d.rate_numEntered,
                              sub_AgentData = d.sub_AgentData,
                              App_Status = d.App_Status,
                              firm_owner = d.firm_owner,
                              con_Com = d.con_Com,
                              saleDate = d.saleDate,
                              VolumeNumber = d.VolumeNumber,
                              useCode = d.useCode,
                              sub_First = c.sub_First,
                              sub_Last = c.sub_Last,
                              sub_email = c.sub_Email
                          }).FirstOrDefault();

            ViewBag.ApplicationNumber = record.AppNumber;
            ViewBag.rateNumber = record.ratesNumber;
            ViewBag.ERFDescription = record.erfDescription;
            ViewBag.Attorney = record.sub_First + " " + record.sub_Last;
            ViewBag.AttorneyEmail = record.sub_email;

            var reco = ctx.CommunicationBOATTs.Where(x => x.ApplicationNumber.Equals(_q)).ToList().OrderByDescending(s => s.id);

            return View(reco);
        }

        [HttpPost]
        public JsonResult UpdateBadgeCountDepartments(string applicationNumber, int deprtmentID)
        {
            IRCAMEntities ctx = new IRCAMEntities();
            //var reco = 
            try
            {
                //ctx.CommunicationDEPARTMENTATTs.Where(x => x.ApplicationNumber.Equals(applicationNumber) && x.DepartmentID == deprtmentID).ToList().ForEach(u => u.BadgeCountATT = 0);
                //ctx.Entry.State = EntityState.Modified;
                //ctx.SaveChanges();

                var some = ctx.CommunicationBODEPARTMENTs.Where(x => x.ApplicationNumber.Equals(applicationNumber) && x.DepartmentID == deprtmentID).ToList();
                some.ForEach(a =>
                {
                    a.BadgeCountBO = 0;
                });

                some.ForEach(p => ctx.Entry(p).State = EntityState.Modified);

                foreach (var item in some)
                {
                    ctx.Entry(item).State = EntityState.Modified;
                }

                ctx.SaveChanges();

            }
            catch (Exception e)
            {

            }
            var t = 1;
            return Json(t);
        }

        [HttpPost]
        public JsonResult UpdateBadgeCountBO(string applicationNumber)
        {
            IRCAMEntities ctx = new IRCAMEntities();
            //var reco = 
            try
            {

                var some = ctx.CommunicationBOATTs.Where(x => x.ApplicationNumber.Equals(applicationNumber)).ToList();
                some.ForEach(a =>
                {
                    a.BadgeCountBO = 0;
                });

                some.ForEach(p => ctx.Entry(p).State = EntityState.Modified);

                foreach (var item in some)
                {
                    ctx.Entry(item).State = EntityState.Modified;
                }

                ctx.SaveChanges();

            }
            catch (Exception e)
            {

            }
            var t = 1;
            return Json(t);
        }
        public ActionResult OpenMessage(string applicationNumber)
        {
            IRCAMEntities db = new IRCAMEntities();

            var messages = db.CommunicationBOATTs
                .Where(x => x.ApplicationNumber == applicationNumber
                         && (x.ReadStatus == "Unread"
                          || x.ReadStatus == null))
                .ToList();

            foreach (var item in messages)
            {
                item.ReadStatus = "Read";
            }

            db.SaveChanges();

            return Redirect("/BackOffice/CommunicationToAttorney?_q=" + applicationNumber);
        }

        [HttpPost]
        public JsonResult SaveMessage( string Sender,string Receiver,string Message,string ApplicationNumber,string SenderEmailAddress,string ReceiverEmailAddress, string Role)
        {
            try
            {
                using (IRCAMEntities db = new IRCAMEntities())
                {
                    CommunicationBOATT msg = new CommunicationBOATT();

                    msg.ApplicationNumber = ApplicationNumber;
                    msg.Sender = Sender;
                    msg.Reciever = Receiver;
                    msg.Message = Message;
                    msg.Role = Role;
                    msg.SenderEmailAddress = SenderEmailAddress;
                    msg.RecieverEmailAddress = ReceiverEmailAddress;
                    msg.TimeStampss = DateTime.Now;

                    msg.BadgeCountATT = 1;
                    msg.BadgeCountBO = 1;

                    msg.ReadStatus = "Unread";

                    db.CommunicationBOATTs.Add(msg);

                    db.SaveChanges();

                    return Json(new
                    {
                        success = true
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }
        [HttpPost]
        public JsonResult MarkInboxAsRead(string appNumber)
        {
            try
            {
                using (IRCAMEntities db = new IRCAMEntities())
                {
                    var data = db.CommunicationBOATTs
                        .Where(x => x.ApplicationNumber == appNumber)
                        .ToList();

                    foreach (var item in data)
                    {
                        item.ReadStatus = "Read";
                    }

                    db.SaveChanges();

                    return Json(true, JsonRequestBehavior.AllowGet);
                }
            }
            catch
            {
                return Json(false, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult GetUnreadMessagesCount()
        {
            using (IRCAMEntities db = new IRCAMEntities())
            {
                string serviceNo = Session["ServiceNo"].ToString();

                var user = db.SubUserAccounts
                             .FirstOrDefault(x => x.ServiceNo == serviceNo);

                string role = user != null ? user.UserRole : "";

                int count = 0;

                
                // PRINCIPAL CLERK -> SEE ALL
               
                if (role== "Admin")
                {
                    count = db.CommunicationBOATTs
                        .Count(x => x.ReadStatus == "Unread"
                                 || x.ReadStatus == null);
                }

               
                // OTHER USERS -> ONLY ASSIGNED APPS
                
                else
                {
                    var latestAssignments = db.BO_RoundRobin
                        .GroupBy(x => x.ApplicationNumber)
                        .Select(g => g.OrderByDescending(x => x.Timestamp)
                                      .FirstOrDefault());

                    count = (from c in db.CommunicationBOATTs
                             join rr in latestAssignments
                             on c.ApplicationNumber equals rr.ApplicationNumber
                             where rr.ServiceNo == serviceNo
                                   && (c.ReadStatus == "Unread"
                                    || c.ReadStatus == null)
                             select c.id)
                             .Count();
                }

                return Json(count, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult Audit(string ApplicationNumber)
        {
            using (IRCAMEntities db = new IRCAMEntities())
            {
                var app = db.transferInfoTables
                    .FirstOrDefault(x => x.AppNumber == ApplicationNumber);

                if (app != null)
                {
                    ViewBag.ApplicationNumber = app.AppNumber;
                    ViewBag.RateNumber = app.ratesNumber;
                    ViewBag.ERFDescription = app.erfDescription;
                    ViewBag.Status = app.App_Status;
                    ViewBag.IsArchived = app.isArchived;
                }

                return View("ApplicationAudit");
            }
        }
        //==============================================================
        // CONTROLLER METHOD
        //==============================================================
        public ActionResult GetApplicationAuditTrail(string AppNumber)
        {
            using (IRCAMEntities db = new IRCAMEntities())
            {
                var app = db.transferInfoTables
                    .FirstOrDefault(x => x.AppNumber == AppNumber);

                if (app != null)
                {
                    ViewBag.ApplicationNumber = app.AppNumber;
                    ViewBag.RateNumber = app.ratesNumber;
                    ViewBag.ERFDescription = app.erfDescription;
                    ViewBag.Status = app.App_Status != null ? app.App_Status.ToLower() : "";
                    ViewBag.IsArchived = app.isArchived;
                    ViewBag.DateArchived = app.dateOfArchiving;
                }

                return View();
            }
        }
        public ActionResult displayAllApps(int? id)
        {
            dynamic json = "";
            IRCAMEntities ctx = new IRCAMEntities();
            List<AllAppsModel> allapps = new List<AllAppsModel>();
            var rcsphpAPIURl = ConfigurationManager.AppSettings["RCSphpAPI"];


            var client = new RestClient(rcsphpAPIURl);
            var request = new RestRequest("/IRCAMAPI/AdministratorIRCAM/MANAGERoundRobinALL.php?DID=" + id + "&callback=11", Method.GET);
            request.RequestFormat = DataFormat.Json;

            var response = client.Execute(request);

            HttpStatusCode statusCode = response.StatusCode;
            int numericStatusCode = (int)statusCode;

            var status = response.StatusCode;
            if (numericStatusCode == 200)
            {
                var returnedJson = response.Content.Replace("11(", "");
                json = returnedJson.Replace(")", "");
                //json = JObject.Parse(json);
                allapps = JsonConvert.DeserializeObject<List<AllAppsModel>>(json);
            }
            else
            {
                json = "[]";
                json = JObject.Parse(json);
            }
            var jdata = JsonConvert.SerializeObject(allapps);
            return Content(jdata, "application/json");
        }


        public ActionResult displayAllAppsPerCleck(int? id, string servicenumber)
        {
            dynamic json = "";
            IRCAMEntities ctx = new IRCAMEntities();
            List<AllAppsModel> allapps = new List<AllAppsModel>();
            var rcsphpAPIURl = ConfigurationManager.AppSettings["RCSphpAPI"];


            var client = new RestClient(rcsphpAPIURl);
            var request = new RestRequest("/IRCAMAPI/AdministratorIRCAM/MANAGERoundRobinALL.php?DID=" + id + "&callback=11", Method.GET);
            request.RequestFormat = DataFormat.Json;

            var response = client.Execute(request);

            HttpStatusCode statusCode = response.StatusCode;
            int numericStatusCode = (int)statusCode;

            var status = response.StatusCode;
            if (numericStatusCode == 200)
            {
                var returnedJson = response.Content.Replace("11(", "");
                json = returnedJson.Replace(")", "");
                //json = JObject.Parse(json);
                allapps = JsonConvert.DeserializeObject<List<AllAppsModel>>(json);
            }
            else
            {
                json = "[]";
                json = JObject.Parse(json);
            }
            var jdata = JsonConvert.SerializeObject(allapps);
            return Content(jdata, "application/json");
        }

        public ActionResult ReinstateFirm(string email)
        {
           
            try
            {
                using (IRCAMEntities ctx = new IRCAMEntities())
                {
                    // Fetch the firm from the database
                    var firm = ctx.attorney_tb.FirstOrDefault(x => x.email_no == email);

                    if (firm == null)
                    {
                        return Json(new { Response = "Failure",}, JsonRequestBehavior.AllowGet);
                    }

                    
                    firm.Status = "active";  
                    ctx.SaveChanges();

                    return Json(new { Response = "Success",  }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                // Log the exception (you can use a logging framework like NLog, log4net, etc.)
                // For example: Logger.Error(ex, "Error reinstating firm.");

                return Json(new { Status = "Failure", Message = "An error occurred while reinstating the firm." }, JsonRequestBehavior.AllowGet);
            }
        }
        public ActionResult GetAllUnverifyAttorney(int? id)
        {
            dynamic json = "";
            IRCAMEntities ctx = new IRCAMEntities();
            List<AllUnverifyAttorneyModel> allapps = new List<AllUnverifyAttorneyModel>();
            var rcsphpAPIURl = ConfigurationManager.AppSettings["RCSphpAPI"];


            var client = new RestClient(rcsphpAPIURl);
            var request = new RestRequest("/IRCAMAPI/AdministratorIRCAM/GetAllUnverifyAttorney.php?callback=11", Method.GET);
            request.RequestFormat = DataFormat.Json;

            var response = client.Execute(request);

            HttpStatusCode statusCode = response.StatusCode;
            int numericStatusCode = (int)statusCode;

            var status = response.StatusCode;
            if (numericStatusCode == 200)
            {
                var returnedJson = response.Content.Replace("11(", "");
                json = returnedJson.Replace(")", "");
                //json = JObject.Parse(json);
                allapps = JsonConvert.DeserializeObject<List<AllUnverifyAttorneyModel>>(json);
            }
            else
            {
                json = "[]";
                json = JObject.Parse(json);
            }
            var jdata = JsonConvert.SerializeObject(allapps);
            return Content(jdata, "application/json");
        }


        public ActionResult GetDeletedFirms()
        {
            using (var ctx = new IRCAMEntities())
            {
                // Select all deleted firms
                var deletedFirms = ctx.deletedattorneylogs
                    .Select(d => new
                    {
                        d.law_Firm_Name,
                        d.contactPerson,
                        d.cell_no,
                        d.work_no,
                        d.email_no,
                        d.Physical_address,
                        d.DeletedAt
                    })
                    .ToList();

                return Json(deletedFirms, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetAllDeclinedAttorney()
        {
            using (var ctx = new IRCAMEntities())
            {
                var data = (from u in ctx.declined_law_firm
                            join c in ctx.lawfirm_decline_comments

                            on u.sub_Email equals c.law_firm_name
                            where u.email_no == c.law_firm_name
                            select new
                            {
                                SubIdNum = u.Sub_IdNum,
                                SubFcc = u.sub_Fcc,
                                SubFirst = u.sub_First,
                                SubLast = u.sub_Last,
                                LawFirmName = u.sub_Email,
                                UserID = c.commented_by,
                                SubEmail = u.sub_Email,
                                SubCellNum = u.sub_CellNum,
                                Comment = c.comment_text
                            }).ToList();

                return Json(data, JsonRequestBehavior.AllowGet);
            }
        }



        public JsonResult UpdateDeclinedLawCheck(string email, string reason, string serviceNumber, string fullname, string UserID)
        {
            using (var ctx = new IRCAMEntities())
            {
                using (var transaction = ctx.Database.BeginTransaction())
                {
                    try
                    {
                        // Find records by email
                        var subUser = ctx.sub_users.FirstOrDefault(s => s.sub_Email == email);
                        var attorney = ctx.attorney_tb.FirstOrDefault(a => a.email_no == email);
                        var emailValidation = ctx.EmailValidations.FirstOrDefault(e => e.emailAddress == email);
                        var awaitingUser = ctx.UsersAwaitingTBs.FirstOrDefault(u => u.email == email);

                        // If found, move data to declined_law_firm before deletion
                        if (subUser != null && attorney != null)
                        {
                            var declinedLawFirm = new declined_law_firm
                            {
                                sub_title = subUser.sub_title,
                                sub_Last = subUser.sub_Last,
                                sub_First = subUser.sub_First,
                                Sub_IdNum = subUser.Sub_IdNum,
                                sub_PractNum = subUser.sub_PractNum,
                                sub_Fcc = subUser.sub_Fcc,
                                sub_CellNum = subUser.sub_CellNum,
                                sub_WorkNum = subUser.sub_WorkNum,
                                sub_Email = subUser.sub_Email,
                                sub_Role = subUser.sub_Role,
                                law_Firm_Name = attorney.law_Firm_Name,
                                contactPerson = attorney.contactPerson,
                                cell_no = attorney.cell_no,
                                work_no = attorney.work_no,
                                email_no = attorney.email_no,
                                Physical_address = attorney.Physical_address,
                                // Status = "Declined"
                            };

                            ctx.declined_law_firm.Add(declinedLawFirm);
                            ctx.SaveChanges();

                            // Save decline reason in lawfirm_decline_comments
                            var declineComment = new lawfirm_decline_comments
                            {
                                comment_text = reason,
                                commented_by = serviceNumber,
                                commenter_email = UserID.ToString(),
                                law_firm_name = email,
                                comment_date = DateTime.Now,
                                action="Decline"
                            };

                            ctx.lawfirm_decline_comments.Add(declineComment);
                            ctx.SaveChanges();

                            // Delete from original tables
                            ctx.sub_users.Remove(subUser);
                            ctx.attorney_tb.Remove(attorney);
                            if (emailValidation != null)
                            {
                                ctx.EmailValidations.Remove(emailValidation);
                            }
                            if (awaitingUser != null)
                            {
                                ctx.UsersAwaitingTBs.Remove(awaitingUser);
                            }

                            ctx.SaveChanges();
                            transaction.Commit();
                            // senda email ku attorney
                            RCSEmail mail = new RCSEmail();
                            mail.GenerateFirmDeclineEmail(fullname, email, "RCS Registration Declined", reason);

                            return Json("1", JsonRequestBehavior.AllowGet);
                        }
                        else
                        {
                            return Json("0", JsonRequestBehavior.AllowGet);
                        }
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        return Json("0", JsonRequestBehavior.AllowGet);
                    }
                }
            }
        }

        [HttpGet]
      
        public JsonResult GetLawFirmComment(string email)
        {
            using (IRCAMEntities ctx = new IRCAMEntities())
            {
                var commentData = ctx.lawfirm_decline_comments
                    .Where(c => c.law_firm_name == email)
                    .Select(c => new
                    {
                        commentedBy = c.commented_by,
                        commentText = c.comment_text
                    })
                    .FirstOrDefault();

                if (commentData == null)
                {
                    return Json(new { commentedBy = "", commentText = "No Comment" }, JsonRequestBehavior.AllowGet);
                }

                return Json(commentData, JsonRequestBehavior.AllowGet);
            }
        }



        public string GetAllverifiedAttorney(string callback)
        {
            List<AttorneyModel> attorneys = new List<AttorneyModel>();

            // Using the IRCAMEntities context to query the database
            using (IRCAMEntities ctx = new IRCAMEntities())
            {
                var query = from a in ctx.attorney_tb
                            join s in ctx.sub_users on a.id equals s.sub_firmOwner
                            where s.lawCheck == "1" && s.email_verified == "1"
                            select new AttorneyModel
                            {
                                Id = a.id.ToString(),
                                LawFirmName = a.law_Firm_Name,
                                ContactPerson = a.contactPerson,
                                CellNo = a.cell_no,
                                WorkNo = a.work_no,
                                EmailNo = a.email_no,
                                PhysicalAddress = a.Physical_address,
                                Status = a.Status,
                                SubTitle = s.sub_title,
                                SubLast = s.sub_Last,
                                SubFirst = s.sub_First,
                                SubIdNum = s.Sub_IdNum,
                                SubPractNum = s.sub_PractNum,
                                SubFcc = s.sub_Fcc,
                                SubCellNum = s.sub_CellNum,
                                SubWorkNum = s.sub_WorkNum,
                                SubEmail = s.sub_Email,
                                SubPass = s.sub_Pass,
                                SubRole = s.sub_Role,
                                SubFirmOwner = s.sub_firmOwner.ToString(),
                                SubStatus = s.sub_Status,
                                SubModBy = s.Sub_modBy,
                                SubComment = s.sub_comment,
                                Guid = s.Guid,
                                FFCLink = s.FFC_Link,
                                DocumentLink = s.Document_Link,
                                FileName = s.File_Name,
                                CreatedDate = a.CreatedDate.ToString(),
                            };

                attorneys = query.ToList();  // Now attorneys is a List<AttorneyModel>
            }

            // JSONP Response (wrap the JSON response in the callback function name)
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string json = serializer.Serialize(attorneys);
            return callback + "(" + json + ")";
        }


        public ActionResult GetAllverifiedAttorney11(int? id)
        {
            dynamic json = "";
            IRCAMEntities ctx = new IRCAMEntities();
            List<AllUnverifyAttorneyModel> allapps = new List<AllUnverifyAttorneyModel>();
            var rcsphpAPIURl = ConfigurationManager.AppSettings["RCSphpAPI"];


            var client = new RestClient(rcsphpAPIURl);
            var request = new RestRequest("/IRCAMAPI/AdministratorIRCAM/GetAllVerifyAttorney.php?callback=11", Method.GET);
            request.RequestFormat = DataFormat.Json;

            var response = client.Execute(request);

            HttpStatusCode statusCode = response.StatusCode;
            int numericStatusCode = (int)statusCode;

            var status = response.StatusCode;
            if (numericStatusCode == 200)
            {
                var returnedJson = response.Content.Replace("11(", "");
                json = returnedJson.Replace(")", "");
                //json = JObject.Parse(json);
                allapps = JsonConvert.DeserializeObject<List<AllUnverifyAttorneyModel>>(json);
            }
            else
            {
                json = "[]";
                json = JObject.Parse(json);
            }
            var jdata = JsonConvert.SerializeObject(allapps);
            return Content(jdata, "application/json");
        }
        public ActionResult displayAllReadOnlyApps(int? id)
        {
            dynamic json = "";
            IRCAMEntities ctx = new IRCAMEntities();
            List<AllAppsModel> allapps = new List<AllAppsModel>();
            var rcsphpAPIURl = ConfigurationManager.AppSettings["RCSphpAPI"];


            var client = new RestClient(rcsphpAPIURl);
            //GetAllAppsBackOffice
            var request = new RestRequest("/IRCAMAPI/AdministratorIRCAM/MANAGERoundRobinALL.php?DID=" + id + "&callback=11", Method.GET);
            //var request = new RestRequest("/IRCAMAPI/AdministratorIRCAM/GetAllAppsBackOffice.php?DID=" + id + "&callback=11", Method.GET);
            request.RequestFormat = DataFormat.Json;

            var response = client.Execute(request);

            HttpStatusCode statusCode = response.StatusCode;
            int numericStatusCode = (int)statusCode;

            var status = response.StatusCode;
            if (numericStatusCode == 200)
            {
                var returnedJson = response.Content.Replace("11(", "");
                json = returnedJson.Replace(")", "");
                //json = JObject.Parse(json);
                allapps = JsonConvert.DeserializeObject<List<AllAppsModel>>(json);
            }
            else
            {
                json = "[]";
                json = JObject.Parse(json);
            }
            var jdata = JsonConvert.SerializeObject(allapps);
            return Content(jdata, "application/json");
        }
        [HttpGet]
      
        public ActionResult GetTransfersWithDeletedAttorneys()
        {
            using (var _ctx = new IRCAMEntities())
            {
                var result = (from t in _ctx.transferInfoTables
                              join d in _ctx.deletedattorneylogs
                                  on t.firm_owner equals d.AttorneyId
                              select new
                              {
                                  // Transfer info fields
                                  t.trans_info_id,
                                  t.propertyType,
                                  t.transferType,
                                  t.ratesNumber,
                                  t.sellingPrice,
                                  t.propertyKey,
                                  t.organOfState,
                                  t.dateOfFinal,
                                  t.newSubConfirm,
                                  t.consolidation,
                                  t.Division_dec,
                                  t.Portion_dec,
                                  t.deeds_info,
                                  t.executorName,
                                  t.executorID,
                                  t.executorCell,
                                  t.executorEmail,
                                  t.executorDeceased,
                                  t.executorDeceasedID,
                                  t.followOnLinked,
                                  t.erfDescription,
                                  t.extent,
                                  t.category,
                                  t.physicalAddress,
                                  t.Real_Rights,
                                  t.Exclusive_UserArea,
                                  t.realRightConfirm,
                                  t.schemeName,
                                  t.originalSsNo,
                                  t.newSsNo,
                                  t.realRightDescription,
                                  t.deedsTown,
                                  t.propertyOwnerConfirm,
                                  t.AppNumber,
                                  t.Property_info,
                                  t.rate_numEntered,
                                  t.sub_AgentData,
                                  t.App_Status,
                                  t.firm_owner,
                                  t.con_Com,
                                  t.saleDate,
                                  t.VolumeNumber,
                                  t.useCode,
                                  t.isArchived,
                                  t.dateOfArchiving,
                                  t.captureDate,
                                  t.assessmentReportDate,

                                  // Deleted attorney fields
                                  d.Id,
                                  d.AttorneyId,
                                  d.law_Firm_Name,
                                  d.contactPerson,
                                  d.cell_no,
                                  d.work_no,
                                  d.email_no,
                                  d.Physical_address,
                                  d.Status,
                                  d.DeletedAt
                              }).ToList();

                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }
        public ActionResult displayAllArchivedApps(int? id)
        {
            IRCAMEntities ctx = new IRCAMEntities();
            List<AllArchivedApplicationsModel> allapps = new List<AllArchivedApplicationsModel>();

            // Existing call to get archived apps
            var rcsphpAPIURl = ConfigurationManager.AppSettings["RCSphpAPI"];
            var client = new RestClient(rcsphpAPIURl);
            var request = new RestRequest("/IRCAMAPI/AdministratorIRCAM/GetAllArchivedApplications.php?callback=11", Method.GET);
            request.RequestFormat = DataFormat.Json;

            var response = client.Execute(request);
            if (response.StatusCode == HttpStatusCode.OK)
            {
                var returnedJson = response.Content.Replace("11(", "").Replace(")", "");
                allapps = JsonConvert.DeserializeObject<List<AllArchivedApplicationsModel>>(returnedJson);
            }

            // 🆕 NEW: Now fetch transfers linked to deleted attorneys
            var deletedTransfers = (from t in ctx.transferInfoTables
                                    join d in ctx.deletedattorneylogs
                                        on t.firm_owner equals d.AttorneyId
                                    select new AllArchivedApplicationsModel
                                    {
                                        AppNumber = t.AppNumber,
                                        physicalAddress = t.physicalAddress,
                                        transferType = t.transferType,
                                        propertyType = t.propertyType,
                                        ratesNumber = t.ratesNumber,
                                        App_Status = t.App_Status,
                                        sub_First = d.contactPerson,   // Example mapping
                                        sub_Last = d.law_Firm_Name     // Example mapping
                                    }).ToList();

            // Append them
            allapps.AddRange(deletedTransfers);

            // Return JSON
            var jdata = JsonConvert.SerializeObject(allapps);
            return Content(jdata, "application/json");
        }

        //public ActionResult displayAllArchivedApps(int? id)
        //{
        //    dynamic json = "";
        //    IRCAMEntities ctx = new IRCAMEntities();
        //    List<AllArchivedApplicationsModel> allapps = new List<AllArchivedApplicationsModel>();
        //    var rcsphpAPIURl = ConfigurationManager.AppSettings["RCSphpAPI"];


        //    var client = new RestClient(rcsphpAPIURl);
        //    var request = new RestRequest("/IRCAMAPI/AdministratorIRCAM/GetAllArchivedApplications.php?callback=11", Method.GET);
        //    request.RequestFormat = DataFormat.Json;

        //    var response = client.Execute(request);

        //    HttpStatusCode statusCode = response.StatusCode;
        //    int numericStatusCode = (int)statusCode;

        //    var status = response.StatusCode;
        //    if (numericStatusCode == 200)
        //    {
        //        var returnedJson = response.Content.Replace("11(", "");
        //        json = returnedJson.Replace(")", "");
        //        //json = JObject.Parse(json);
        //        allapps = JsonConvert.DeserializeObject<List<AllArchivedApplicationsModel>>(json);
        //    }
        //    else
        //    {
        //        json = "[]";
        //        json = JObject.Parse(json);
        //    }
        //    var jdata = JsonConvert.SerializeObject(allapps);
        //    return Content(jdata, "application/json");
        //}

        public ActionResult GetDocumentsByID(string folderName)
        {
            List<SearchDetail> SearchDetails = new List<SearchDetail>();
            DocumentsResponseModel allDocuments = new DocumentsResponseModel();
            IRCAMEntities iRCAM = new IRCAMEntities();

            var documents = iRCAM.tb_Attachment.ToList().FindAll(x => x.IDNo == folderName).ToList();

            int DCount = documents.Count();

            for (int i = 0; i < DCount; i++)
            {
                SearchDetails.Add(new SearchDetail
                {
                    OBJECT_ID = documents[i].FileName.Trim(),
                    Link_URL = documents[i].SharepointLink,
                    NAME = documents[i].FileName,
                    CREATION_DATE = (DateTime)documents[i].DateAdded,
                    DocumentType = documents[i].ContentType
                });
            }
            allDocuments.SearchDetails = SearchDetails;


            var jdata = JsonConvert.SerializeObject(allDocuments);
            return Content(jdata, "application/json");
        }
        public ActionResult CheckUserApplications(string serviceNo)
        {
            IRCAMEntities ctx = new IRCAMEntities();
            var reco = ctx.BO_RoundRobin.Where(x=>x.ServiceNo.Contains(serviceNo)).ToList();

            var jdata = JsonConvert.SerializeObject(reco);
            return Content(jdata, "application/json");
        }
        public ActionResult DeleteSubUsersByID(string id)
        {
            dynamic json = "";
            IRCAMEntities ctx = new IRCAMEntities();
            DocumentsResponseModel allDocuments = new DocumentsResponseModel();
            var rcsphpAPIURl = ConfigurationManager.AppSettings["RCSphpAPI"];


            var client = new RestClient(rcsphpAPIURl);
            var request = new RestRequest("/IRCAMAPI/SUBUSERS/DELETEUSERS.php?ID=" + id + "&callback=11", Method.GET);
            request.RequestFormat = DataFormat.Json;

            var response = client.Execute(request);

            HttpStatusCode statusCode = response.StatusCode;
            int numericStatusCode = (int)statusCode;

            var status = response.StatusCode;
            if (numericStatusCode == 200)
            {
                var returnedJson = response.Content.Replace("11(", "");
                json = returnedJson.Replace(")", "");
                //json = JObject.Parse(json);
                //allDocuments = JsonConvert.DeserializeObject<DocumentsResponseModel>(json);
            }
            else
            {
                json = "[]";
                json = "";
            }
            //var jdata = JsonConvert.SerializeObject(allDocuments);
            return Content(json, "application/json");
        }

        public ActionResult DeleteCurator(int id)
        {
            using (IRCAMEntities ctx = new IRCAMEntities())
            {
                var existingCurator = ctx.CuratorAccounts.Find(id);
                if (existingCurator != null)
                {
                    ctx.Entry(existingCurator).State = EntityState.Deleted;
                    ctx.SaveChanges();
                    return Content("Curator deleted successfully.");
                }
                else
                {
                    return Content("Error! Curator not found.");
                }
            }
        }


        public ActionResult DeleteCURATORByID(string id)
        {
            dynamic json = "";
            IRCAMEntities ctx = new IRCAMEntities();
            DocumentsResponseModel allDocuments = new DocumentsResponseModel();
            var rcsphpAPIURl = ConfigurationManager.AppSettings["RCSphpAPI"];


            var client = new RestClient(rcsphpAPIURl);
            var request = new RestRequest("/IRCAMAPI/SUBUSERS/DELETECURATOR.php?ID=" + id + "&callback=11", Method.GET);
            request.RequestFormat = DataFormat.Json;

            var response = client.Execute(request);

            HttpStatusCode statusCode = response.StatusCode;
            int numericStatusCode = (int)statusCode;

            var status = response.StatusCode;
            if (numericStatusCode == 200)
            {
                var returnedJson = response.Content.Replace("11(", "");
                json = returnedJson.Replace(")", "");
                //json = JObject.Parse(json);
                //allDocuments = JsonConvert.DeserializeObject<DocumentsResponseModel>(json);
            }
            else
            {
                json = "[]";
                json = "";
            }
            //var jdata = JsonConvert.SerializeObject(allDocuments);
            return Content(json, "application/json");
        }
        // pdf download //

        public async Task<ActionResult> PrintApplication(string app_number)
        {
            using (MemoryStream stream = new MemoryStream())
            {
                Document doc = new Document(PageSize.A4, 10, 10, 10, 10);
                PdfWriter.GetInstance(doc, stream);
                doc.Open();

                // Title with Application Number
                Paragraph title = new Paragraph($"Application: {app_number}\n\n",
                    FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16))
                {
                    Alignment = Element.ALIGN_CENTER
                };
                doc.Add(title);

                using (IRCAMEntities ctx = new IRCAMEntities())
                {
                    var reco = ctx.transferInfoTables.FirstOrDefault(x => x.AppNumber == app_number);
                    if (reco == null)
                    {
                        doc.Add(new Paragraph("No data found for the given application number."));
                        doc.Close();
                        return File(stream.ToArray(), "application/pdf", $"{app_number}.pdf");
                    }

                    Transfer transfer = new Transfer
                    {
                        AppNumber = reco.AppNumber,
                        propertyType = reco.propertyType,
                        sellingPrice = reco.sellingPrice.ToString(),
                        transferType = reco.transferType,
                        physicalAddress = reco.physicalAddress
                    };

                    var payInfo = ctx.PendingApprovalStagingTBLs.FirstOrDefault(z => z.APPLICATION_NO.Equals(app_number));
                    PayNumber payNumber = payInfo != null
                        ? new PayNumber { PAYINSLIP_NO_IN = payInfo.PAYINSLIP_NO_IN, App_Fee = payInfo.App_Fee.ToString() }
                        : new PayNumber();

                    var purchasers = ctx.PurchaserInfoTables.Where(b => b.AppNumber.Equals(app_number)).ToList();
                    var addresses = ctx.address_table.Where(b => b.AppNumber.Equals(app_number)).ToList();
                    var directors = await ctx.dynamicDataForDirectors
                        .Where(d => d.AppNumber.Equals(app_number))
                        .ToListAsync();
                    var comments = ctx.QueryApplicationTbs
                        .Where(d => d.AppNumber == app_number && d.queryType.Equals("Comment"))
                        .Join(ctx.tempUsers, q => q.user_id, u => u.id, (q, u) => new { q, u })
                        .ToList();

                    // Create Table
                    PdfPTable table = new PdfPTable(2) { WidthPercentage = 100 };

                    void AddRow(string key, string value)
                    {
                        table.AddCell(new PdfPCell(new Phrase(key, FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12)))
                        {
                            BackgroundColor = new BaseColor(230, 230, 230),
                            Padding = 5
                        });
                        table.AddCell(new PdfPCell(new Phrase(value ?? "N/A", FontFactory.GetFont(FontFactory.HELVETICA, 12)))
                        {
                            Padding = 5
                        });
                    }

                    // Add Transfer Details
                    AddRow("Application Number", transfer.AppNumber);
                    AddRow("Property Type", transfer.propertyType);
                    AddRow("Selling Price", "R " + transfer.sellingPrice);
                    AddRow("Transfer Type", transfer.transferType);
                    AddRow("Property Address", transfer.physicalAddress);

                    // Add Payment Details
                    AddRow("Payment Slip No", payNumber.PAYINSLIP_NO_IN);
                    AddRow("Application Fee", "R " + payNumber.App_Fee);

                    // Add Purchasers
                    foreach (var purchaser in purchasers)
                    {
                        AddRow("Purchaser Name", $"{purchaser.Pur_First} {purchaser.Pur_Last}");
                        AddRow("Purchaser ID", purchaser.Pur_ID_Num);
                        AddRow("Purchaser Email", purchaser.Pur_Email);
                        AddRow("Purchaser Phone", purchaser.Pur_Cell);
                    }

                    // Add Addresses
                    foreach (var address in addresses)
                    {
                        AddRow("Residential Address", address.Residential_Street_Address);
                        AddRow("City", address.Residential_City_town);
                        AddRow("Postal Code", address.Residential_Postal_code.ToString());
                    }

                    // Add Directors Info
                    foreach (var director in directors)
                    {
                        AddRow("Director Name", director.directorsName);
                        AddRow("Director ID", director.directorsIdNo);
                        AddRow("Company Name", director.businessComName);
                        AddRow("Business Reg No", director.businessRegNo);
                    }

                    // Add table to the document
                    doc.Add(table);

                    // Add Comments at the Bottom
                    if (comments.Any())
                    {
                        doc.Add(new Paragraph("\nComments\n", FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 14)));
                        PdfPTable commentTable = new PdfPTable(3) { WidthPercentage = 100 };
                        commentTable.AddCell(new PdfPCell(new Phrase("Username", FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12))) { BackgroundColor = new BaseColor(230, 230, 230) });
                        commentTable.AddCell(new PdfPCell(new Phrase("Comment", FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12))) { BackgroundColor = new BaseColor(230, 230, 230) });
                        commentTable.AddCell(new PdfPCell(new Phrase("Date", FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12))) { BackgroundColor = new BaseColor(230, 230, 230) });

                        foreach (var comment in comments)
                        {
                            commentTable.AddCell(new PdfPCell(new Phrase(comment.u.Username, FontFactory.GetFont(FontFactory.HELVETICA, 12))));
                            commentTable.AddCell(new PdfPCell(new Phrase(comment.q.queryComm, FontFactory.GetFont(FontFactory.HELVETICA, 12))));
                            commentTable.AddCell(new PdfPCell(new Phrase(comment.q.createdDate.ToString("yyyy-MM-dd HH:mm:ss"), FontFactory.GetFont(FontFactory.HELVETICA, 12))));
                        }

                        doc.Add(commentTable);
                    }
                }

                doc.Close();
                return File(stream.ToArray(), "application/pdf", $"{app_number}.pdf");
            }
        }


        //end pdf download//
        public ActionResult GetSubUsersByID(string DPID)
        {
            dynamic json = "";
            IRCAMEntities ctx = new IRCAMEntities();
            List<SUBUSERSModel> allDocuments = new List<SUBUSERSModel>();
            var rcsphpAPIURl = ConfigurationManager.AppSettings["RCSphpAPI"];


            var client = new RestClient(rcsphpAPIURl);
            var request = new RestRequest("/IRCAMAPI/SUBUSERS/GETSAVEDUSERS.php?DPID=" + DPID + "&callback=11", Method.GET);
            request.RequestFormat = DataFormat.Json;

            var response = client.Execute(request);

            HttpStatusCode statusCode = response.StatusCode;
            int numericStatusCode = (int)statusCode;

            var status = response.StatusCode;
            if (numericStatusCode == 200)
            {
                var returnedJson = response.Content.Replace("11(", "");
                json = returnedJson.Replace(")", "");
                //json = JObject.Parse(json);
                allDocuments = JsonConvert.DeserializeObject<List<SUBUSERSModel>>(json);
            }
            else
            {
                json = "[]";
                json = JObject.Parse(json);
            }
            var jdata = JsonConvert.SerializeObject(allDocuments);
            return Content(jdata, "application/json");
        }



        //when u populate the currators in the modal after clickinf edit
        public ActionResult GetCuratorsBy_the_ID(string id)
        {
            IRCAMEntities ctx = new IRCAMEntities();
            int attorneyID = Convert.ToInt32(id);
            //var record = new List<sub_users>();
            var record = (from d in ctx.CuratorAccounts
                          where d.id == attorneyID
                          select new
                          {

                              id = d.id,
                              Lastname = d.Lastname,
                              Firstname = d.Firstname,
                              IDnumber = d.IDnumber,
                              CellNo = d.CellNo,
                              EmailAddress = d.EmailAddress,
                              ServiceNumber = d.ServiceNumber,
                              NetworkID = d.NetworkID,
                              PracticeNumber = d.PracticeNumber,
                              FCCNo = d.FCCNo,
                              FirmName = d.FirmName,
                              UserRole = d.UserRole

                          }).ToList();


            return Content(JsonConvert.SerializeObject(record), "application/json");
        }
        public ActionResult GetCurators()
        {
            IRCAMEntities ctx = new IRCAMEntities();
            // int attorneyID = Convert.ToInt32(id);
            // var record = new List<sub_users>();
            var record = (from d in ctx.CuratorAccounts
                              // where d.id == attorneyID
                          select new
                          {

                              id = d.id,
                              Lastname = d.Lastname,
                              Firstname = d.Firstname,
                              IDnumber = d.IDnumber,
                              CellNo = d.CellNo,
                              EmailAddress = d.EmailAddress,
                              ServiceNumber = d.ServiceNumber,
                              NetworkID = d.NetworkID,
                              PracticeNumber = d.PracticeNumber,
                              FCCNo = d.FCCNo,
                              FirmName = d.FirmName,
                              UserRole = d.UserRole

                          }).ToList();


            return Content(JsonConvert.SerializeObject(record), "application/json");
        }

        public ActionResult CheckServiceNumber(string ServiceNumber)
        {
            dynamic json = "";
            IRCAMEntities ctx = new IRCAMEntities();
            CheckServiceNumberModel allDocuments = new CheckServiceNumberModel();
            var rcsEmployeeApi = ConfigurationManager.AppSettings["RCSWebAPI"];


            var client = new RestClient(rcsEmployeeApi);
            var request = new RestRequest("/api/employee/getbyserviceno?serviceNo=" + ServiceNumber + "&callback=11", Method.GET);
            request.RequestFormat = DataFormat.Json;

            var response = client.Execute(request);

            HttpStatusCode statusCode = response.StatusCode;
            int numericStatusCode = (int)statusCode;

            var status = response.StatusCode;
            if (numericStatusCode == 200)
            {
                var returnedJson = response.Content.Replace("11(", "");
                json = returnedJson.Replace(")", "");
                //json = JObject.Parse(json);
                allDocuments = JsonConvert.DeserializeObject<CheckServiceNumberModel>(json);
            }
            else
            {
                json = "{}";
                json = JObject.Parse(json);
            }
            var jdata = JsonConvert.SerializeObject(allDocuments);
            return Content(jdata, "application/json");
        }

        public ActionResult GetAllRoundRobin(string id)
        {
            dynamic json = "";
            IRCAMEntities ctx = new IRCAMEntities();
            List<AllRoundRobinModel> allDocuments = new List<AllRoundRobinModel>();
            var rcsphpAPIURl = ConfigurationManager.AppSettings["RCSphpAPI"];


            var client = new RestClient(rcsphpAPIURl);
            var request = new RestRequest("/IRCAMAPI/SUBUSERS/GETSAVEDPRINCIPALC.php?DPID=" + id + "&callback=11", Method.GET);
            request.RequestFormat = DataFormat.Json;

            var response = client.Execute(request);

            HttpStatusCode statusCode = response.StatusCode;
            int numericStatusCode = (int)statusCode;

            var status = response.StatusCode;
            if (numericStatusCode == 200)
            {
                var returnedJson = response.Content.Replace("11(", "");
                json = returnedJson.Replace(")", "");
                //json = JObject.Parse(json);
                allDocuments = JsonConvert.DeserializeObject<List<AllRoundRobinModel>>(json);
            }
            else
            {
                json = "[]";
                json = JObject.Parse(json);
            }
            var jdata = JsonConvert.SerializeObject(allDocuments);
            return Content(jdata, "application/json");
        }
        public ActionResult ExcludeReason(string ServiceNo)
        {
            dynamic json = "";
            IRCAMEntities ctx = new IRCAMEntities();
            List<ExcludeReasonModel> allDocuments = new List<ExcludeReasonModel>();
            var rcsphpAPIURl = ConfigurationManager.AppSettings["RCSphpAPI"];


            var client = new RestClient(rcsphpAPIURl);
            var request = new RestRequest("/IRCAMAPI/SUBUSERS/ExcludeReason.php?ServiceNo=" + ServiceNo + "&callback=11", Method.GET);
            request.RequestFormat = DataFormat.Json;

            var response = client.Execute(request);

            HttpStatusCode statusCode = response.StatusCode;
            int numericStatusCode = (int)statusCode;

            var status = response.StatusCode;
            if (numericStatusCode == 200)
            {
                var returnedJson = response.Content.Replace("11(", "");
                json = returnedJson.Replace(")", "");
                //json = JObject.Parse(json);
                allDocuments = JsonConvert.DeserializeObject<List<ExcludeReasonModel>>(json);
            }
            else
            {
                json = "[]";
                json = JObject.Parse(json);
            }
            var jdata = JsonConvert.SerializeObject(allDocuments);
            return Content(jdata, "application/json");
        }


        public ActionResult GetAllClerks()
        {
            dynamic json = "";
            IRCAMEntities ctx = new IRCAMEntities();
            List<AllClerksModel> allDocuments = new List<AllClerksModel>();
            var rcsphpAPIURl = ConfigurationManager.AppSettings["RCSphpAPI"];


            var client = new RestClient(rcsphpAPIURl);
            var request = new RestRequest("/IRCAMAPI/AdministratorIRCAM/GETAllPrincipalClerks.php?callback=11", Method.GET);
            request.RequestFormat = DataFormat.Json;

            var response = client.Execute(request);

            HttpStatusCode statusCode = response.StatusCode;
            int numericStatusCode = (int)statusCode;

            var status = response.StatusCode;
            if (numericStatusCode == 200)
            {
                var returnedJson = response.Content.Replace("11(", "");
                json = returnedJson.Replace(")", "");
                //json = JObject.Parse(json);
                allDocuments = JsonConvert.DeserializeObject<List<AllClerksModel>>(json);
            }
            else
            {
                json = "[]";
                json = JObject.Parse(json);
            }
            var jdata = JsonConvert.SerializeObject(allDocuments);
            return Content(jdata, "application/json");
        }


        public ActionResult GetAllAttorneyFirms()
        {
            dynamic json = "";
            IRCAMEntities ctx = new IRCAMEntities();
            List<FirmInfo> allDocuments = new List<FirmInfo>();
            var rcsphpAPIURl = ConfigurationManager.AppSettings["RCSphpAPI"];


            var client = new RestClient(rcsphpAPIURl);
            var request = new RestRequest("/IRCAMAPI/AdministratorIRCAM/GetAttorneyFirms.php?callback=11", Method.GET);
            request.RequestFormat = DataFormat.Json;

            var response = client.Execute(request);

            HttpStatusCode statusCode = response.StatusCode;
            int numericStatusCode = (int)statusCode;

            var status = response.StatusCode;
            if (numericStatusCode == 200)
            {
                var returnedJson = response.Content.Replace("11(", "");
                json = returnedJson.Replace(")", "");
                //json = JObject.Parse(json);
                allDocuments = JsonConvert.DeserializeObject<List<FirmInfo>>(json);
            }
            else
            {
                json = "[]";
                json = JObject.Parse(json);
            }
            var jdata = JsonConvert.SerializeObject(allDocuments);
            return Content(jdata, "application/json");
        }


        public ActionResult CuratorDetails(string id)
        {
            dynamic json = "";
            IRCAMEntities ctx = new IRCAMEntities();
            List<CuratorDetails> allDocuments = new List<CuratorDetails>();
            var rcsphpAPIURl = ConfigurationManager.AppSettings["RCSphpAPI"];


            var client = new RestClient(rcsphpAPIURl);
            var request = new RestRequest("/IRCAMAPI/SUBUSERS/GETCURATOR.php?ID=" + id + "&callback=11", Method.GET);
            request.RequestFormat = DataFormat.Json;

            var response = client.Execute(request);

            HttpStatusCode statusCode = response.StatusCode;
            int numericStatusCode = (int)statusCode;

            var status = response.StatusCode;
            if (numericStatusCode == 200)
            {
                var returnedJson = response.Content.Replace("11(", "");
                json = returnedJson.Replace(")", "");
                //json = JObject.Parse(json);
                allDocuments = JsonConvert.DeserializeObject<List<CuratorDetails>>(json);
            }
            else
            {
                json = "[]";
                json = JObject.Parse(json);
            }
            var jdata = JsonConvert.SerializeObject(allDocuments);
            return Content(jdata, "application/json");
        }


        public ActionResult GetAllCommunications(string APP_REF)
        {
            dynamic json = "";
            IRCAMEntities ctx = new IRCAMEntities();
            List<AllCommunicationModel> allDocuments = new List<AllCommunicationModel>();
            var rcsphpAPIURl = ConfigurationManager.AppSettings["RCSphpAPI"];


            var client = new RestClient(rcsphpAPIURl);
            var request = new RestRequest("/IRCAMAPI/AdministratorIRCAM/BOandAttorney.php?APP_REF=" + APP_REF + "&callback=11", Method.GET);
            request.RequestFormat = DataFormat.Json;

            var response = client.Execute(request);

            HttpStatusCode statusCode = response.StatusCode;
            int numericStatusCode = (int)statusCode;

            var status = response.StatusCode;
            if (numericStatusCode == 200)
            {
                var returnedJson = response.Content.Replace("11(", "");
                json = returnedJson.Replace(")", "");
                //json = JObject.Parse(json);
                allDocuments = JsonConvert.DeserializeObject<List<AllCommunicationModel>>(json);
            }
            else
            {
                json = "[]";
                json = JObject.Parse(json);
            }
            var jdata = JsonConvert.SerializeObject(allDocuments);
            return Content(jdata, "application/json");
        }

        public ActionResult DepartmentandAttorney(string APP_REF)
        {
            dynamic json = "";
            IRCAMEntities ctx = new IRCAMEntities();
            List<DepartmentandAttorneyModel> allDocuments = new List<DepartmentandAttorneyModel>();
            var rcsphpAPIURl = ConfigurationManager.AppSettings["RCSphpAPI"];


            var client = new RestClient(rcsphpAPIURl);
            var request = new RestRequest("/IRCAMAPI/AdministratorIRCAM/DepartmentandAttorney.php?APP_REF=" + APP_REF + "&callback=11", Method.GET);
            request.RequestFormat = DataFormat.Json;

            var response = client.Execute(request);

            HttpStatusCode statusCode = response.StatusCode;
            int numericStatusCode = (int)statusCode;

            var status = response.StatusCode;
            if (numericStatusCode == 200)
            {
                var returnedJson = response.Content.Replace("11(", "");
                json = returnedJson.Replace(")", "");
                //json = JObject.Parse(json);
                allDocuments = JsonConvert.DeserializeObject<List<DepartmentandAttorneyModel>>(json);
            }
            else
            {
                json = "[]";
                json = JObject.Parse(json);
            }
            var jdata = JsonConvert.SerializeObject(allDocuments);
            return Content(jdata, "application/json");
        }

        public ActionResult BOandDepartment(string APP_REF)
        {
            dynamic json = "";
            IRCAMEntities ctx = new IRCAMEntities();
            List<AllCommunicationModel> allDocuments = new List<AllCommunicationModel>();
            var rcsphpAPIURl = ConfigurationManager.AppSettings["RCSphpAPI"];


            var client = new RestClient(rcsphpAPIURl);
            var request = new RestRequest("/IRCAMAPI/AdministratorIRCAM/BOandDepartment.php?APP_REF=" + APP_REF + "&callback=11", Method.GET);
            request.RequestFormat = DataFormat.Json;

            var response = client.Execute(request);

            HttpStatusCode statusCode = response.StatusCode;
            int numericStatusCode = (int)statusCode;

            var status = response.StatusCode;
            if (numericStatusCode == 200)
            {
                var returnedJson = response.Content.Replace("11(", "");
                json = returnedJson.Replace(")", "");
                //json = JObject.Parse(json);
                allDocuments = JsonConvert.DeserializeObject<List<AllCommunicationModel>>(json);
            }
            else
            {
                json = "[]";
                json = JObject.Parse(json);
            }
            var jdata = JsonConvert.SerializeObject(allDocuments);
            return Content(jdata, "application/json");
        }

        public ActionResult DepartmenttoDepartment(string APP_REF)
        {
            dynamic json = "";
            IRCAMEntities ctx = new IRCAMEntities();
            List<AllCommunicationModel> allDocuments = new List<AllCommunicationModel>();
            var rcsphpAPIURl = ConfigurationManager.AppSettings["RCSphpAPI"];


            var client = new RestClient(rcsphpAPIURl);
            var request = new RestRequest("/IRCAMAPI/AdministratorIRCAM/DepartmenttoDepartment.php?APP_REF=" + APP_REF + "&callback=11", Method.GET);
            request.RequestFormat = DataFormat.Json;

            var response = client.Execute(request);

            HttpStatusCode statusCode = response.StatusCode;
            int numericStatusCode = (int)statusCode;

            var status = response.StatusCode;
            if (numericStatusCode == 200)
            {
                var returnedJson = response.Content.Replace("11(", "");
                json = returnedJson.Replace(")", "");
                //json = JObject.Parse(json);
                allDocuments = JsonConvert.DeserializeObject<List<AllCommunicationModel>>(json);
            }
            else
            {
                json = "[]";
                json = JObject.Parse(json);
            }
            var jdata = JsonConvert.SerializeObject(allDocuments);
            return Content(jdata, "application/json");
        }

        public ActionResult GETDepartmentApprovals(string APP_REF)
        {
            dynamic json = "";
            IRCAMEntities ctx = new IRCAMEntities();
            List<DepartmentApprovalModels> allDocuments = new List<DepartmentApprovalModels>();
            var rcsphpAPIURl = ConfigurationManager.AppSettings["RCSphpAPI"];


            var client = new RestClient(rcsphpAPIURl);
            var request = new RestRequest("/IRCAMAPI/AdministratorIRCAM/GETDepartmentApprovals.php?DID=" + APP_REF + "&callback=11", Method.GET);
            request.RequestFormat = DataFormat.Json;

            var response = client.Execute(request);

            HttpStatusCode statusCode = response.StatusCode;
            int numericStatusCode = (int)statusCode;

            var status = response.StatusCode;
            if (numericStatusCode == 200)
            {
                var returnedJson = response.Content.Replace("11(", "");
                var jsons = returnedJson.Replace(")", "");
                var newJson = jsons.Replace(";", "");

                //json = JObject.Parse(newJson);
                allDocuments = JsonConvert.DeserializeObject<List<DepartmentApprovalModels>>(newJson);
            }
            else
            {
                json = "[]";
                json = JObject.Parse(json);
            }
            var jdata = JsonConvert.SerializeObject(allDocuments);
            return Content(jdata, "application/json");
        }
        public ActionResult FailurePerDepartment(string DID, string REF)
        {
            dynamic json = "";
            IRCAMEntities ctx = new IRCAMEntities();
            List<FailureReasonModel> allDocuments = new List<FailureReasonModel>();
            var rcsphpAPIURl = ConfigurationManager.AppSettings["RCSphpAPI"];


            var client = new RestClient(rcsphpAPIURl);
            var request = new RestRequest("/IRCAMAPI/AdministratorIRCAM/FailurePerDepartment.php?DID=" + DID + "&REF=" + REF + "& callback=11", Method.GET);
            request.RequestFormat = DataFormat.Json;

            var response = client.Execute(request);

            HttpStatusCode statusCode = response.StatusCode;
            int numericStatusCode = (int)statusCode;

            var status = response.StatusCode;
            if (numericStatusCode == 200)
            {
                var returnedJson = response.Content.Replace("11(", "");
                json = returnedJson.Replace(")", "");
                //json = JObject.Parse(json);
                allDocuments = JsonConvert.DeserializeObject<List<FailureReasonModel>>(json);
            }
            else
            {
                json = "[]";
                json = JObject.Parse(json);
            }
            var jdata = JsonConvert.SerializeObject(allDocuments);
            return Content(jdata, "application/json");
        }
        public ActionResult DepartmentPerDepartment(string REF)
        {
            dynamic json = "";
            IRCAMEntities ctx = new IRCAMEntities();
            List<DepartmentToDepartmentFailureReasonModel> allDocuments = new List<DepartmentToDepartmentFailureReasonModel>();
            var rcsphpAPIURl = ConfigurationManager.AppSettings["RCSphpAPI"];


            var client = new RestClient(rcsphpAPIURl);
            var request = new RestRequest("/IRCAMAPI/AdministratorIRCAM/DepartmenttoDepartment.php?APP_REF=" + REF + "& callback=11", Method.GET);
            request.RequestFormat = DataFormat.Json;

            var response = client.Execute(request);

            HttpStatusCode statusCode = response.StatusCode;
            int numericStatusCode = (int)statusCode;

            var status = response.StatusCode;
            if (numericStatusCode == 200)
            {
                var returnedJson = response.Content.Replace("11(", "");
                json = returnedJson.Replace(")", "");
                //json = JObject.Parse(json);
                allDocuments = JsonConvert.DeserializeObject<List<DepartmentToDepartmentFailureReasonModel>>(json);
            }
            else
            {
                json = "[]";
                json = JObject.Parse(json);
            }
            var jdata = JsonConvert.SerializeObject(allDocuments);
            return Content(jdata, "application/json");
        }

        public ActionResult UpdateLawCheck(string UserID, string email, string reason, string serviceNumber, string fullname)
        {
            IRCAMEntities ctx = new IRCAMEntities();
            Models.IRCAMDBModels.AppSetting RCSBaseURL = new Models.IRCAMDBModels.AppSetting();
            Models.IRCAMDBModels.AppSetting RCSResetPassword = new Models.IRCAMDBModels.AppSetting();
            Models.IRCAMDBModels.AppSetting RCSResetPasswordExpiryTime = new Models.IRCAMDBModels.AppSetting();
            //List<SUBUSERSModel> allDocuments = new List<SUBUSERSModel>();
            var rcsphpAPIURl = ConfigurationManager.AppSettings["RCSphpAPI"];
            string[] parameters = UserID.Split(';');
            string subIdNumber = parameters[0];
            var user = ctx.sub_users.FirstOrDefault(u => u.Sub_IdNum == subIdNumber && u.sub_Email == email);

            if (user != null)
            {
               
                if (!ctx.tb_Attachment.Any(x => x.IDNo == user.Sub_IdNum))
                    return Json("2", JsonRequestBehavior.AllowGet);

                try
                {
                    user.lawCheck = "1";
                    ctx.sub_users.AddOrUpdate(user);
                    ctx.SaveChanges();
                    //update comments table 
                    var verifyComment = new lawfirm_decline_comments
                    {
                        comment_text = reason,
                        commented_by = serviceNumber,
                        commenter_email = UserID,  // Storing UserID as the identifier
                        law_firm_name = email,
                        comment_date = DateTime.Now,
                        action="Verify"
                    };

                    ctx.lawfirm_decline_comments.Add(verifyComment);
                    ctx.SaveChanges();

                    //send email
                    RCSBaseURL = ctx.AppSettings.FirstOrDefault(o => o.Key == AppSettingKeys.RCSBaseURL);
                    RCSResetPassword = ctx.AppSettings.FirstOrDefault(o => o.Key == AppSettingKeys.AttoneryLogin);


                    var fullURI = String.Format("{0}{1}", RCSBaseURL.Value, RCSResetPassword.Value);


                    RCSEmail mail = new RCSEmail();
                    mail.GeneretaVeriefiedAttorneyEmail(fullname, email, "RCS Registration", fullURI);
                  

                    return Json("1", JsonRequestBehavior.AllowGet); 
                }
                catch (Exception ex)
                {
                    
                    return Json("0", JsonRequestBehavior.AllowGet);
                }
            }
            else
            {
                
                return Json("0", JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult SystemUserDetails(string id)
        {

            IRCAMEntities ctx = new IRCAMEntities();
            int systemUserID = Convert.ToInt32(id);

            var record = (from subUser in ctx.SubUserAccounts
                          join tempUser in ctx.tempUsers
                          on subUser.ServiceNo equals tempUser.ServiceNo.ToString()
                          where subUser.id == systemUserID
                          select new
                          {
                              id = subUser.id,
                              //UserRole = tempUser.Role,
                              UserRole = subUser.UserRole,
                              LastName = subUser.LastName,
                              FirstName = subUser.FirstName,
                              IDNo = subUser.IDNo,
                              CellNo = subUser.CellNo,
                              EmailAddress = subUser.EmailAddress,
                              ServiceNo = subUser.ServiceNo,
                              NetworkIDNo = subUser.NetworkIDNo,
                              isActive = subUser.isActive,
                              DepartmentID = subUser.DepartmentID,
                              // fields from tempUsers
                              Username = tempUser.Username,


                          }).ToList();

            return Content(JsonConvert.SerializeObject(record), "application/json");

        }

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

        public ActionResult AddBOuser(string sLN, string sFN, string sID, string NID, string SNO, string Cell, string Email, string DIP, string UserRole, string dabbr)
        {
            try
            {
                using (IRCAMEntities ctx = new IRCAMEntities())
                {
                    // Check for duplicates in C# before calling the API
                     var existingUser = ctx.SubUserAccounts
                     .FirstOrDefault(x => x.ServiceNo == SNO || x.EmailAddress == Email || x.IDNo == sID);

                        if (existingUser != null)
                        {
                            string duplicateField = "";
                            if (existingUser.ServiceNo == SNO)
                                duplicateField = "Service number";
                            else if (existingUser.EmailAddress == Email)
                                duplicateField = "Email address";
                            else if (existingUser.IDNo == sID)
                                duplicateField = "Username";

                            return Content("\"User Not Added - " + duplicateField + " already exists\"", "application/json");
                        }

                    


                    var rcsphpAPIURl = ConfigurationManager.AppSettings["RCSphpAPI"];

                    string tempPassword = GeneratePassword();

                    var client = new RestClient(rcsphpAPIURl);

                    var request = new RestRequest(
                        "/IRCAMAPI/SUBUSERS/SaveUser.php?sLN=" + sLN +
                        "&sFN=" + sFN +
                        "&sID=" + sID +
                        "&NID=" + NID +
                        "&SNO=" + SNO +
                        "&Cell=" + Cell +
                        "&Email=" + Email +
                        "&DIP=" + DIP +
                        "&UserRole=" + UserRole +
                        "&dabbr=" + dabbr +
                        "&Password=" + tempPassword +
                        "&MustChangePassword=1",
                        Method.POST
                    );

                    request.RequestFormat = DataFormat.Json;

                    var response = client.Execute(request);

                    if ((int)response.StatusCode != 200 || string.IsNullOrEmpty(response.Content))
                        return Content("\"User Not Added\"", "application/json");

                    var raw = response.Content;

                    var start = raw.IndexOf('(');
                    var end = raw.LastIndexOf(')');

                    if (start < 0 || end < 0 || end <= start)
                        return Content("\"User Not Added\"", "application/json");

                    var jsonString = raw.Substring(start + 1, end - start - 1);

                    var obj = Newtonsoft.Json.Linq.JObject.Parse(jsonString);

                    bool success = obj["success"] != null && (bool)obj["success"];

                    string message = obj["message"]?.ToString();

                    
                    if (!success)
                        return Content("\"User Not Added\"", "application/json");

                    

                    var tempUser = ctx.tempUsers.FirstOrDefault(x => x.ServiceNo.ToString() == SNO);

                    if (tempUser == null)
                        return Content("\"User Not Added\"", "application/json");

                    string resetCode = Guid.NewGuid().ToString();

                    int expiryMinutes = int.Parse(
                        ctx.AppSettings.FirstOrDefault(x =>
                            x.Key == AppSettingKeys.RCSResetPasswordExpiryTime
                        ).Value
                    );

                    tempUser.ResetToken = resetCode;
                    tempUser.FromDate = DateTime.UtcNow;
                    tempUser.ToDate = DateTime.UtcNow.AddMinutes(expiryMinutes);
                    tempUser.IsFirstLogin = true;

                    ctx.Entry(tempUser).State = EntityState.Modified;
                    ctx.SaveChanges();

                    var baseUrl = ctx.AppSettings
                        .FirstOrDefault(x => x.Key == AppSettingKeys.RCSBaseURL).Value;

                    var resetPath = ctx.AppSettings
                        .FirstOrDefault(x => x.Key == AppSettingKeys.BackOfficeNewUserEmail).Value;

                    var fullURI = $"{baseUrl}{resetPath}?u={HttpUtility.UrlEncode(resetCode)}";

                    RCSEmail mail = new RCSEmail();

                    mail.GenerateBackOfficeNewUserEmail(
                        sLN,
                        Email,
                        "RCS BackOffice - Activate Your Account",
                        $"{sFN} {sLN}",
                        fullURI,
                        null
                    );

                    return Content("\"User Added Successfully\"", "application/json");
                }
            }
            catch
            {
                return Content("\"User Not Added\"", "application/json");
            }
        }

      
        public JsonResult ManageApplications(string appNum, string passedStatus)
        {
            IRCAMEntities ctx = new IRCAMEntities();
           // IRCAMEntities ctxv = new IRCAMEntities();

            var reco = ctx.transferInfoTables.FirstOrDefault(x => x.AppNumber.Equals(appNum));
     
            var reco_two = ctx.DepartmentApprovals.FirstOrDefault(x => x.ApplicationNumber.Equals(appNum));
            var isDeleted = 0;
            if (reco != null && reco_two!= null)
            {
                reco.App_Status = passedStatus;
                reco.con_Com = $"{passedStatus} by BO";
                reco.isArchived = true;
                ctx.Entry(reco).State = EntityState.Modified;
                ctx.SaveChanges();

                reco_two.isActioned = 1;
                ctx.Entry(reco_two).State = EntityState.Modified;
                ctx.SaveChanges();

                

                isDeleted = 1;

            
            }
            else
            {
                isDeleted = 0;
            }

            return Json(isDeleted, JsonRequestBehavior.AllowGet);
        }
        


        public ActionResult AddCurator(string sLN, string sFN, string sID, string NID, string SNO, string Cell, string Email, string PN, string FCCNo, string FiName)
        {
            dynamic json = "";
            IRCAMEntities ctx = new IRCAMEntities();
            //List<SUBUSERSModel> allDocuments = new List<SUBUSERSModel>();
            var rcsphpAPIURl = ConfigurationManager.AppSettings["RCSphpAPI"];


            var client = new RestClient(rcsphpAPIURl);
            var request = new RestRequest("/IRCAMAPI/SUBUSERS/SaveCurator.php?sLN=" + sLN + "&sFN=" + sFN + "&sID=" + sID + "&NID=" + NID + "&SNO=" + SNO + "&Cell=" + Cell + "&Email=" + Email + "&PN=" + PN + "&FCCNo=" + FCCNo + "&FiName=" + FiName + "&callback=11", Method.GET);
            request.RequestFormat = DataFormat.Json;

            var response = client.Execute(request);

            HttpStatusCode statusCode = response.StatusCode;
            int numericStatusCode = (int)statusCode;

            var status = response.StatusCode;
            if (numericStatusCode == 200)
            {
                var returnedJson = response.Content.Replace("11(", "");
                json = returnedJson.Replace(")", "");
                //json = JObject.Parse(json);
                //allDocuments = JsonConvert.DeserializeObject<List<SUBUSERSModel>>(json);
            }
            else
            {
                // json = "[]";
                json = "";
            }
            //var jdata = JsonConvert.SerializeObject(allDocuments);
            return Content(json, "application/json");
        }

        [HttpPost]
        public ActionResult UpdateCurator11(int id, string lastname, string firstname, string idnumber, string cellno, string emailAddress, string serviceNumber, string networkID, string practiceNumber, string fccNo, string firmName, string userRole)
        {
            IRCAMEntities ctx = new IRCAMEntities();

            try
            {
                var existingCurator = ctx.CuratorAccounts.FirstOrDefault(c => c.id == id);

                if (existingCurator != null)
                {
                    existingCurator.Lastname = lastname;
                    existingCurator.Firstname = firstname;
                    existingCurator.IDnumber = idnumber;
                    existingCurator.CellNo = cellno;
                    existingCurator.EmailAddress = emailAddress;
                    existingCurator.ServiceNumber = serviceNumber;
                    existingCurator.NetworkID = networkID;
                    existingCurator.PracticeNumber = practiceNumber;
                    existingCurator.FCCNo = fccNo;
                    existingCurator.FirmName = firmName;
                    existingCurator.UserRole = "Curator";

                    ctx.SaveChanges();

                    return Content("Curator updated successfully.");
                }
                else
                {
                    return Content("Curator not found.");
                }
            }
            catch (Exception ex)
            {
                return Content("Error updating curator: " + ex.Message);
            }
        }
        [HttpPost]
        public ActionResult UpdateSystemUser11(int id, string lastname, string ServiceNo, string Firstname, string emailAddress, string userRole)
        {
            IRCAMEntities ctx = new IRCAMEntities();

            try
            {
                var existinguser = ctx.SubUserAccounts.FirstOrDefault(c => c.id == id);

                if (existinguser != null)
                {

                    existinguser.LastName = lastname;
                    existinguser.FirstName = Firstname;
                    existinguser.UserRole = userRole;
                    existinguser.IDNo = ServiceNo;
                    existinguser.EmailAddress = emailAddress;
                    ctx.SaveChanges();

                    //update temp table

                    using (IRCAMEntities iRCAMEntities = new IRCAMEntities())
                    {
                        int idx = Convert.ToInt32(ServiceNo);
                        tempUser user = iRCAMEntities.tempUsers.FirstOrDefault(u => u.ServiceNo == idx);
                        if (user != null)
                        {
                            user.Username = user.Username;
                            user.Role = userRole;
                            iRCAMEntities.tempUsers.AddOrUpdate(user);
                            iRCAMEntities.SaveChanges();
                        }
                    }

                    return Content("Curator updated successfully.");
                }
                else
                {
                    return Content("Curator not found.");
                }
            }
            catch (Exception ex)
            {
                return Content("Error updating curator: " + ex.Message);
            }
        }
        public ActionResult UpdateSystemUsers(string EmailAddress, string UserRole, string id, string ServiceNo,string username)
        {
            dynamic json = "";
            var rcsphpAPIURl = ConfigurationManager.AppSettings["RCSphpAPI"];


            var client = new RestClient(rcsphpAPIURl);
            string path = "/IRCAMAPI/SUBUSERS/updateUsers.php?&EmailAddress=" + EmailAddress + "&UserRole=" + UserRole + "&id=" + id + "&ServiceNo=" + ServiceNo +"&callback=11";
            var request = new RestRequest(path, Method.GET);



            request.RequestFormat = DataFormat.Json;

            var response = client.Execute(request);

            HttpStatusCode statusCode = response.StatusCode;
            int numericStatusCode = (int)statusCode;

            var status = response.StatusCode;
            if (numericStatusCode == 200)
            {
                using(IRCAMEntities iRCAMEntities = new IRCAMEntities())
                {
                    int idx= Convert.ToInt32(ServiceNo);
                    tempUser user = iRCAMEntities.tempUsers.FirstOrDefault(u=> u.ServiceNo== idx);
                    if(user != null)
                    {
                        user.Username = username;
                        user.Role = UserRole;
                        iRCAMEntities.tempUsers.AddOrUpdate(user);
                        iRCAMEntities.SaveChanges();
                    }
                }
                var returnedJson = response.Content.Replace("11(", "");
                json = returnedJson.Replace(")", "");
                //json = JObject.Parse(json);
                //allDocuments = JsonConvert.DeserializeObject<List<SUBUSERSModel>>(json);
            }
            else
            {
                // json = "[]";
                json = "";
            }
            //var jdata = JsonConvert.SerializeObject(allDocuments);
            return Content(json, "application/json");
        }



        public ActionResult ExcludeRoundRobin(string ServiceNo, string FromDate, string ToDate, string ExclusionReason)
        {
            dynamic json = "";
            IRCAMEntities ctx = new IRCAMEntities();
            //List<SUBUSERSModel> allDocuments = new List<SUBUSERSModel>();
            var rcsphpAPIURl = ConfigurationManager.AppSettings["RCSphpAPI"];


            var client = new RestClient(rcsphpAPIURl);
            var request = new RestRequest("/IRCAMAPI/SUBUSERS/ExcludeRoundRobin.php?ServiceNo=" + ServiceNo + "&FromDate=" + FromDate + "&ToDate=" + ToDate + "&ExclusionReason=" + ExclusionReason + "&callback=11", Method.GET);
            request.RequestFormat = DataFormat.Json;

            var response = client.Execute(request);

            HttpStatusCode statusCode = response.StatusCode;
            int numericStatusCode = (int)statusCode;

            var status = response.StatusCode;
            if (numericStatusCode == 200)
            {
                var returnedJson = response.Content.Replace("11(", "");
                json = returnedJson.Replace(")", "");
                //json = JObject.Parse(json);
                //allDocuments = JsonConvert.DeserializeObject<List<SUBUSERSModel>>(json);
            }
            else
            {
                // json = "[]";
                json = "";
            }
            //var jdata = JsonConvert.SerializeObject(allDocuments);
            return Content(json, "application/json");
        }



        public ActionResult ReinstateRoundRobin(string ServiceNo)
        {
            dynamic json = "";
            IRCAMEntities ctx = new IRCAMEntities();

            // Update the ToDate to today's date for the given ServiceNo
            var today = DateTime.Today;
            var serviceNo = int.Parse(ServiceNo);
            var userToUpdate = ctx.tempUsers.FirstOrDefault(u => u.ServiceNo == serviceNo);
            if (userToUpdate != null)
            {
                userToUpdate.ToDate = today;
                ctx.SaveChanges();
            }
            //List<SUBUSERSModel> allDocuments = new List<SUBUSERSModel>();
            var rcsphpAPIURl = ConfigurationManager.AppSettings["RCSphpAPI"];


            var client = new RestClient(rcsphpAPIURl);
            var request = new RestRequest("/IRCAMAPI/SUBUSERS/ReinstateRoundRobin.php?ServiceNo=" + ServiceNo + "&callback=11", Method.GET);
            request.RequestFormat = DataFormat.Json;

            var response = client.Execute(request);

            HttpStatusCode statusCode = response.StatusCode;
            int numericStatusCode = (int)statusCode;

            var status = response.StatusCode;
            if (numericStatusCode == 200)
            {
                var returnedJson = response.Content.Replace("11(", "");
                json = returnedJson.Replace(")", "");
                //json = JObject.Parse(json);
                //allDocuments = JsonConvert.DeserializeObject<List<SUBUSERSModel>>(json);
            }
            else
            {
                // json = "[]";
                json = "";
            }
            //var jdata = JsonConvert.SerializeObject(allDocuments);
            return Content(json, "application/json");
        }



        public ActionResult VerifyAttorney(string Email)
        {
            dynamic json = "0";
            IRCAMEntities ctx = new IRCAMEntities();
            DocumentsResponseModel allDocuments = new DocumentsResponseModel();
            var rcsphpAPIURl = ConfigurationManager.AppSettings["RCSphpAPI"];


            var client = new RestClient(rcsphpAPIURl);
            var request = new RestRequest("/IRCAMAPI/AdministratorIRCAM/VerifyAttorney.php?sub_Email=" + Email + "&callback=11", Method.GET);
            request.RequestFormat = DataFormat.Json;

            var response = client.Execute(request);

            HttpStatusCode statusCode = response.StatusCode;
            int numericStatusCode = (int)statusCode;

            var status = response.StatusCode;
            if (numericStatusCode == 200)
            {
                var returnedJson = response.Content.Replace("11(", "");
                json = returnedJson.Replace(")", "");
                //json = JObject.Parse(json);
                //allDocuments = JsonConvert.DeserializeObject<DocumentsResponseModel>(json);
            }
            else
            {
                json = "[]";
                json = "0";
            }
            var jdata = JsonConvert.SerializeObject(allDocuments);
            return Content(json, "application/json");
        }
        //public ActionResult OvrRRB(string myr)
        //{
        //    dynamic json = "0";
        //    var rcsAPIURl = ConfigurationManager.AppSettings["RCSbwAPI"];
        //    var client = new RestClient(rcsAPIURl);

        //    var request = new RestRequest("/api/RCS/OvrRRB?myr=" + myr + "&callback=11", Method.GET);
        //    request.RequestFormat = DataFormat.Json;

        //    var response = client.Execute(request);

        //    HttpStatusCode statusCode = response.StatusCode;
        //    int numericStatusCode = (int)statusCode;

        //    var status = response.StatusCode;
        //    if (numericStatusCode == 200)
        //    {
        //        var returnedJson = response.Content.Replace("11(", "");
        //        json = returnedJson.Replace(")", "");
        //    }
        //    else
        //    {
        //        json = "[]";
        //        json = "0";
        //    }

        //    return Content(json, "application/json");
        //}

        public ActionResult BulkReallocate(string myr)
        {
            IRCAMEntities _ctxRCS = new IRCAMEntities();
            OverrideRq jsData = JsonConvert.DeserializeObject<OverrideRq>(myr);
            var response = 1;
            if (jsData != null)
            {
                if (jsData.OverrideRequest.ApplicationList.Count > 0)
                {
                    foreach (var item in jsData.OverrideRequest.ApplicationList)
                    {
                        var recor = _ctxRCS.BO_RoundRobin.FirstOrDefault(x => x.ApplicationNumber.Equals(item.ApplicationNumber));
                        if (recor == null)
                        {


                            BO_RoundRobin bO_RoundRobin = new BO_RoundRobin();
                            bO_RoundRobin.ServiceNo = jsData.OverrideRequest.Reassignee.ToString();
                            bO_RoundRobin.ApplicationNumber = item.ApplicationNumber;
                            _ctxRCS.BO_RoundRobin.Add(bO_RoundRobin);
                            _ctxRCS.SaveChanges();

                        }
                        else
                        {
                            recor.ServiceNo = jsData.OverrideRequest.Reassignee.ToString();
                            _ctxRCS.BO_RoundRobin.AddOrUpdate(recor);
                            _ctxRCS.SaveChanges();
                        }
                    }
                }
            }

            return Content(JsonConvert.SerializeObject(response), "application/json");
        }
        public ActionResult ReAllocation(string ServiceNo, string AppNo)
        {
            dynamic json = "0";
            IRCAMEntities ctx = new IRCAMEntities();
            DocumentsResponseModel allDocuments = new DocumentsResponseModel();
            var rcsphpAPIURl = ConfigurationManager.AppSettings["RCSphpAPI"];


            var client = new RestClient(rcsphpAPIURl);
            var request = new RestRequest("/IRCAMAPI/AdministratorIRCAM/Reallocate.php?ServiceNo=" + ServiceNo + "&AppNo=" + AppNo + "&Reassignee=" + Session["ServiceNo"].ToString() + "&callback=11", Method.GET);
            request.RequestFormat = DataFormat.Json;

            var response = client.Execute(request);

            HttpStatusCode statusCode = response.StatusCode;
            int numericStatusCode = (int)statusCode;

            var status = response.StatusCode;
            if (numericStatusCode == 200)
            {
                var returnedJson = response.Content.Replace("11(", "");
                json = returnedJson.Replace(")", "");
                //json = JObject.Parse(json);
                //allDocuments = JsonConvert.DeserializeObject<DocumentsResponseModel>(json);
            }
            else
            {
                json = "[]";
                json = "0";
            }
            var jdata = JsonConvert.SerializeObject(allDocuments);
            return Content(json, "application/json");
        }
        public ActionResult LoadExcludeRoundRobinReasons()
        {
            IRCAMEntities ctx = new IRCAMEntities();
            var records = ctx.tb_RoundRobinExclusionsReasons.OrderBy(s => s.Description).ToList();
            return Content(JsonConvert.SerializeObject(records), "application/json");

        }

        public ActionResult OvrRRB(string myr)
        {
            IRCAMEntities _ctxRCS = new IRCAMEntities();
            OverrideRq jsData = JsonConvert.DeserializeObject<OverrideRq>(myr);

            var response = 1;



            if (jsData != null)
            {
                if (jsData.OverrideRequest.ApplicationList.Count > 0)
                {
                    foreach (var item in jsData.OverrideRequest.ApplicationList)
                    {
                        var reco = _ctxRCS.BO_RoundRobin.FirstOrDefault(x => x.ApplicationNumber.Equals(item.ApplicationNumber));

                        _ctxRCS.BO_RoundRobin.Remove(reco);
                        _ctxRCS.SaveChanges();

                        var AvailableBO = _ctxRCS.SP_BORoundRobin().ToArray();
                        var serviceNo = AvailableBO[0];

                        var recor = _ctxRCS.BO_RoundRobin.FirstOrDefault(x => x.ApplicationNumber.Equals(item.ApplicationNumber));
                        if (recor == null)
                        {


                            BO_RoundRobin bO_RoundRobin = new BO_RoundRobin();
                            bO_RoundRobin.ServiceNo = serviceNo.ToString();
                            bO_RoundRobin.ApplicationNumber = item.ApplicationNumber;
                            _ctxRCS.BO_RoundRobin.Add(bO_RoundRobin);
                            _ctxRCS.SaveChanges();

                        }
                        else
                        {
                            recor.ServiceNo = serviceNo.ToString();
                            _ctxRCS.BO_RoundRobin.AddOrUpdate(recor);
                            _ctxRCS.SaveChanges();
                        }
                    }
                }
            }

            return Content(JsonConvert.SerializeObject(response), "application/json");

        }

    }

    public class FirmInfo
    {
        public int id { get; set; }
        public string law_Firm_Name { get; set; }
        public string contactPerson { get; set; }
        public string cell_no { get; set; }
        public string work_no { get; set; }
        public string email_no { get; set; }
        public string Physical_address { get; set; }
        public string Status { get; set; }
    }

    public class ApplicationList
    {
        public string ApplicationNumber { get; set; }
    }

    public class OverrideRequest
    {
        public List<ApplicationList> ApplicationList { get; set; }

        public string Reassignee { get; set; }
    }

    public class OverrideRq
    {
        public OverrideRequest OverrideRequest { get; set; }
    }

    public class AllAppsModel
    {
        public int id { get; set; }
        public string RateNumber { get; set; }
        public string ApplicationNumber { get; set; }
        public string Water { get; set; }
        public int Electricity { get; set; }
        public int SIE { get; set; }
        public int RealEstates { get; set; }
        public int Accounts { get; set; }
        public int Guarantee_Outs { get; set; }
        public string Timestamp { get; set; }
        public string ServiceNo { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string physicalAddress { get; set; }
        public string transferType { get; set; }
        public string App_Status { get; set; }
        public string sub_First { get; set; }
        public string sub_Last { get; set; }
        public string sub_Email { get; set; }
        public string QueryCount { get; set; }
        public int BadgeCount { get; set; }
        public int BadgeCountDep { get; set; }
        public bool isArchived { get; set; }
    }

    public class SaleDate
    {
        public string date { get; set; }
        public int timezone_type { get; set; }
        public string timezone { get; set; }
    }

    public class AllArchivedApplicationsModel
    {
        public int trans_info_id { get; set; }
        public string propertyType { get; set; }
        public string transferType { get; set; }
        public string ratesNumber { get; set; }
        public long sellingPrice { get; set; }
        public string propertyKey { get; set; }
        public string organOfState { get; set; }
        public object dateOfFinal { get; set; }
        public string newSubConfirm { get; set; }
        public string consolidation { get; set; }
        public string Division_dec { get; set; }
        public string Portion_dec { get; set; }
        public string deeds_info { get; set; }
        public string executorName { get; set; }
        public string executorID { get; set; }
        public string executorCell { get; set; }
        public string executorEmail { get; set; }
        public string executorDeceased { get; set; }
        public string executorDeceasedID { get; set; }
        public string followOnLinked { get; set; }
        public string erfDescription { get; set; }
        public string extent { get; set; }
        public string category { get; set; }
        public string physicalAddress { get; set; }
        public string Real_Rights { get; set; }
        public string Exclusive_UserArea { get; set; }
        public string realRightConfirm { get; set; }
        public string schemeName { get; set; }
        public string originalSsNo { get; set; }
        public string newSsNo { get; set; }
        public string realRightDescription { get; set; }
        public string deedsTown { get; set; }
        public string propertyOwnerConfirm { get; set; }
        public string AppNumber { get; set; }
        public int Property_info { get; set; }
        public string rate_numEntered { get; set; }
        public int sub_AgentData { get; set; }
        public string App_Status { get; set; }
        public int firm_owner { get; set; }
        public string con_Com { get; set; }
        public SaleDate saleDate { get; set; }
        public string VolumeNumber { get; set; }
        public string useCode { get; set; }
        public string sub_title { get; set; }
        public string sub_Last { get; set; }
        public string sub_First { get; set; }
        public string sub_CellNum { get; set; }
        public string sub_WorkNum { get; set; }
        public string sub_Email { get; set; }
    }

    public class Time
    {
        public string date { get; set; }
        public int timezone_type { get; set; }
        public string timezone { get; set; }
    }

    public class Date
    {
        public string date { get; set; }
        public int timezone_type { get; set; }
        public string timezone { get; set; }
    }

    public class AllUnverifyAttorneyModel
    {
        public int idOfPerson { get; set; }
        public int sub_userID { get; set; }
        public string sub_Fcc { get; set; }
        public object sub_PractNum { get; set; }
        public string Sub_IdNum { get; set; }
        public string sub_First { get; set; }
        public string sub_Last { get; set; }
        public Time Time { get; set; }
        public Date Date { get; set; }
        public string cellphone { get; set; }
        public string email { get; set; }
    }

    public class SearchDetail
    {
        public string BASE_TYPE_ID { get; set; }
        public DateTime CREATION_DATE { get; set; }
        public string Link_URL { get; set; }
        public string NAME { get; set; }
        public string OBJECT_ID { get; set; }
        public string REFERENCE_NUMBER { get; set; }
        public string DocumentType { get; set; }
    }

    public class DocumentsResponseModel
    {
        public List<SearchDetail> SearchDetails { get; set; }
    }

    public class FromDate
    {
        public string date { get; set; }
        public int timezone_type { get; set; }
        public string timezone { get; set; }
    }

    public class ToDate
    {
        public string date { get; set; }
        public int timezone_type { get; set; }
        public string timezone { get; set; }
    }

    public class SUBUSERSModel
    {
        public int id { get; set; }
        public string UserRole { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string IDNo { get; set; }
        public string CellNo { get; set; }
        public string EmailAddress { get; set; }
        public string ServiceNo { get; set; }
        public string NetworkIDNo { get; set; }
        public string isActive { get; set; }
        public string Department { get; set; }
        public FromDate FromDate { get; set; }
        public ToDate ToDate { get; set; }
        public string DepartmentID { get; set; }
    }

    public class CheckServiceNumberModel
    {
        public string SERVICENO { get; set; }
        public string SURNAME { get; set; }
        public string FIRSTNAME { get; set; }
        public string SECONDNAME { get; set; }
        public object THIRDNAME { get; set; }
        public object Region { get; set; }
        public object USERID { get; set; }
        public string DESIGNATION { get; set; }
        public object EMAIL { get; set; }
        public object CLUSTERID { get; set; }
        public object UNITID { get; set; }
        public object DEPTID { get; set; }
        public string IDNUMBER { get; set; }
        public string DATEENGAGED { get; set; }
        public object STATUS { get; set; }
        public object EMPCAT { get; set; }
        public string SHIFT { get; set; }
        public string MANGSERVNO { get; set; }
        public object ANNUALBAL { get; set; }
        public object SICKBAL { get; set; }
        public object DA { get; set; }
        public object DEPTID2 { get; set; }
        public string MGRSERVICENUM { get; set; }
        public string BranchID { get; set; }
        public object ROLES { get; set; }
        public string TELEPHONE { get; set; }
        public string FAX { get; set; }
        public string Team { get; set; }
        public string IsActive { get; set; }
        public string PrefName { get; set; }
        public string person_ref { get; set; }
        public object cellno { get; set; }
        public object citymanager_yn { get; set; }
        public object designation_code { get; set; }
        public string drl_status { get; set; }
        public object branch_code { get; set; }
        public object dept_code { get; set; }
        public object tax_refno { get; set; }
        public object telephone_home { get; set; }
        public object wardno { get; set; }
        public object gender { get; set; }
        public object party { get; set; }
        public object employmenttype { get; set; }
        public object dateterminated { get; set; }
        public object REPORTSTO_POST_ID { get; set; }
    }

    //public class FromDate
    //{
    //    public string date { get; set; }
    //    public int timezone_type { get; set; }
    //    public string timezone { get; set; }
    //}

    //public class ToDate
    //{
    //    public string date { get; set; }
    //    public int timezone_type { get; set; }
    //    public string timezone { get; set; }
    //}

    public class AllRoundRobinModel
    {
        public int id { get; set; }
        public string UserRole { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string IDNo { get; set; }
        public string CellNo { get; set; }
        public string EmailAddress { get; set; }
        public string ServiceNo { get; set; }
        public string NetworkIDNo { get; set; }
        public string isActive { get; set; }
        public string Department { get; set; }
        public FromDate FromDate { get; set; }
        public ToDate ToDate { get; set; }
        public string DepartmentID { get; set; }
    }

    public class CreatedDate
    {
        public string date { get; set; }
        public int timezone_type { get; set; }
        public string timezone { get; set; }
    }

    public class ExcludeReasonModel
    {
        public int id { get; set; }
        public string ServiceNo { get; set; }
        public string ExclusionReason { get; set; }
        public CreatedDate CreatedDate { get; set; }
    }

    public class AttorneyModel
    {
        public string Id { get; set; }
        public string LawFirmName { get; set; }
        public string ContactPerson { get; set; }
        public string CellNo { get; set; }
        public string WorkNo { get; set; }
        public string EmailNo { get; set; }
        public string PhysicalAddress { get; set; }
        public string Status { get; set; }
        public string SubTitle { get; set; }
        public string SubLast { get; set; }
        public string SubFirst { get; set; }
        public string SubIdNum { get; set; }
        public string SubPractNum { get; set; }
        public string SubFcc { get; set; }
        public string SubCellNum { get; set; }
        public string SubWorkNum { get; set; }
        public string SubEmail { get; set; }
        public string SubPass { get; set; }
        public string SubRole { get; set; }
        public string SubFirmOwner { get; set; }
        public string SubStatus { get; set; }
        public string SubModBy { get; set; }
        public string SubComment { get; set; }
        public bool LawCheck { get; set; }
        public string Guid { get; set; }
        public bool EmailVerified { get; set; }
        public string FFCLink { get; set; }
        public string DocumentLink { get; set; }
        public string FileName { get; set; }
        public string CreatedDate { get; set; }
    }

    public class AllClerksModel
    {
        public int id { get; set; }
        public string UserRole { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string IDNo { get; set; }
        public string CellNo { get; set; }
        public string EmailAddress { get; set; }
        public string ServiceNo { get; set; }
        public string NetworkIDNo { get; set; }
        public string isActive { get; set; }
        public string DepartmentID { get; set; }
    }

    public class CuratorResponseModel
    {
        public int id { get; set; }
        public string Lastname { get; set; }
        public string Firstname { get; set; }
        public string IDnumber { get; set; }
        public string CellNo { get; set; }
        public string EmailAddress { get; set; }
        public string ServiceNumber { get; set; }
        public string NetworkID { get; set; }
        public string PracticeNumber { get; set; }
        public string FCCNo { get; set; }
        public string FirmName { get; set; }
        public string UserRole { get; set; }
    }

    public class CuratorDetails
    {
        public int id { get; set; }
        public string Lastname { get; set; }
        public string Firstname { get; set; }
        public string IDnumber { get; set; }
        public string CellNo { get; set; }
        public string EmailAddress { get; set; }
        public string ServiceNumber { get; set; }
        public string NetworkID { get; set; }
        public string PracticeNumber { get; set; }
        public string FCCNo { get; set; }
        public string FirmName { get; set; }
        public string UserRole { get; set; }
    }

    public class RePoData
    {
        public string id { get; set; }
        public string UserRole { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string IDNo { get; set; }
        public string CellNo { get; set; }
        public string EmailAddress { get; set; }
        public string ServiceNo { get; set; }
        public string NetworkIDNo { get; set; }
        public string isActive { get; set; }
        public string DepartmentID { get; set; }
    }

    public class SystemUserDetails
    {
        public RePoData RePoData { get; set; }
    }

    public class TimeStampss
    {
        public string date { get; set; }
        public int timezone_type { get; set; }
        public string timezone { get; set; }
    }

    public class AllCommunicationModel
    {
        public int id { get; set; }
        public string ApplicationNumber { get; set; }
        public string Sender { get; set; }
        public string Role { get; set; }
        public string SenderEmailAddress { get; set; }
        public string Message { get; set; }
        public string Reciever { get; set; }
        public string RecieverEmailAddress { get; set; }
        public TimeStampss TimeStampss { get; set; }
        public object ReadStatus { get; set; }
        public int BadgeCountBO { get; set; }
        public int? BadgeCountATT { get; set; }
    }

    public class DepartmentandAttorneyModel
    {
        public int id { get; set; }
        public string ApplicationNumber { get; set; }
        public string Sender { get; set; }
        public string Role { get; set; }
        public string SenderEmailAddress { get; set; }
        public string Message { get; set; }
        public string Reciever { get; set; }
        public string RecieverEmailAddress { get; set; }
        public TimeStampss TimeStampss { get; set; }
        public string ReadStatus { get; set; }
        public int? BadgeCountBO { get; set; }
        public string BadgeCountATT { get; set; }
        public int DepartmentID { get; set; }
        public string DocType { get; set; }
    }

    public class DepartmentApprovalModels
    {
        public int id { get; set; }
        public string RateNumber { get; set; }
        public string ApplicationNumber { get; set; }
        public string Water { get; set; }
        public int Electricity { get; set; }
        public int SIE { get; set; }
        public int Accounts { get; set; }
        public int isActioned { get; set; }
        public int RealEstates { get; set; }
        public int BOOverride { get; set; }
        public int Guarantee_Outs { get; set; }
        public string APPROVAL_RECEIVED_TIMESTAMP { get; set; }
    }

    public class FailureReasonModel
    {
        public int id { get; set; }
        public string ACCT_DEBT_STATUS { get; set; }
        public string ARREAR_FLAG { get; set; }
        public int RESULT { get; set; }
        public string REASON { get; set; }
        public string APPLICATION_NO { get; set; }
        public string ServiceNo { get; set; }
        public string PCLERK { get; set; }

        public string APPROVAL_SUBMITTED_TIMESTAMP { get; set; }
        public string APPROVAL_RECEIVED_TIMESTAMP { get; set; }

  
    }

    public class AddedTime
    {
        public string date { get; set; }
        public int timezone_type { get; set; }
        public string timezone { get; set; }
    }

    public class DepartmentToDepartmentFailureReasonModel
    {
        public int id { get; set; }
        public int DepartmentID { get; set; }
        public string APPLICATION_NO { get; set; }
        public AddedTime AddedTime { get; set; }
        public string Msg { get; set; }
        public int senderDepartment { get; set; }
    }

    public class DepartmentViewModel
    {
        public string DepartmentName { get; set; }
        public int EscLevel { get; set; }
        public int EscDays { get; set; }
        public bool IsApprovalPending { get; set; }
        public int DepartmentId { get; set; }
    }

    public class EscalationsViewModel
    {
        public string ApplicationNumber { get; set; }
        public List<DepartmentViewModel> Departments { get; set; }
    }

}