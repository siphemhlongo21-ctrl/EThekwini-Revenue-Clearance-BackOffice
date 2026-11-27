using Microsoft.Online.SharePoint.TenantAdministration;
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
using RestSharp.Serializers;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Mime;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;

namespace RCS_BackOffice.Controllers
{
    public class AttorneysController : Controller
    {


        public ActionResult SaveComment(string comment, string ApplicationNumber, string queryType, string username)
        {
            try
            {
                using (var ctx = new IRCAMEntities())
                {
                    // Get transfer info
                    var transferInfo = ctx.transferInfoTables
                        .Where(x => x.AppNumber.Equals(ApplicationNumber))
                        .Select(t => new { t.trans_info_id })
                        .FirstOrDefault();

                    // Get user info
                    var userInfo = ctx.tempUsers
                        .Where(x => x.Username.Equals(username))
                        .Select(t => new { t.id })
                        .FirstOrDefault();

                    if (transferInfo == null)
                    {
                        return Json(new { success = false, message = "Application not found." }, JsonRequestBehavior.AllowGet);
                    }

                    // Create and save the new comment
                    var newComment = new Tbl_Comment
                    {
                        AppNumber = ApplicationNumber,
                        queryComm = comment,
                        queryType = queryType,
                        queryStatus = "active",
                        trans_infoId = transferInfo.trans_info_id,
                        user_id = userInfo.id,
                        createdDate = DateTime.Now
                    };

                    ctx.Tbl_Comment.Add(newComment);
                    ctx.SaveChanges();

                    return Json(new
                    {
                        success = true,
                        message = "Comment saved successfully.",
                        queryId = newComment.queryId
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = $"Error saving comment: {ex.Message}"
                }, JsonRequestBehavior.AllowGet);
            }
        }

        // GET: Attorneys
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult SavedApplication()
        {

            IRCAMEntities ctx = new IRCAMEntities();
            var records = ctx.PostalAddressesSuburbs.ToList();

            var AddressList = new List<ServiceCategory>();

            foreach (var surburb in records)
                AddressList.Add(new ServiceCategory
                {
                    Value = (int)surburb.Id,
                    Text = surburb.POSTAL_AREA
                });

            ViewBag.SurburbList = AddressList;
            return View();
        }

        public ActionResult register()
        {
            /*
            IRCAMEntities ctx = new IRCAMEntities();
            var records = ctx.PostalAddressesSuburbs.OrderBy(s => s.POSTAL_AREA).ToList();

            var AddressList = new List<ServiceCategory>();

            foreach (var surburb in records)
                AddressList.Add(new ServiceCategory
                {
                    Value = (int)surburb.Id,
                    Text = surburb.POSTAL_AREA
                });

            ViewBag.SurburbList = AddressList;//.OrderBy(s => s.Text);
            */
            return View();
        }
        [HttpGet]
        public JsonResult GetCity(string suburb)
        {
            IRCAMEntities ctx = new IRCAMEntities();
            var records = ctx.PostalAddressesSuburbs.Where(c => c.POSTAL_AREA.Equals(suburb)).Select(c => c.CITY).ToList();

            // var AddressList = new List<ServiceCategory>();

            // foreach (var surburb in records)
            //     AddressList.Add(new ServiceCategory
            //     {
            //         Value = (int)surburb.Id,
            //         Text = surburb.CITY
            //     });

            //var CityList= AddressList.OrderBy(s => s.Text);
            // var jsonString = JsonConvert.SerializeObject(CityList);
            return Json(records);
        }


        public ActionResult FAQ()
        {
            IRCAMEntities ctx = new IRCAMEntities();
            var reco = ctx.FAQ_TABLE.ToList();

            List<InfoMation> infoMations = new List<InfoMation>();

            foreach (var FAQitem in reco)
            {
                infoMations.Add(new InfoMation
                {
                    FAQ_ID = FAQitem.FAQ_ID.ToString(),
                    FAQ_QUESTIONS = FAQitem.FAQ_QUESTIONS,
                    FAQ_ANSWERS = FAQitem.FAQ_ANSWERS,
                    FAQ_TIMESTAMP = FAQitem.FAQ_TIMESTAMP.ToString(),
                    FAQ_STATUS = FAQitem.FAQ_STATUS.ToString()

                });
            }

            return View(infoMations);
        }
        public ActionResult ValidateRateNumber()
        {

            return View();
        }

        public ActionResult ViewDetails()
        {
            return View();
        }
        public ActionResult newapplication()
        {
            IRCAMEntities ctx = new IRCAMEntities();
            var records = ctx.PostalAddressesSuburbs.ToList();
            ViewBag.selectType = new SelectList(ctx.TRANSFERTYPES, "id", "TRANSFER_TYPE_NAME");

            var AddressList = new List<ServiceCategory>();

            foreach (var surburb in records)
                AddressList.Add(new ServiceCategory
                {
                    Value = (int)surburb.Id,
                    Text = surburb.POSTAL_AREA
                });

            ViewBag.SurburbList = AddressList;

            return View();
        }

        public ActionResult admin_inbox()
        {
            Mvc.ViewModels.UserLogViewModel userLog = new Mvc.ViewModels.UserLogViewModel();
            if (Session["UserProfile"] != null)
            {
                userLog = Session["UserProfile"] as Mvc.ViewModels.UserLogViewModel;
            }
            else
            {
                Session["UserProfile"] = TempData["LoggedinData"];
                userLog = Session["UserProfile"] as Mvc.ViewModels.UserLogViewModel;

            }

            ViewBag.id = userLog.Notneeded.id;
            ViewBag.sub_title = userLog.Notneeded.sub_title;
            ViewBag.sub_Last = userLog.Notneeded.sub_Last;
            ViewBag.sub_First = userLog.Notneeded.sub_First;
            ViewBag.Sub_IdNum = userLog.Notneeded.Sub_IdNum;
            ViewBag.sub_Fcc = userLog.Notneeded.sub_Fcc;
            ViewBag.sub_CellNum = userLog.Notneeded.sub_CellNum;
            ViewBag.sub_WorkNum = userLog.Notneeded.sub_WorkNum;
            ViewBag.sub_Email = userLog.Notneeded.sub_Email;
            ViewBag.sub_Pass = userLog.Notneeded.sub_Pass;
            ViewBag.sub_Role = userLog.Notneeded.sub_Role;
            ViewBag.sub_firmOwner = userLog.Notneeded.sub_firmOwner;
            ViewBag.sub_Status = userLog.Notneeded.sub_Status;
            ViewBag.lawCheck = userLog.Notneeded.lawCheck;
            ViewBag.email_verified = userLog.Notneeded.email_verified;

            Session["id"] = userLog.Notneeded.id;
            Session["sub_title"] = userLog.Notneeded.sub_title;
            Session["sub_Last"] = userLog.Notneeded.sub_Last;
            Session["sub_First"] = userLog.Notneeded.sub_First;
            Session["Sub_IdNum"] = userLog.Notneeded.Sub_IdNum;
            Session["sub_Fcc"] = userLog.Notneeded.sub_Fcc;
            Session["sub_CellNum"] = userLog.Notneeded.sub_CellNum;
            Session["sub_WorkNum"] = userLog.Notneeded.sub_WorkNum;
            Session["sub_Email"] = userLog.Notneeded.sub_Email;
            Session["sub_Pass"] = userLog.Notneeded.sub_Pass;
            Session["sub_Role"] = userLog.Notneeded.sub_Role;
            Session["sub_firmOwner"] = userLog.Notneeded.sub_firmOwner;
            Session["sub_Status"] = userLog.Notneeded.sub_Status;
            Session["lawCheck"] = userLog.Notneeded.lawCheck;
            Session["email_verified"] = userLog.Notneeded.email_verified;

            return View(userLog);
            //return View();
        }

        [HttpPost]
        public ActionResult CommunicationD(string var1DepartmentName, string var2ApplicationRef, string var1DepartmentID)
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

            var reco = ctx.CommunicationDEPARTMENTATTs.Where(x => x.ApplicationNumber.Equals(var2ApplicationRef) && x.DepartmentID == DepartmentID).ToList().OrderByDescending(s => s.id);


            ViewBag.ApplicationNumber = var2ApplicationRef;
            ViewBag.Department = var1DepartmentName;
            ViewBag.DepartmentID = var1DepartmentID;

            return View(reco);
        }

        public ContentResult CheckFFC(string callback, string ffc)
        {
            IRCAMEntities ctx = new IRCAMEntities();
            var rvalue = "";
            var reco = ctx.sub_users.Where(x => x.sub_Fcc.Equals(ffc) && x.email_verified.Equals("1")).Count();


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

        public ContentResult CheckFFCRegistration(string callback, string ffc)
        {
            IRCAMEntities ctx = new IRCAMEntities();
            var rvalue = "";
            var reco = ctx.lawDump1.Where(x => x.dump_FFCNo.Contains(ffc)).Count();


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
        public ActionResult GetAllAddresses()
        {
            IRCAMEntities ctx = new IRCAMEntities();

            var records = ctx.PostalAddressesSuburbs.OrderBy(s => s.POSTAL_AREA).ToList();

            return Content(JsonConvert.SerializeObject(records), "application/json");
        }

        [HttpPost]
        public ActionResult ManageAllUsers()
        {
            IRCAMEntities ctx = new IRCAMEntities();

            string ConveyancerId = Session["AttorneyID"].ToString();
            string Conveyancer = Session["AttorneyFirm"].ToString();

            int firmID = Convert.ToInt32(Conveyancer);

            int attorneyID = Convert.ToInt32(ConveyancerId);

            var record = (from d in ctx.sub_users
                          where d.sub_firmOwner.Value.Equals(firmID)
                          && d.sub_Status.Equals("active")
                          //&& d.id != attorneyID
                          && d.lawCheck.Equals("1")
                          && !d.sub_Role.Equals("Curator")
                          select new
                          {
                              id = d.id,
                              sub_title = d.sub_title,
                              sub_Last = d.sub_Last,
                              sub_First = d.sub_First,
                              Sub_IdNum = d.Sub_IdNum,
                              sub_PractNum = d.sub_PractNum,
                              sub_Fcc = d.sub_Fcc,
                              sub_CellNum = d.sub_CellNum,
                              sub_WorkNum = d.sub_WorkNum,
                              sub_Email = d.sub_Email,
                              sub_Pass = d.sub_Pass,
                              sub_Role = d.sub_Role,
                              sub_firmOwner = d.sub_firmOwner,
                              sub_Status = d.sub_Status,
                              Sub_modBy = d.Sub_modBy,
                              sub_comment = d.sub_comment,
                              lawCheck = d.lawCheck,
                              Guid = d.Guid,
                              email_verified = d.email_verified,
                              FFC_Link = d.FFC_Link
                          }).ToList();

            return Content(JsonConvert.SerializeObject(record), "application/json");
        }

        [HttpPost]
        public ActionResult ManageUsers()
        {
            IRCAMEntities ctx = new IRCAMEntities();

            string ConveyancerId = Session["AttorneyID"].ToString();
            string Conveyancer = Session["AttorneyFirm"].ToString();

            int firmID = Convert.ToInt32(Conveyancer);

            int attorneyID = Convert.ToInt32(ConveyancerId);

            var record = (from d in ctx.sub_users
                          where d.sub_firmOwner.Value.Equals(firmID)
                          && d.sub_Status.Equals("active")
                          && d.id != attorneyID
                          && d.lawCheck.Equals("1")
                          && !d.sub_Role.Equals("Curator")
                          select new
                          {
                              id = d.id,
                              sub_title = d.sub_title,
                              sub_Last = d.sub_Last,
                              sub_First = d.sub_First,
                              Sub_IdNum = d.Sub_IdNum,
                              sub_PractNum = d.sub_PractNum,
                              sub_Fcc = d.sub_Fcc,
                              sub_CellNum = d.sub_CellNum,
                              sub_WorkNum = d.sub_WorkNum,
                              sub_Email = d.sub_Email,
                              sub_Pass = d.sub_Pass,
                              sub_Role = d.sub_Role,
                              sub_firmOwner = d.sub_firmOwner,
                              sub_Status = d.sub_Status,
                              Sub_modBy = d.Sub_modBy,
                              sub_comment = d.sub_comment,
                              lawCheck = d.lawCheck,
                              Guid = d.Guid,
                              email_verified = d.email_verified,
                              FFC_Link = d.FFC_Link
                          }).ToList();

            return Content(JsonConvert.SerializeObject(record), "application/json");
        }

        [HttpPost]
        public ActionResult ManageDeletedUsers()
        {
            IRCAMEntities ctx = new IRCAMEntities();

            string ConveyancerId = Session["AttorneyID"].ToString();
            string Conveyancer = Session["AttorneyFirm"].ToString();

            int firmID = Convert.ToInt32(Conveyancer);

            int attorneyID = Convert.ToInt32(ConveyancerId);

            var record = (from d in ctx.sub_users
                          where d.sub_firmOwner.Value.Equals(firmID)
                          && d.sub_Status.Equals("deleted")
                          && d.id != attorneyID
                          //&& d.lawCheck.Equals("1")
                          && !d.sub_Role.Equals("Curator")
                          select new
                          {
                              id = d.id,
                              sub_title = d.sub_title,
                              sub_Last = d.sub_Last,
                              sub_First = d.sub_First,
                              Sub_IdNum = d.Sub_IdNum,
                              sub_PractNum = d.sub_PractNum,
                              sub_Fcc = d.sub_Fcc,
                              sub_CellNum = d.sub_CellNum,
                              sub_WorkNum = d.sub_WorkNum,
                              sub_Email = d.sub_Email,
                              sub_Pass = d.sub_Pass,
                              sub_Role = d.sub_Role,
                              sub_firmOwner = d.sub_firmOwner,
                              sub_Status = d.sub_Status,
                              Sub_modBy = d.Sub_modBy,
                              sub_comment = d.sub_comment,
                              lawCheck = d.lawCheck,
                              Guid = d.Guid,
                              email_verified = d.email_verified,
                              FFC_Link = d.FFC_Link
                          }).ToList();

            return Content(JsonConvert.SerializeObject(record), "application/json");
        }

        [HttpPost]
        public ActionResult ViewApprovals(string Application)
        {
            IRCAMEntities ctx = new IRCAMEntities();
            var record = ctx.DepartmentApprovals.FirstOrDefault(x => x.ApplicationNumber.Equals(Application));
            return Content(JsonConvert.SerializeObject(record), "application/json");
        }

        [HttpPost]
        public ActionResult AddAccountNumbers(dynamicDataForBillModelReq dynamicDataForBillModelReq)
        {
            int inserted = 0;
            int insertedresult = 0;
            int attorneyID = Convert.ToInt32(Session["AttorneyID"].ToString());
            int firmID = Convert.ToInt32(Session["AttorneyFirm"].ToString());
            var appID = Session["ReferenceNo"].ToString();
            //var record = null;
            IRCAMEntities ctx = new IRCAMEntities();
            dynamicDataForBill dynamicDataForBill = new dynamicDataForBill();
            //dynamicDataForBill.AppNum = dynamicDataForBillModelReq.AppNum;
            dynamicDataForBill.waterAccountNo = dynamicDataForBillModelReq.waterAccountNo;
            dynamicDataForBill.waterMeterNo = dynamicDataForBillModelReq.waterMeterNo;
            dynamicDataForBill.electricityAccountNo = dynamicDataForBillModelReq.electricityAccountNo;
            dynamicDataForBill.electricityMeterNo = dynamicDataForBillModelReq.electricityMeterNo;
            dynamicDataForBill.prePaidElectricity = dynamicDataForBillModelReq.prePaidElectricity;
            dynamicDataForBill.rateNum = dynamicDataForBillModelReq.rateNum;
            dynamicDataForBill.propertyKey = dynamicDataForBillModelReq.propertyKey;
            dynamicDataForBill.userCaptureId = attorneyID;
            dynamicDataForBill.Pin = 0;
            dynamicDataForBill.AppNum = Session["ReferenceNo"].ToString();
            dynamicDataForBill.firm_Owner = firmID;

            ctx.dynamicDataForBills.Add(dynamicDataForBill);
            inserted = ctx.SaveChanges();
            ctx.Dispose();

            if (inserted > 0)
            {
                insertedresult = 1;
            }


            return Content(JsonConvert.SerializeObject(insertedresult), "application/json");

            //return Content(JsonConvert.SerializeObject(insertedresult, Formatting.None,
            //            new JsonSerializerSettings()
            //            {
            //                ReferenceLoopHandling = ReferenceLoopHandling.Ignore
            //            }), "application/json");
        }

        [HttpPost]
        public ActionResult SavedAddAccountNumbers(dynamicDataForBillModelReq dynamicDataForBillModelReq)
        {
            int inserted = 0;
            int insertedresult = 0;
            int attorneyID = Convert.ToInt32(Session["AttorneyID"].ToString());
            int firmID = Convert.ToInt32(Session["AttorneyFirm"].ToString());
            var appID = Session["SavedReferenceNo"].ToString();
            //var record = null;
            IRCAMEntities ctx = new IRCAMEntities();
            dynamicDataForBill dynamicDataForBill = new dynamicDataForBill();
            //dynamicDataForBill.AppNum = dynamicDataForBillModelReq.AppNum;
            dynamicDataForBill.waterAccountNo = dynamicDataForBillModelReq.waterAccountNo;
            dynamicDataForBill.waterMeterNo = dynamicDataForBillModelReq.waterMeterNo;
            dynamicDataForBill.electricityAccountNo = dynamicDataForBillModelReq.electricityAccountNo;
            dynamicDataForBill.electricityMeterNo = dynamicDataForBillModelReq.electricityMeterNo;
            dynamicDataForBill.prePaidElectricity = dynamicDataForBillModelReq.prePaidElectricity;
            dynamicDataForBill.rateNum = dynamicDataForBillModelReq.rateNum;
            dynamicDataForBill.propertyKey = dynamicDataForBillModelReq.propertyKey;
            dynamicDataForBill.userCaptureId = attorneyID;
            dynamicDataForBill.Pin = 0;
            dynamicDataForBill.AppNum = Session["SavedReferenceNo"].ToString();
            dynamicDataForBill.firm_Owner = firmID;

            ctx.dynamicDataForBills.Add(dynamicDataForBill);
            inserted = ctx.SaveChanges();
            ctx.Dispose();

            if (inserted > 0)
            {
                insertedresult = 1;
            }


            return Content(JsonConvert.SerializeObject(insertedresult), "application/json");

            //return Content(JsonConvert.SerializeObject(insertedresult, Formatting.None,
            //            new JsonSerializerSettings()
            //            {
            //                ReferenceLoopHandling = ReferenceLoopHandling.Ignore
            //            }), "application/json");
        }

        [HttpPost]
        public ActionResult SavedGetAccountNumbers()
        {
            IRCAMEntities ctx = new IRCAMEntities();
            var appID = Session["SavedReferenceNo"].ToString();
            //var record = ctx.dynamicDataForBills.Where(x => x.AppNum.Equals(appID)).ToList();

            List<GetBillData> getBillDatas = new List<GetBillData>();

            var record = ctx.dynamicDataForBills.Where(x => x.AppNum.Equals(appID));

            if (record != null)
            {
                foreach (var item in record)
                {
                    getBillDatas.Add(new GetBillData
                    {
                        AppNum = item.AppNum,
                        billsId = item.billsId,
                        waterAccountNo = item.waterAccountNo,
                        waterMeterNo = item.waterMeterNo,
                        electricityAccountNo = item.electricityAccountNo,
                        electricityMeterNo = item.electricityMeterNo,
                        prePaidElectricity = item.prePaidElectricity,
                        rateNum = item.rateNum,
                        userCaptureId = item.userCaptureId.ToString(),
                        firm_Owner = item.firm_Owner.ToString()
                    });
                }
            }

            return Content(JsonConvert.SerializeObject(getBillDatas, Formatting.None,
                         new JsonSerializerSettings()
                         {
                             ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                         }), "application/json");
            // return Json(record, JsonRequestBehavior.AllowGet);
        }



        public ActionResult GetComment(string app_number)
        {
            try
            {
                using (var ctx = new IRCAMEntities())
                {
                    // Step 1: Get all comments for the given app_number
                    var queryDataRaw = ctx.Tbl_Comment
                        .Where(d => d.AppNumber == app_number && d.queryType.Equals("Comment"))
                        .Join(ctx.tempUsers,
                              q => q.user_id,
                              u => u.id,
                              (q, u) => new
                              {
                                  q.queryId,
                                  q.queryType,
                                  q.queryComm,
                                  q.AppNumber,
                                  q.queryStatus,
                                  q.queryRemoveReason,
                                  q.trans_infoId,
                                  q.user_id,
                                  u.Username,
                                  u.Role,
                                  q.createdDate
                              })
                        .ToList();

                    if (!queryDataRaw.Any())
                    {
                        return Json(new { success = false, message = "No comments found." }, JsonRequestBehavior.AllowGet);
                    }


                    var queryIds = queryDataRaw.Select(q => q.queryId).ToList();


                    var attachments = ctx.tb_Attachment
                        .Where(a => queryIds.Contains((int)a.queryId) && a.IsDeleted == false && a.IsActive == true)
                        .ToList();


                    var queryData = queryDataRaw.Select(q => new
                    {
                        q.queryId,
                        q.queryType,
                        q.queryComm,
                        q.AppNumber,
                        q.queryStatus,
                        q.queryRemoveReason,
                        q.trans_infoId,
                        q.user_id,
                        q.Username,
                        q.Role,
                        createdDate = q.createdDate.ToString(),
                        Attachments = attachments
                            .Where(a => a.queryId == q.queryId)
                            .Select(a => new
                            {
                                a.AttachmentId,
                                a.FileName,
                                a.ContentType,
                                a.Description,
                                a.DocumentTypeId,
                                a.DateAdded,
                                a.SharepointLink
                            })
                            .ToList()
                    }).ToList();

                    return Json(new
                    {
                        success = true,
                        comments = queryData
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error retrieving comments: {ex.Message}" }, JsonRequestBehavior.AllowGet);
            }
        }


        [HttpPost]
        public ActionResult GetAttorney()
        {
            IRCAMEntities ctx = new IRCAMEntities();
            int ssub_AgentDatag = Convert.ToInt32(Session["AttorneyID"].ToString());
            var p = "";
            var reco = ctx.sub_users.FirstOrDefault(x => x.id == ssub_AgentDatag);

            if (reco != null)
            {
                p = reco.Sub_IdNum;
            }

            return Content(JsonConvert.SerializeObject(p, Formatting.None,
                        new JsonSerializerSettings()
                        {
                            ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                        }), "application/json");
        }


        [HttpPost]
        public ActionResult GetAccountNumbers()
        {
            IRCAMEntities ctx = new IRCAMEntities();
            var appID = Session["ReferenceNo"].ToString();
            //var record = ctx.dynamicDataForBills.Where(x => x.AppNum.Equals(appID)).ToList();

            List<GetBillData> getBillDatas = new List<GetBillData>();

            var record = ctx.dynamicDataForBills.Where(x => x.AppNum.Equals(appID));

            if (record != null)
            {
                foreach (var item in record)
                {
                    getBillDatas.Add(new GetBillData
                    {
                        AppNum = item.AppNum,
                        billsId = item.billsId,
                        waterAccountNo = item.waterAccountNo,
                        waterMeterNo = item.waterMeterNo,
                        electricityAccountNo = item.electricityAccountNo,
                        electricityMeterNo = item.electricityMeterNo,
                        prePaidElectricity = item.prePaidElectricity,
                        rateNum = item.rateNum,
                        userCaptureId = item.userCaptureId.ToString(),
                        firm_Owner = item.firm_Owner.ToString()
                    });
                }
            }


            return Content(JsonConvert.SerializeObject(getBillDatas, Formatting.None,
                        new JsonSerializerSettings()
                        {
                            ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                        }), "application/json");
        }

        [HttpPost]
        public ActionResult GetDataForCc()
        {
            IRCAMEntities ctx = new IRCAMEntities();
            var appID = Session["ReferenceNo"].ToString();

            List<GEtdynamicDataForCc> getDataForCcs = new List<GEtdynamicDataForCc>();

            var record = ctx.dynamicDataForCcs.Where(x => x.AppNum.Equals(appID));

            if (record != null)
            {
                foreach (var item in record)
                {
                    getDataForCcs.Add(new GEtdynamicDataForCc
                    {
                        ccMemberIDNo = item.ccMemberIDNo,
                        ccMemberName = item.ccMemberName,
                        ccName = item.ccName,
                        contact_no = item.contact_no,
                        E_mail = item.E_mail,
                        proxy = item.proxy,
                        idCc = item.idCc
                    });
                }
            }

            return Content(JsonConvert.SerializeObject(getDataForCcs, Formatting.None,
                        new JsonSerializerSettings()
                        {
                            ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                        }), "application/json");
        }

        [HttpPost]
        public ActionResult GetSavedDataForCc()
        {
            IRCAMEntities ctx = new IRCAMEntities();
            var appID = Session["SavedReferenceNo"].ToString();

            List<GEtdynamicDataForCc> getDataForCcs = new List<GEtdynamicDataForCc>();

            var record = ctx.dynamicDataForCcs.Where(x => x.AppNum.Equals(appID));

            if (record != null)
            {
                foreach (var item in record)
                {
                    getDataForCcs.Add(new GEtdynamicDataForCc
                    {
                        ccMemberIDNo = item.ccMemberIDNo,
                        ccMemberName = item.ccMemberName,
                        ccName = item.ccName,
                        contact_no = item.contact_no,
                        E_mail = item.E_mail,
                        proxy = item.proxy,
                        idCc = item.idCc
                    });
                }
            }

            return Content(JsonConvert.SerializeObject(getDataForCcs, Formatting.None,
                        new JsonSerializerSettings()
                        {
                            ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                        }), "application/json");
        }

        [HttpPost]
        public ActionResult GetSavedDataForDirectors()
        {
            IRCAMEntities ctx = new IRCAMEntities();
            List<GetdynamicDataForDirector> getdynamicDataForDirectors = new List<GetdynamicDataForDirector>();

            var appID = Session["SavedReferenceNo"].ToString();
            var record = ctx.dynamicDataForDirectors.Where(x => x.AppNumber.Equals(appID));

            if (record != null)
            {
                foreach (var item in record)
                {
                    getdynamicDataForDirectors.Add(new GetdynamicDataForDirector
                    {
                        businessComName = item.businessComName,
                        BusinessNameTradingAs = item.BusinessNameTradingAs,
                        businessRegNo = item.businessRegNo,
                        contact_no = item.contact_no,
                        dirBusid = item.dirBusid,
                        directorsIdNo = item.directorsIdNo,
                        directorsName = item.directorsName,
                        E_mail = item.E_mail,
                        Proxy = item.Proxy,
                        propertyKey = item.propertyKey,
                        rateNum = item.rateNum
                    });
                }
            }

            return Content(JsonConvert.SerializeObject(getdynamicDataForDirectors, Formatting.None,
                        new JsonSerializerSettings()
                        {
                            ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                        }), "application/json");
        }

        [HttpPost]
        public ActionResult GetSavedDataTrustDetails()
        {
            IRCAMEntities ctx = new IRCAMEntities();
            var appID = Session["SavedReferenceNo"].ToString();

            List<GetdynamicDataForTrust> getdynamicDataForTrusts = new List<GetdynamicDataForTrust>();

            var record = ctx.dynamicDataForTrusts.Where(x => x.AppNumber.Equals(appID));

            if (record != null)
            {
                foreach (var item in record)
                {
                    getdynamicDataForTrusts.Add(new GetdynamicDataForTrust
                    {
                        contact_no = item.contact_no,
                        E_mail = item.E_mail,
                        Proxy = item.Proxy,
                        truseetID = item.truseetID,
                        trusteeName = item.trusteeName,
                        trustName = item.trustName,
                        trustRegNum = item.trustRegNum,
                        trustTradeName = item.trustTradeName,
                        Trust_id = item.Trust_id
                    });
                }
            }

            return Content(JsonConvert.SerializeObject(getdynamicDataForTrusts, Formatting.None,
                        new JsonSerializerSettings()
                        {
                            ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                        }), "application/json");
        }

        [HttpPost]
        public ActionResult GetSavedDataForAssociation()
        {
            IRCAMEntities ctx = new IRCAMEntities();

            List<GetdynamicDataForAssociation> getdynamicDataForAssociations = new List<GetdynamicDataForAssociation>();

            var appID = Session["SavedReferenceNo"].ToString();
            var record = ctx.dynamicDataForAssociations.Where(x => x.AppNumber.Equals(appID));

            if (record != null)
            {
                foreach (var item in record)
                {
                    getdynamicDataForAssociations.Add(new GetdynamicDataForAssociation
                    {
                        contactNum = item.contactNum,
                        MemberIDNum = item.MemberIDNum,
                        idOfOther = item.idOfOther,
                        Proxy = item.Proxy,
                        emailAddress = item.emailAddress,
                        memberName = item.memberName,
                        Name = item.Name,
                        RegistrationNum = item.RegistrationNum,
                        propertyKey = item.propertyKey,
                        rateNum = item.rateNum,
                        Specify = item.Specify
                    });
                }
            }

            return Content(JsonConvert.SerializeObject(getdynamicDataForAssociations, Formatting.None,
                        new JsonSerializerSettings()
                        {
                            ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                        }), "application/json");
        }

        [HttpPost]
        public ActionResult GetDataForDirectors()
        {
            IRCAMEntities ctx = new IRCAMEntities();
            List<GetdynamicDataForDirector> getdynamicDataForDirectors = new List<GetdynamicDataForDirector>();

            var appID = Session["ReferenceNo"].ToString();

            var record = ctx.dynamicDataForDirectors.Where(x => x.AppNumber.Equals(appID));

            if (record != null)
            {
                foreach (var item in record)
                {
                    getdynamicDataForDirectors.Add(new GetdynamicDataForDirector
                    {
                        businessComName = item.businessComName,
                        BusinessNameTradingAs = item.BusinessNameTradingAs,
                        businessRegNo = item.businessRegNo,
                        contact_no = item.contact_no,
                        dirBusid = item.dirBusid,
                        directorsIdNo = item.directorsIdNo,
                        directorsName = item.directorsName,
                        E_mail = item.E_mail,
                        Proxy = item.Proxy,
                        propertyKey = item.propertyKey,
                        rateNum = item.rateNum
                    });
                }
            }

            return Content(JsonConvert.SerializeObject(getdynamicDataForDirectors, Formatting.None,
                        new JsonSerializerSettings()
                        {
                            ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                        }), "application/json");
        }

        //[HttpPost]
        //public ActionResult GetDataForPartners()
        //{
        //    IRCAMEntities ctx = new IRCAMEntities();
        //    var appID = Session["ReferenceNo"].ToString();
        //    var record = ctx.dynamicDataForPartners.Where(x => x.app.Equals(appID)).ToList();

        //    return Content(JsonConvert.SerializeObject(record, Formatting.None,
        //                new JsonSerializerSettings()
        //                {
        //                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore
        //                }), "application/json");
        //}

        [HttpPost]
        public ActionResult GetDataForAssociation()
        {
            IRCAMEntities ctx = new IRCAMEntities();
            var appID = Session["ReferenceNo"].ToString();

            List<GetdynamicDataForAssociation> getdynamicDataForAssociations = new List<GetdynamicDataForAssociation>();

            var record = ctx.dynamicDataForAssociations.Where(x => x.AppNumber.Equals(appID));

            if (record != null)
            {
                foreach (var item in record)
                {
                    getdynamicDataForAssociations.Add(new GetdynamicDataForAssociation
                    {
                        contactNum = item.contactNum,
                        MemberIDNum = item.MemberIDNum,
                        idOfOther = item.idOfOther,
                        Proxy = item.Proxy,
                        emailAddress = item.emailAddress,
                        memberName = item.memberName,
                        Name = item.Name,
                        RegistrationNum = item.RegistrationNum,
                        propertyKey = item.propertyKey,
                        rateNum = item.rateNum,
                        Specify = item.Specify
                    });
                }
            }

            return Content(JsonConvert.SerializeObject(getdynamicDataForAssociations, Formatting.None,
                        new JsonSerializerSettings()
                        {
                            ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                        }), "application/json");
        }

        [HttpPost]
        public ActionResult GetDataTrustDetails()
        {
            IRCAMEntities ctx = new IRCAMEntities();
            var appID = Session["ReferenceNo"].ToString();

            List<GetdynamicDataForTrust> getdynamicDataForTrusts = new List<GetdynamicDataForTrust>();

            var record = ctx.dynamicDataForTrusts.Where(x => x.AppNumber.Equals(appID));

            if (record != null)
            {
                foreach (var item in record)
                {
                    getdynamicDataForTrusts.Add(new GetdynamicDataForTrust
                    {
                        contact_no = item.contact_no,
                        E_mail = item.E_mail,
                        Proxy = item.Proxy,
                        truseetID = item.truseetID,
                        trusteeName = item.trusteeName,
                        trustName = item.trustName,
                        trustRegNum = item.trustRegNum,
                        trustTradeName = item.trustTradeName,
                        Trust_id = item.Trust_id
                    });
                }
            }

            return Content(JsonConvert.SerializeObject(getdynamicDataForTrusts, Formatting.None,
                        new JsonSerializerSettings()
                        {
                            ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                        }), "application/json");
        }

        [HttpPost]
        public ActionResult DeleteAccountNumbers(string billsId)
        {
            int billsIdx = Convert.ToInt32(billsId);
            int inserted = 0;
            //int insertedresult = 0;

            IRCAMEntities ctx = new IRCAMEntities();
            var appID = Session["ReferenceNo"].ToString();
            var record = ctx.dynamicDataForBills.FirstOrDefault(x => x.billsId == billsIdx);

            if (record != null)
            {
                ctx.dynamicDataForBills.Remove(record);
                ctx.SaveChanges();
                inserted = 1;
            }

            return Content(JsonConvert.SerializeObject(inserted, Formatting.None,
                        new JsonSerializerSettings()
                        {
                            ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                        }), "application/json");
        }

        [HttpPost]
        public ActionResult DeleteDataForCC(string idCc)
        {
            int billsIdx = Convert.ToInt32(idCc);
            int inserted = 0;
            //int insertedresult = 0;

            IRCAMEntities ctx = new IRCAMEntities();
            var appID = Session["ReferenceNo"].ToString();
            var record = ctx.dynamicDataForCcs.FirstOrDefault(x => x.idCc == billsIdx);

            if (record != null)
            {
                ctx.dynamicDataForCcs.Remove(record);
                ctx.SaveChanges();
                inserted = 1;
            }

            return Content(JsonConvert.SerializeObject(inserted, Formatting.None,
                        new JsonSerializerSettings()
                        {
                            ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                        }), "application/json");
        }

        [HttpPost]
        public ActionResult DeleteDataForDirectors(string dirBusid)
        {
            int billsIdx = Convert.ToInt32(dirBusid);
            int inserted = 0;
            //int insertedresult = 0;

            IRCAMEntities ctx = new IRCAMEntities();
            var appID = Session["ReferenceNo"].ToString();
            var record = ctx.dynamicDataForDirectors.FirstOrDefault(x => x.dirBusid == billsIdx);

            if (record != null)
            {
                ctx.dynamicDataForDirectors.Remove(record);
                ctx.SaveChanges();
                inserted = 1;
            }

            return Content(JsonConvert.SerializeObject(inserted, Formatting.None,
                        new JsonSerializerSettings()
                        {
                            ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                        }), "application/json");
        }

        [HttpPost]
        public ActionResult DeleteSavedDataForDirectors(string dirBusid)
        {
            int billsIdx = Convert.ToInt32(dirBusid);
            int inserted = 0;
            //int insertedresult = 0;

            IRCAMEntities ctx = new IRCAMEntities();
            var appID = Session["SavedReferenceNo"].ToString();
            var record = ctx.dynamicDataForDirectors.FirstOrDefault(x => x.dirBusid == billsIdx);

            if (record != null)
            {
                ctx.dynamicDataForDirectors.Remove(record);
                ctx.SaveChanges();
                inserted = 1;
            }

            return Content(JsonConvert.SerializeObject(inserted, Formatting.None,
                        new JsonSerializerSettings()
                        {
                            ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                        }), "application/json");
        }

        [HttpPost]
        public ActionResult DeleteTrustDetails(string Trust_id)
        {
            int billsIdx = Convert.ToInt32(Trust_id);
            int inserted = 0;
            //int insertedresult = 0;

            IRCAMEntities ctx = new IRCAMEntities();
            var appID = Session["ReferenceNo"].ToString();
            var record = ctx.dynamicDataForTrusts.FirstOrDefault(x => x.Trust_id == billsIdx);

            if (record != null)
            {
                ctx.dynamicDataForTrusts.Remove(record);
                ctx.SaveChanges();
                inserted = 1;
            }

            return Content(JsonConvert.SerializeObject(inserted, Formatting.None,
                        new JsonSerializerSettings()
                        {
                            ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                        }), "application/json");
        }

        [HttpPost]
        public ActionResult DeleteAssociationDetails(string idOfOther)
        {
            int billsIdx = Convert.ToInt32(idOfOther);
            int inserted = 0;
            //int insertedresult = 0;

            IRCAMEntities ctx = new IRCAMEntities();
            var appID = Session["ReferenceNo"].ToString();
            var record = ctx.dynamicDataForAssociations.FirstOrDefault(x => x.idOfOther == billsIdx);

            if (record != null)
            {
                ctx.dynamicDataForAssociations.Remove(record);
                ctx.SaveChanges();
                inserted = 1;
            }

            return Content(JsonConvert.SerializeObject(inserted, Formatting.None,
                        new JsonSerializerSettings()
                        {
                            ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                        }), "application/json");
        }
        //qurries

        [HttpPost]

        public JsonResult ResolveQueriesByAppNumber(string appNo, string email, string name)
        {

            //IRCAMEntities ctx = new IRCAMEntities();
            Models.IRCAMDBModels.AppSetting RCSBaseURL = new Models.IRCAMDBModels.AppSetting();
            Models.IRCAMDBModels.AppSetting RCSResetPassword = new Models.IRCAMDBModels.AppSetting();
            Models.IRCAMDBModels.AppSetting RCSResetPasswordExpiryTime = new Models.IRCAMDBModels.AppSetting();

            using (var ctx = new IRCAMEntities())
            {
                // 1. Find all unresolved queries for the given AppNo
                var queries = ctx.QueryApplicationTbs
                                 .Where(q => q.AppNumber == appNo && q.queryStatus != "Resolved")
                                 .ToList();

                foreach (var query in queries)
                {
                    query.queryStatus = "Resolved";
                }

                // 2. Update App_Status in transferInfoTable
                var transferInfo = ctx.transferInfoTables
                                      .FirstOrDefault(t => t.AppNumber == appNo);

                if (transferInfo != null)
                {
                    transferInfo.App_Status = "Awaiting Assessment Payment";

                    //send email //
                    RCSBaseURL = ctx.AppSettings.FirstOrDefault(o => o.Key == AppSettingKeys.RCSBaseURL);
                    RCSResetPassword = ctx.AppSettings.FirstOrDefault(o => o.Key == AppSettingKeys.BackOfficeNewUserEmail);


                    var fullURI = String.Format("{0}{1}", RCSBaseURL.Value, RCSResetPassword.Value);



                    RCSEmail mail = new RCSEmail();
                    mail.GeneretaAttorneyQueryEmail(name, email, "RCS Resolved Query", fullURI, appNo);


                }

                ctx.SaveChanges();
            }

            return Json(new { success = true });
        }

        //ends
        [HttpPost]
        public ActionResult GetUser(string id)
        {
            IRCAMEntities ctx = new IRCAMEntities();
            int attorneyID = Convert.ToInt32(id);
            // var record = new List<sub_users>();
            var record = (from d in ctx.sub_users
                          where d.id == attorneyID
                          select new
                          {
                              id = d.id,
                              sub_title = d.sub_title,
                              sub_Last = d.sub_Last,
                              sub_First = d.sub_First,
                              Sub_IdNum = d.Sub_IdNum,
                              sub_PractNum = d.sub_PractNum,
                              sub_Fcc = d.sub_Fcc,
                              sub_CellNum = d.sub_CellNum,
                              sub_WorkNum = d.sub_WorkNum,
                              sub_Email = d.sub_Email,
                              sub_Pass = d.sub_Pass,
                              sub_Role = d.sub_Role,
                              sub_firmOwner = d.sub_firmOwner,
                              sub_Status = d.sub_Status,
                              Sub_modBy = d.Sub_modBy,
                              sub_comment = d.sub_comment,
                              lawCheck = d.lawCheck,
                              Guid = d.Guid,
                              email_verified = d.email_verified,
                              FFC_Link = d.FFC_Link
                          }).ToList();


            return Content(JsonConvert.SerializeObject(record), "application/json");
        }

        //==========SEND EMAIL AdministratorIRCAMsaveMail2 =====//
        public ContentResult AdministratorIRCAMsaveMail2(string callback, obj obj)
        {
            var baseURL = "http://10.10.6.105";

            ///IRCAMAPI/AdministratorIRCAM/saveMail2.php

            var apixz = obj;

            var paramts = "Sender=" + obj.Sender +
                           "&Reciever=" + obj.Reciever +
                           "&BadgeCountBO=" + obj.BadgeCountBO +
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

        //==============EMAILS ATT DEP=========================//

        public ContentResult SaveDepartmentsATTEmailsRedone(string callback, Deptobj obj)
        {
            var baseURL = "http://10.10.6.105";

            var apixz = obj;

            var paramts = "Sender=" + obj.Sender +
                           "&Reciever=" + obj.Reciever +
                           "&BadgeCountBO=" + obj.BadgeCountBO +
                           "&Message=" + obj.Message +
                           "&ApplicationNumber=" + obj.ApplicationNumber +
                           "&SenderEmailAddress=" + obj.SenderEmailAddress +
                           "&RecieverEmailAddress=" + obj.RecieverEmailAddress +
                           "&Role=" + obj.Role +
                           "&DPID=" + obj.DPID +
                           "&callback=" + callback;

            var path = "/IRCAMAPI/AdministratorIRCAM/SaveDepartmentsATTEmailsRedone.php?" + paramts;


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

        public ActionResult Communication(string _q)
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
                              sub_Last = c.sub_Last
                          }).FirstOrDefault();

            ViewBag.ApplicationNumber = record.AppNumber;
            ViewBag.rateNumber = record.ratesNumber;
            ViewBag.ERFDescription = record.erfDescription;
            ViewBag.Attorney = record.sub_First + " " + record.sub_Last;

            var reco = ctx.CommunicationBOATTs.Where(x => x.ApplicationNumber.Equals(_q)).ToList().OrderByDescending(s => s.id);

            return View(reco);
        }

        public ContentResult IRCAMAPIReinstate(string callback, string q)
        {
            IRCAMEntities ctx = new IRCAMEntities();

            var descrpt = AESEncrytDecry.DecryptStringAES(q);
            var base64EncodedBytes = System.Convert.FromBase64String(descrpt);
            int id = int.Parse(System.Text.Encoding.UTF8.GetString(base64EncodedBytes));

            var reco = ctx.sub_users.FirstOrDefault(x => x.id.Equals(id));

            if (reco != null)
            {
                reco.sub_Status = "active";
                ctx.Entry(reco).State = EntityState.Modified;
                var insertedRec = ctx.SaveChanges();
            }


            //  var Returnedjson = "";
            return Content(String.Format("{0}({1});",
            callback,
            new JavaScriptSerializer().Serialize(new { a = 1 })),
            "application/javascript");
        }

        public ActionResult CountQueries(string app_number)
        {
            using (IRCAMEntities ctx = new IRCAMEntities())
            {
                // Query to count the number of active queri
                int activeQueryCount = (from d in ctx.QueryApplicationTbs
                                        where d.AppNumber.Equals(app_number)
                                        && d.queryStatus.Equals("active")
                                        select d).Count();

                // Return the count as JSON
                return Content(JsonConvert.SerializeObject(activeQueryCount), "application/json");
            }
        }


        [HttpPost]
        public ActionResult ManageQueries(string applicationNumber)
        {
            IRCAMEntities ctx = new IRCAMEntities();
            //var reco = ctx.QueryApplicationTbs.Where(x => x.AppNumber.Equals(applicationNumber)).ToList();//.OrderByDescending(s => s.queryId);
            //var jsonData = Json(reco, JsonRequestBehavior.AllowGet);

            //var rec = ctx.QueryApplicationTbs.Where(r => r.AppNumber.Equals(applicationNumber));

            var record = (from d in ctx.QueryApplicationTbs
                          join c in ctx.sub_users on d.user_id equals c.id
                          where d.AppNumber.Equals(applicationNumber)
                          && d.queryStatus.Equals("active")
                          select new
                          {
                              queryId = d.queryId,
                              queryType = d.queryType,
                              queryComm = d.queryComm,
                              queryRemoveReason = d.queryRemoveReason,
                              sub_Last = c.sub_Last,
                              sub_First = c.sub_First
                          }).ToList();


            return Content(JsonConvert.SerializeObject(record), "application/json");
        }

        [HttpPost]
        public JsonResult GetDepartments(string applicationNumber)
        {
            IRCAMEntities ctx = new IRCAMEntities();
            var reco = ctx.DepartmentNames.ToList();
            return Json(reco);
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
                    a.BadgeCountATT = 0;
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
        public JsonResult UpdateConveyancer(string cellOfCon, string workOfCon)
        {
            IRCAMEntities ctx = new IRCAMEntities();
            int ssub_AgentDatag = Convert.ToInt32(Session["AttorneyID"].ToString());
            var reco = ctx.sub_users.FirstOrDefault(x => x.id == ssub_AgentDatag);

            if (reco != null)
            {
                reco.sub_CellNum = cellOfCon;
                reco.sub_WorkNum = workOfCon;
                ctx.Entry(reco).State = EntityState.Modified;
                ctx.SaveChanges();
            }

            return Json('1');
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
                    a.BadgeCountATT = 0;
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
        public ActionResult CancelThisApp(string applicationNumber)
        {
            IRCAMEntities ctx = new IRCAMEntities();
            var result = 0;
            var reco = ctx.transferInfoTables.FirstOrDefault(x => x.AppNumber.Equals(applicationNumber));

            if (reco != null)
            {
                try
                {
                    ctx.transferInfoTables.Remove(reco);
                    ctx.SaveChanges();
                    result = 1;

                }
                catch (Exception e)
                {
                    result = 0;
                }

            }
            else
            {
                result = 0;
            }

            var jdata = JsonConvert.SerializeObject(result);

            return Content(jdata, "application/json");
        }

        [HttpPost]
        public JsonResult DeleteApp(string applicationNumber, string Comments)
        {
            IRCAMEntities ctx = new IRCAMEntities();
            var reco = ctx.transferInfoTables.FirstOrDefault(x => x.AppNumber.Equals(applicationNumber));

            var isDeleted = 0;
            if (reco != null)
            {
                reco.App_Status = "Deleted";
                reco.con_Com = Comments;
                ctx.Entry(reco).State = EntityState.Modified;
                ctx.SaveChanges();

                isDeleted = 1;

                //updatedAuditTable(applicationNumber, "Deleted", reco.transferType);
            }
            else
            {
                isDeleted = 0;
            }

            return Json(isDeleted);
        }

        public async Task<ActionResult> displayWholeAppAppNumber(string AppNumber)
        {
            dynamic json = "";
            ApplicationSetting appSetting = new ApplicationSetting(AppSettingKeys.RCSBackEndApIBaseUrl);
            var client = new RestClient(appSetting.AppSettingValue);
            var request = new RestRequest("/api/RCS/displayWholeApp?AppNumber=" + AppNumber + "&callback=11", Method.GET);
            request.RequestFormat = DataFormat.Json;

            var response = await client.ExecuteAsync(request);

            var status = response.StatusCode;

            HttpStatusCode statusCode = response.StatusCode;
            int numericStatusCode = (int)statusCode;

            if (numericStatusCode == 200)
            {
                var returnedJson = response.Content.Replace("11(", "");

                var trimedJsonData = returnedJson.Replace(")", "");
                var newTrimedJsonData = trimedJsonData.Replace(";", "");

                JavaScriptSerializer serializer = new JavaScriptSerializer();
                dynamic stuffr = JsonConvert.SerializeObject(newTrimedJsonData);

                json = JsonConvert.DeserializeObject(stuffr);
            }

            var jsonResults = json.Replace(";", "");
            var datad = jsonResults;
            dynamic jobj = JObject.Parse(datad);

            return new JSONNetResult(jobj);
        }
        public JsonResult IsSharePointDocument(bool isSharePointDocument)
        {
            return Json(isSharePointDocument, JsonRequestBehavior.AllowGet);
        }
        public async Task<ActionResult> ViewDocument(string address, string fileName = null)
        {
            try
            {
                SharePointDocument document =
                    await DocumentManagementHelper.DownloadFile(address);

                var file = document.FileContent;
                fileName = fileName ?? document.FileName;

                string mimeType = MimeMapping.GetMimeMapping(fileName);

                return File(file, mimeType, fileName);
            }
            catch (Exception)
            {
                return new HttpStatusCodeResult(500);
            }
        }

        public async Task<ActionResult> ViewDocument2(string q, string fileName = null)
        {
            try
            {
                string descrpt = AESEncrytDecry.DecryptStringAES(q);
                string pars = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(descrpt));

                string address = pars;
                SharePointDocument document = await DocumentManagementHelper.DownloadFile(address);
                string mimeType = MimeMapping.GetMimeMapping(fileName);
                var file = document.FileContent;

                return File(file, mimeType, fileName);
            }
            catch (Exception)
            {
                return new HttpStatusCodeResult(500);
            }
        }

        public async Task<ActionResult> GetFomatDetailsRateNumber(string q)
        {

            dynamic json = "";
            string[] passedData = q.Split('_');
            ApplicationSetting applicationSetting = new ApplicationSetting(AppSettingKeys.RCSBackEndApIBaseUrl);
            var client = new RestClient(applicationSetting.AppSettingValue);

            var request = new RestRequest("/api/RCS/GetFomatDetails?RateNumber=" + passedData[0] + "&AppNumber=" + passedData[1] + "&callback=11", Method.GET)
            {
                RequestFormat = DataFormat.Json
            };

            var response = await client.ExecuteAsync(request);
            var status = response.StatusCode;
            HttpStatusCode statusCode = response.StatusCode;

            int numericStatusCode = (int)statusCode;

            if (numericStatusCode == 200)
            {
                var returnedJson = response.Content.Replace("11(", "");
                var removeLast = returnedJson.Replace(")", "");
                var removeLasts = removeLast.Replace(";", "");
                dynamic api = JObject.Parse(removeLasts);

                json = api;
            }

            var jsonResults = json;

            return new JSONNetResult(jsonResults);

        }

        [HttpPost]
        public JsonResult SaveSessionAppNo(string applicationNumber)
        {
            Session["SavedReferenceNo"] = applicationNumber;

            return Json("1");
        }

        [HttpPost]
        public JsonResult CheckVACorrection(string rateNumber)
        {
            IRCAMEntities ctx = new IRCAMEntities();
            var re = 0;
            var reco = ctx.VA_CorrectionData.FirstOrDefault(x => x.ratesNumber.Equals(rateNumber) && x.isApproved == false);

            if (reco != null)
            {
                re = 1;
            }
            return Json(re);
        }

        [HttpPost]
        public JsonResult VA_CorrectionData(string ratesNumber,
            string propertyKey,
            string erfDescription,
            string extent, string category, string physicalAddress, string DoorNo, string sub_AgentData, string firm_owner, string con_Com, string email_Send, string AppNumber)
        {

            int ssub_AgentDatag = Convert.ToInt32(sub_AgentData);
            int sfirm_owner = Convert.ToInt32(firm_owner);

            IRCAMEntities ctx = new IRCAMEntities();
            VA_CorrectionData vA_CorrectionData = new VA_CorrectionData();
            vA_CorrectionData.ratesNumber = ratesNumber;
            vA_CorrectionData.propertyKey = propertyKey;
            vA_CorrectionData.erfDescription = erfDescription;
            vA_CorrectionData.extent = extent;
            vA_CorrectionData.category = category;
            vA_CorrectionData.physicalAddress = physicalAddress;
            vA_CorrectionData.DoorNo = DoorNo;
            vA_CorrectionData.AppNumber = AppNumber;
            vA_CorrectionData.sub_AgentData = ssub_AgentDatag;
            vA_CorrectionData.firm_owner = sfirm_owner;
            vA_CorrectionData.con_Com = con_Com;
            vA_CorrectionData.email_Send = email_Send;
            vA_CorrectionData.isApproved = false;

            ctx.VA_CorrectionData.Add(vA_CorrectionData);
            ctx.SaveChanges();

            return Json("1");
        }

        [HttpPost]
        public JsonResult WithdrawApp(string applicationNumber, string Comments)
        {
            IRCAMEntities ctx = new IRCAMEntities();
            var reco = ctx.transferInfoTables.FirstOrDefault(x => x.AppNumber.Equals(applicationNumber));

            var isDeleted = 0;
            if (reco != null)
            {
                reco.App_Status = "Withdrawn";
                reco.con_Com = Comments;
                ctx.Entry(reco).State = EntityState.Modified;
                ctx.SaveChanges();

                isDeleted = 1;

                //updatedAuditTable(applicationNumber, "Deleted", reco.transferType);
            }
            else
            {
                isDeleted = 0;
            }

            return Json(isDeleted);
        }

        [HttpPost]
        public async Task<FileResult> _RCC(string _ref)
        {
            if (_ref == null)
                return null;
            using (IRCAMEntities iRCAMEntities = new IRCAMEntities())
            {
                ApplicationSetting appSetting = new ApplicationSetting(AppSettingKeys.RCSBackEndApIBaseUrl);
                string rcsBackApiBaseUrl = appSetting.AppSettingValue;

                HttpResponseMessage file = new HttpResponseMessage();
                var client = new HttpClient();
                Task<HttpResponseMessage> response1 = client.GetAsync($"{rcsBackApiBaseUrl}/api/RCC/GenerateRCC?AppNumber={_ref}");
                file = response1.Result;
                return File(await file.Content.ReadAsByteArrayAsync(), "application/octet-stream", $"{_ref}.PDF");
            }
        }

        private void updatedAuditTable(string applicationNumber, string status, string transferType)
        {
            IRCAMEntities ctx = new IRCAMEntities();
            AuditTableForApplication auditTableForApplication = new AuditTableForApplication();
            auditTableForApplication.AppNumber = applicationNumber;
            auditTableForApplication.subUser_id = Convert.ToInt32(Session["AttorneyID"]);
            auditTableForApplication.subFirst_name = Session["AttorneyName"].ToString();
            auditTableForApplication.subLast_name = Session["AttorneyLastName"].ToString();
            auditTableForApplication.subUser_role = Session["AttorneyRoleName"].ToString();
            auditTableForApplication.App_Status = status;
            auditTableForApplication.transferType = transferType;
            auditTableForApplication.firm_owner = Convert.ToInt32(Session["AttorneyFirm"]);
            auditTableForApplication.StageSaved = "TransferInfo";
            auditTableForApplication.Action = "Insert";
            auditTableForApplication.DateCap = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd"));
            auditTableForApplication.TimeCap = DateTime.Now.TimeOfDay;

            ctx.AuditTableForApplications.Add(auditTableForApplication);
            ctx.SaveChanges();
        }

        public ActionResult admin_Dash()
        {
            Mvc.ViewModels.UserLogViewModel userLog = new Mvc.ViewModels.UserLogViewModel();
            if (Session["UserProfile"] != null)
            {
                userLog = Session["UserProfile"] as Mvc.ViewModels.UserLogViewModel;
            }
            else
            {
                Session["UserProfile"] = TempData["LoggedinData"];
                userLog = Session["UserProfile"] as Mvc.ViewModels.UserLogViewModel;

            }

            ViewBag.id = userLog.Notneeded.id;
            ViewBag.sub_title = userLog.Notneeded.sub_title;
            ViewBag.sub_Last = userLog.Notneeded.sub_Last;
            ViewBag.sub_First = userLog.Notneeded.sub_First;
            ViewBag.Sub_IdNum = userLog.Notneeded.Sub_IdNum;
            ViewBag.sub_Fcc = userLog.Notneeded.sub_Fcc;
            ViewBag.sub_CellNum = userLog.Notneeded.sub_CellNum;
            ViewBag.sub_WorkNum = userLog.Notneeded.sub_WorkNum;
            ViewBag.sub_Email = userLog.Notneeded.sub_Email;
            ViewBag.sub_Pass = userLog.Notneeded.sub_Pass;
            ViewBag.sub_Role = userLog.Notneeded.sub_Role;
            ViewBag.sub_firmOwner = userLog.Notneeded.sub_firmOwner;
            ViewBag.sub_Status = userLog.Notneeded.sub_Status;
            ViewBag.lawCheck = userLog.Notneeded.lawCheck;
            ViewBag.email_verified = userLog.Notneeded.email_verified;

            Session["id"] = userLog.Notneeded.id;
            Session["sub_title"] = userLog.Notneeded.sub_title;
            Session["sub_Last"] = userLog.Notneeded.sub_Last;
            Session["sub_First"] = userLog.Notneeded.sub_First;
            Session["Sub_IdNum"] = userLog.Notneeded.Sub_IdNum;
            Session["sub_Fcc"] = userLog.Notneeded.sub_Fcc;
            Session["sub_CellNum"] = userLog.Notneeded.sub_CellNum;
            Session["sub_WorkNum"] = userLog.Notneeded.sub_WorkNum;
            Session["sub_Email"] = userLog.Notneeded.sub_Email;
            Session["sub_Pass"] = userLog.Notneeded.sub_Pass;
            Session["sub_Role"] = userLog.Notneeded.sub_Role;
            Session["sub_firmOwner"] = userLog.Notneeded.sub_firmOwner;
            Session["sub_Status"] = userLog.Notneeded.sub_Status;
            Session["lawCheck"] = userLog.Notneeded.lawCheck;
            Session["email_verified"] = userLog.Notneeded.email_verified;

            return View(userLog);
        }
        public ActionResult PurchersMiniDetailsAppNumber(string AppNumber)
        {
            dynamic json = "";

            var rcsAPIURl = ConfigurationManager.AppSettings["RCSWebAPI"];
            var client = new RestClient(rcsAPIURl);


            var request = new RestRequest("/api/RCS/PurchersMiniDetails?AppNumber=" + AppNumber + "&callback=11", Method.GET);
            request.RequestFormat = DataFormat.Json;

            var response = client.Execute(request);

            var status = response.StatusCode;

            HttpStatusCode statusCode = response.StatusCode;
            int numericStatusCode = (int)statusCode;

            if (numericStatusCode == 200)
            {
                var returnedJson = response.Content.Replace("11(", "");

                var removeLast = returnedJson.Replace(")", "");

                var removeLasts = removeLast.Replace(";", "");

                dynamic api = JObject.Parse(removeLasts);

                json = api;
            }

            var jsonResults = json;
            return new JSONNetResult(jsonResults);
        }

        public ActionResult displayByOwnerIDForUser(int? id, int? userID)
        {
            dynamic json = "";
            IRCAMEntities ctx = new IRCAMEntities();

            var reco = (from d in ctx.transferInfoTables
                        join c in ctx.sub_users on d.sub_AgentData equals c.id
                        where d.firm_owner == id && d.sub_AgentData == userID
                        orderby d.trans_info_id descending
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
                        }).ToList().AsEnumerable();

            var jsonResults = reco;
            // jsonResults.MaxJsonLength = int.MaxValue;
            var jdata = JsonConvert.SerializeObject(reco);
            var rt = Json(reco);
            // return new JSONNetResult(jsonResults);            
            // return Json(reco);
            return Content(jdata, "application/json");
        }
        public ActionResult displayByOwnerIDForAll(int? id)
        {
            dynamic json = "";
            IRCAMEntities ctx = new IRCAMEntities();

            var reco = (from d in ctx.transferInfoTables
                        join c in ctx.sub_users on d.sub_AgentData equals c.id
                        where d.firm_owner == id
                        orderby d.trans_info_id descending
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
                        }).ToList().AsEnumerable();

            var jsonResults = reco;
            // jsonResults.MaxJsonLength = int.MaxValue;
            var jdata = JsonConvert.SerializeObject(reco);
            var rt = Json(reco);
            // return new JSONNetResult(jsonResults);            
            // return Json(reco);
            return Content(jdata, "application/json");
        }
        //=============V1/GenerateReferenceNo==================//
        public ContentResult GenerateReferenceNo(string callback)
        {
            var baseURL = "http://10.10.7.101:27004";

            var Returnedjson = "";

            var client = new RestClient(baseURL);
            var request = new RestRequest("/esbapi/V1/GenerateReferenceNo?orgprocessid=57&seqname=RCS&callback=" + callback, Method.GET);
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
        //===============ApplicationNumberInsert=============//
        [HttpPost]
        public ActionResult ApplicationNumberInsert(string application_number)
        {
            IRCAMEntities ctx = new IRCAMEntities();
            string response = "";
            try
            {
                if (!String.IsNullOrEmpty(application_number))
                {
                    Application_Ref_Table applicationRef = new Application_Ref_Table();
                    applicationRef.application_number = application_number;
                    applicationRef.application_number_date = DateTime.Now;
                    var timespan = DateTime.Now.TimeOfDay.ToString("hh\\:mm\\:ss\\.ffffff");
                    applicationRef.application_number_time = TimeSpan.Parse(timespan);
                    ctx.Application_Ref_Table.Add(applicationRef);
                    ctx.SaveChanges();

                    Session["ReferenceNo"] = application_number;
                    response = "Success";
                }
                else
                {
                    response = "Error";
                }
            }
            catch (Exception e)
            {
                response = "Error";
            }


            return Json(response, "application/javascript");
        }
        public ContentResult CopyRecordsByRateNumber(string callback, string q)
        {
            try
            {
                ApplicationSetting appSetting = new ApplicationSetting(AppSettingKeys.RCSBaseURL);
                var baseURL = appSetting.AppSettingValue;
                var descrpt = AESEncrytDecry.DecryptStringAES(q);
                var base64EncodedBytes = System.Convert.FromBase64String(descrpt);
                var paramz = System.Text.Encoding.UTF8.GetString(base64EncodedBytes);

                int idStartIndex = paramz.IndexOf("id=") + 3;
                int idEndIndex = paramz.IndexOf("&", idStartIndex);

                if (idEndIndex == -1)
                {
                    idEndIndex = paramz.Length;
                }

                string appnum = paramz.Substring(idStartIndex, idEndIndex - idStartIndex);

                using (IRCAMEntities ctx = new IRCAMEntities())
                {

                    var recordsToCopy = ctx.AssessmentReports
                        .Where(record => record.APPLICATION_NO == appnum)
                        .ToList();

                    var newRecords = new List<OldAssessmentReport>();

                    foreach (var record in recordsToCopy)
                    {
                        var newRecord = new OldAssessmentReport
                        {
                            GUID = record.GUID,
                            PROPERTY_KEY = record.PROPERTY_KEY,
                            CUST_ACC_NO = record.CUST_ACC_NO,
                            METER_NO = record.METER_NO,
                            DEPARTMENT = record.DEPARTMENT,
                            POD_NO = record.POD_NO,
                            CURRENT_CHARGES = record.CURRENT_CHARGES,
                            ADVANCED_CHARGES = record.ADVANCED_CHARGES,
                            CREATEDATE = record.CREATEDATE.ToShortDateString(),
                            CREATEDBY = record.CREATEDBY,
                            PAYIN_NO = record.PAYIN_NO,
                            APPLICATION_NO = record.APPLICATION_NO,
                            ARREARS = record.ARREARS,
                            IOA = record.IOA,
                            DEPARTMENT_DESC = record.DEPARTMENT_DESC,
                            RE_ASSESSDATE = DateTime.Now.ToShortDateString(),
                            UID = null,
                            CREATED_DATE = DateTime.Now,
                        };

                        newRecords.Add(newRecord);
                    }

                    ctx.OldAssessmentReports.AddRange(newRecords);


                    ctx.SaveChanges();


                    copytaly(appnum);
                    DeleteTallyRecords(appnum);
                    DeleteAssessmentReportRecords(appnum);


                    var responseData = new { success = true, message = "Records copied and deleted successfully." };
                    return Content($"{callback}({JsonConvert.SerializeObject(responseData)})", "application/javascript");
                }
            }
            catch (Exception ex)
            {

                var errorData = new { success = false, message = "An error occurred.", error = ex.Message };
                return Content($"{callback}({JsonConvert.SerializeObject(errorData)})", "application/javascript");
            }
        }


        public void DeleteAssessmentReportRecords(string appnum)
        {
            using (IRCAMEntities ctx = new IRCAMEntities())
            {

                var recordsToDelete = ctx.AssessmentReports
                                         .Where(record => record.APPLICATION_NO == appnum)
                                         .ToList();

                if (recordsToDelete.Any())
                {

                    ctx.AssessmentReports.RemoveRange(recordsToDelete);

                    ctx.SaveChanges();
                }
            }
        }


        public void DeleteTallyRecords(string appnum)
        {
            using (IRCAMEntities ctx = new IRCAMEntities())
            {

                var recordsToDelete = ctx.AssessmentReportTallies
                                         .Where(record => record.APPLICATION_NO == appnum)
                                         .ToList();

                if (recordsToDelete.Any())
                {

                    ctx.AssessmentReportTallies.RemoveRange(recordsToDelete);


                    ctx.SaveChanges();
                }
            }
        }


        public void copytaly(string appnum)
        {
            using (IRCAMEntities ctx = new IRCAMEntities())
            {

                var recordsToCopy2 = ctx.AssessmentReportTallies
                                        .Where(record => record.APPLICATION_NO == appnum)
                                        .ToList();


                var newRecords2 = new List<OldAssessmentReportTally>();

                foreach (var record in recordsToCopy2)
                {

                    var newRecord2 = new OldAssessmentReportTally
                    {
                        APPLICATION_NO = record.APPLICATION_NO,
                        CUST_ACC_NO = record.CUST_ACC_NO,
                        PAY_IN_SLIP_NO = record.PAY_IN_SLIP_NO,
                        PAY_IN_SLIP_AMOUNT = record.PAY_IN_SLIP_AMOUNT.ToString(),
                        PAYMENT = record.PAYMENT.ToString(),
                        CREATED_DATE = record.CREATED_DATE.ToString(),
                        MODIFIED_DATE = record.MODIFIED_DATE.ToString(),
                        LAST_EXECUTION_DATE = record.LAST_EXECUTION_DATE.ToString(),
                        UID = string.Empty
                    };


                    newRecords2.Add(newRecord2);
                }


                ctx.OldAssessmentReportTallies.AddRange(newRecords2);


                ctx.SaveChanges();
            }

        }
        public async Task<ContentResult> ReAssessment(string callback, string q)
        {
            ApplicationSetting appSetting = new ApplicationSetting(AppSettingKeys.RCSBaseURL);
            var baseURL = appSetting.AppSettingValue;
            var descrpt = AESEncrytDecry.DecryptStringAES(q);
            var base64EncodedBytes = System.Convert.FromBase64String(descrpt);
            var paramz = System.Text.Encoding.UTF8.GetString(base64EncodedBytes);
            var fullURL = baseURL + paramz;

            string returnedJson = string.Empty;

            try
            {
                var client = new RestClient(baseURL);
                var request = new RestRequest(paramz, Method.GET);
                request.RequestFormat = DataFormat.Json;
                var response = await client.ExecuteAsync(request);

                HttpStatusCode statusCode = response.StatusCode;
                if (statusCode == HttpStatusCode.OK)
                {
                    returnedJson = response.Content;
                }
                else
                {
                    returnedJson = new JavaScriptSerializer().Serialize(new { error = "Request failed", statusCode = statusCode });
                }
            }
            catch (Exception ex)
            {

                returnedJson = new JavaScriptSerializer().Serialize(new { error = "Exception occurred", details = ex.Message });
            }


            string jsonpResponse = string.IsNullOrEmpty(callback)
                ? returnedJson
                : $"{callback}({returnedJson});";

            return Content(jsonpResponse, "application/javascript");
        }
        public void DeleteRecordsByApplicationNumber(string appnum)
        {
            try
            {
                using (IRCAMEntities ctx = new IRCAMEntities())
                {

                    var recordsToDelete = ctx.AssessmentReports
                        .Where(record => record.APPLICATION_NO == appnum)
                        .ToList();

                    if (recordsToDelete.Any())
                    {
                        // Remove the records
                        ctx.AssessmentReports.RemoveRange(recordsToDelete);
                        ctx.SaveChanges();

                    }
                    else
                    {

                    }
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public ActionResult assessmentwaiting(string ApplNo)
        {


            IRCAMEntities ctx = new IRCAMEntities();

            var reco = ctx.transferInfoTables.FirstOrDefault(x => x.AppNumber.Equals(ApplNo));
            if (reco != null)
            {

                reco.App_Status = "Awaiting Assessment Payment";

                ctx.Entry(reco).State = EntityState.Modified;
                var insertedRec = ctx.SaveChanges();
                var recod = ctx.PendingApprovalStagingTBLs.FirstOrDefault(x => x.APPLICATION_NO.Equals(ApplNo));
                recod.IS_CHECKED = "7";
            }




            return Content(JsonConvert.SerializeObject("1"), "application/json");
        }
        public ActionResult SubmitQueryApps(string queryType, string qComment, string ApplNo)
        {
            int transferID = 0;
            int userid = 0;
            //string ConveyancerId = Session["AttorneyID"].ToString();
            //string Conveyancer = Session["AttorneyFirm"].ToString();

            //int firmID = Convert.ToInt32(Conveyancer);
            //int attorneyID = Convert.ToInt32(ConveyancerId);

            IRCAMEntities ctx = new IRCAMEntities();

            var reco = ctx.transferInfoTables.FirstOrDefault(x => x.AppNumber.Equals(ApplNo));
            if (reco != null)
            {
                transferID = reco.trans_info_id;
                userid = Convert.ToInt32(reco.sub_AgentData);

                reco.App_Status = "Query";
                ctx.Entry(reco).State = EntityState.Modified;
                var insertedRec = ctx.SaveChanges();
            }


            QueryApplicationTb queryApplicationTb = new QueryApplicationTb();
            queryApplicationTb.AppNumber = ApplNo;
            queryApplicationTb.queryType = queryType;
            queryApplicationTb.queryComm = qComment;
            queryApplicationTb.queryStatus = "active";
            queryApplicationTb.trans_infoId = transferID;
            queryApplicationTb.user_id = userid;
            queryApplicationTb.createdDate = DateTime.Now;
            ctx.QueryApplicationTbs.Add(queryApplicationTb);
            ctx.SaveChanges();

            reco.App_Status = "Query";
            ctx.Entry(reco).State = EntityState.Modified;
            ctx.SaveChanges();

            return Content(JsonConvert.SerializeObject("1"), "application/json");
        }
        //===============IRCAMAPI/AdministratorIRCAM========//
        public async Task<ContentResult> IRCAMAPIAdministratorIRCAM(string callback, string q)
        {
            ApplicationSetting appSetting = new ApplicationSetting(AppSettingKeys.RCSBaseURL);
            var baseURL = appSetting.AppSettingValue;
            var descrpt = AESEncrytDecry.DecryptStringAES(q);
            var base64EncodedBytes = System.Convert.FromBase64String(descrpt);
            var fullURL = baseURL + System.Text.Encoding.UTF8.GetString(base64EncodedBytes);
            var Returnedjson = "";
            var passingParam = "";
            var paramz = System.Text.Encoding.UTF8.GetString(base64EncodedBytes);
            if (paramz.Contains("?"))
            {
                passingParam = System.Text.Encoding.UTF8.GetString(base64EncodedBytes) + "&callback=" + callback;
            }
            else
            {
                passingParam = System.Text.Encoding.UTF8.GetString(base64EncodedBytes) + "?callback=" + callback;
            }
            var client = new RestClient(baseURL);
            var request = new RestRequest(passingParam, Method.GET);
            request.RequestFormat = DataFormat.Json;
            var response = await client.ExecuteAsync(request);
            var status = response.StatusCode;
            HttpStatusCode statusCode = response.StatusCode;
            int numericStatusCode = (int)statusCode;
            if (numericStatusCode == 200)
            {
                Returnedjson = response.Content;
            }
            else
            {
                return Content(String.Format("{0}({1});", callback, new JavaScriptSerializer().Serialize(new { a = 1 })), "application/javascript");
            }


            return Content(Returnedjson, "application/javascript");

        }


        //view parchaser details

        [HttpGet]
        public ActionResult EditPurchaserNL(string id)
        {
            IRCAMEntities ctx = new IRCAMEntities();
            int attorneyID = Convert.ToInt32(id);
            // var record = new List<sub_users>();
            var record = (from d in ctx.PurchaserInfoTables
                          where d.id_ofPur == attorneyID
                          select new
                          {

                              id = d.id_ofPur,
                              pur_type = d.Pur_Type,
                              Pur_Gender = d.Pur_Gender,
                              Pur_Title = d.Pur_Title,
                              Pur_Marital = d.Pur_Marital,
                              Pur_First = d.Pur_First,
                              Pur_Last = d.Pur_Last,
                              Pur_ID_Num = d.Pur_ID_Num,
                              Pur_DOB = d.Pur_DOB,
                              Pur_Age = d.Pur_Age,
                              Pur_Passport = d.Pur_Passport,
                              Pur_Country_OI = d.Pur_Country_OI,
                              Pur_Nationality = d.Pur_Nationality,
                              Pur_Date_Expiry = d.Pur_Date_Expiry,
                              Pur_Res_Status = d.Pur_Res_Status,
                              Pur_Cell = d.Pur_Cell,
                              Pur_Home = d.Pur_Home,
                              Pur_Work = d.Pur_Work,
                              Pur_Email = d.Pur_Email,
                              JuristicType = d.JuristicType,
                              DeemedName = d.DeemedName,
                              DeemedID = d.DeemedID,
                              DeemedTradName = d.DeemedTradName,
                              Res_Addresses = d.Res_Addresses,
                              Post_Sub = d.Post_Sub,
                              Post_Postal = d.Post_Postal,
                              Dom_Addresses = d.Dom_Addresses,
                              Dom_Sub = d.Dom_Sub,
                              AppNumber = d.AppNumber,
                              Property_info = d.Property_info,
                              rate_numEntered = d.rate_numEntered,
                              sub_AgentData = d.sub_AgentData,
                              App_Status = d.App_Status,
                              con_Com = d.con_Com,
                              firm_owner = d.firm_owner,
                              Pur_Initial = d.Pur_Initial


                          }).SingleOrDefault();
            var json = JsonConvert.SerializeObject(record);

            return Content(json, "application/json");
        }
        //========GENERIC SERVICE==================//
        public async Task<ContentResult> genericServ(string callback, string q)
        {
            ApplicationSetting appSetting = new ApplicationSetting(AppSettingKeys.RCSBackEndApIBaseUrl);
            string baseURL = appSetting.AppSettingValue;
            var descrpt = AESEncrytDecry.DecryptStringAES(q);

            var base64EncodedBytes = System.Convert.FromBase64String(descrpt);

            var fullURL = baseURL + System.Text.Encoding.UTF8.GetString(base64EncodedBytes);

            var Returnedjson = "";
            var passingParam = "";

            var paramz = System.Text.Encoding.UTF8.GetString(base64EncodedBytes);

            if (paramz.Contains("?"))
            {
                passingParam = System.Text.Encoding.UTF8.GetString(base64EncodedBytes) + "&callback=" + callback;
            }
            else
            {
                passingParam = System.Text.Encoding.UTF8.GetString(base64EncodedBytes) + "?callback=" + callback;
            }

            var client = new RestClient(baseURL);
            var request = new RestRequest(passingParam, Method.GET);
            request.RequestFormat = DataFormat.Json;

            var response = await client.ExecuteAsync(request);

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


        //========10.10.7.101:2880 GENERIC SERVICE==================//
     
        [HttpGet]
        public async Task<ContentResult> OwnerDetails(string callback, string rateNumber, string appNumber)
        {
            try
            {
                if (string.IsNullOrEmpty(rateNumber) || string.IsNullOrEmpty(appNumber))
                {
                    var err = new JavaScriptSerializer().Serialize(new { error = "Missing parameters" });
                    return Content($"{callback}({err});", "application/javascript");
                }

       
                ApplicationSetting appSetting = new ApplicationSetting(AppSettingKeys.RCSBackEndApIBaseUrl);
                string baseURL = appSetting.AppSettingValue;

                string endpoint = $"/api/RCS/GetFomatDetails?RateNumber={rateNumber}&AppNumber={appNumber}&callback={callback}";

                var client = new RestClient(baseURL);
                var request = new RestRequest(endpoint, Method.GET);
                request.RequestFormat = DataFormat.Json;

                var response = await client.ExecuteAsync(request);

                if ((int)response.StatusCode == 200)
                {
                    return Content(response.Content, "application/javascript");
                }
                else
                {
                    var err = new JavaScriptSerializer().Serialize(new { error = "API call failed" });
                    return Content($"{callback}({err});", "application/javascript");
                }
            }
            catch (Exception ex)
            {
                var err = new JavaScriptSerializer().Serialize(new { error = ex.Message });
                return Content($"{callback}({err});", "application/javascript");
            }
        }
    

        ///
        public ContentResult genericServ2(string callback, string q)
        {
            IRCAMEntities ctx = new IRCAMEntities();

            SaveResponse saveR = new SaveResponse();

            Output output = new Output();

            var baseURL = "http://10.10.7.14:2881";
            var descrpt = AESEncrytDecry.DecryptStringAES(q);

            var base64EncodedBytes = System.Convert.FromBase64String(descrpt);

            var fullURL = baseURL + System.Text.Encoding.UTF8.GetString(base64EncodedBytes);

            var fullParams = System.Text.Encoding.UTF8.GetString(base64EncodedBytes);

            var listparams = fullParams.Split('&').ToList();


            int subAg = Convert.ToInt32(Session["AttorneyID"]);
            int firmxOwner = Convert.ToInt32(Session["AttorneyFirm"]);
            var AppNum = Session["ReferenceNo"].ToString();


            string propertyType = listparams[0].Split('=')[1];
            string transferType = listparams[1].Split('=')[1];
            string ratesNumber = listparams[2].Split('=')[1];
            string sellingPrice = listparams[3].Split('=')[1];
            string propertyKey = listparams[4].Split('=')[1];
            string organOfState = listparams[5].Split('=')[1];
            string dateOfFinal = listparams[6].Split('=')[1];
            string newSubConfirm = listparams[7].Split('=')[1];
            string consolidation = listparams[8].Split('=')[1];
            string Division_dec = listparams[9].Split('=')[1];
            string Portion_dec = listparams[10].Split('=')[1];
            string deeds_info = listparams[11].Split('=')[1];
            string executorName = listparams[12].Split('=')[1];
            string executorID = listparams[13].Split('=')[1];
            string executorCell = listparams[14].Split('=')[1];
            string executorEmail = listparams[15].Split('=')[1];
            string executorDeceased = listparams[16].Split('=')[1];
            string executorDeceasedID = listparams[17].Split('=')[1];
            string followOnLinked = listparams[18].Split('=')[1];
            string erfDescription = listparams[19].Split('=')[1];
            string extent = listparams[20].Split('=')[1];
            string category = listparams[21].Split('=')[1];
            string physicalAddress = listparams[22].Split('=')[1];
            string Real_Rights = listparams[23].Split('=')[1];
            string Exclusive_UserArea = listparams[24].Split('=')[1];
            string realRightConfirm = listparams[25].Split('=')[1];
            string schemeName = listparams[26].Split('=')[1];
            string originalSsNo = listparams[27].Split('=')[1];
            string newSsNo = listparams[28].Split('=')[1];
            string realRightDescription = listparams[29].Split('=')[1];
            string deedsTown = listparams[30].Split('=')[1];
            string propertyOwnerConfirm = listparams[31].Split('=')[1];
            string AppNumber = AppNum;
            string Property_info = listparams[33].Split('=')[1];
            string rate_numEntered = listparams[34].Split('=')[1];
            int sub_AgentData = subAg;
            string App_Status = listparams[36].Split('=')[1];
            int firm_Owner = firmxOwner;
            string saleDate = listparams[38].Split('=')[1];
            string VolumeNumber = listparams[39].Split('=')[1];
            string useCode = listparams[40].Split('=')[1];

            var userD = ctx.sub_users.FirstOrDefault(x => x.id == sub_AgentData);

            var checkApp = ctx.transferInfoTables.FirstOrDefault(c => c.AppNumber.Equals(AppNumber));

            if (checkApp == null)
            {
                transferInfoTable trT = new transferInfoTable();
                trT.propertyType = propertyType;
                trT.transferType = transferType;
                trT.ratesNumber = ratesNumber;
                trT.sellingPrice = double.Parse(sellingPrice);
                trT.propertyKey = propertyKey;
                trT.organOfState = organOfState;

                var d = dateOfFinal;

                if (d.Equals(""))
                {
                    trT.dateOfFinal = null;
                }
                else
                {
                    trT.dateOfFinal = DateTime.Parse(dateOfFinal);
                }


                trT.newSubConfirm = newSubConfirm;
                trT.consolidation = consolidation;
                trT.Division_dec = Division_dec;
                trT.Portion_dec = Portion_dec;
                trT.deeds_info = deeds_info.Trim();
                trT.executorName = executorName;
                trT.executorID = executorID;
                trT.executorCell = executorCell;
                trT.executorEmail = executorEmail;
                trT.executorDeceased = executorDeceased;
                trT.executorDeceasedID = executorDeceasedID;
                trT.followOnLinked = followOnLinked;
                trT.erfDescription = erfDescription;
                trT.extent = extent;
                trT.category = category;
                trT.physicalAddress = physicalAddress;
                trT.Real_Rights = Real_Rights;
                trT.Exclusive_UserArea = Exclusive_UserArea;
                trT.realRightConfirm = realRightConfirm;
                trT.schemeName = schemeName;
                trT.originalSsNo = originalSsNo;
                trT.newSsNo = newSsNo;
                trT.realRightDescription = realRightDescription;
                trT.deedsTown = deedsTown.Trim();
                trT.propertyOwnerConfirm = propertyOwnerConfirm;
                trT.AppNumber = AppNumber;
                trT.Property_info = int.Parse(Property_info);
                trT.rate_numEntered = rate_numEntered;
                trT.sub_AgentData = sub_AgentData;
                trT.App_Status = App_Status;
                trT.firm_owner = firm_Owner;
                trT.con_Com = null;


                string str = saleDate;
                string[] format = { "yyyy-MM-dd" };
                DateTime date;

                trT.saleDate = DateTime.Parse(str);
                trT.VolumeNumber = VolumeNumber;
                trT.useCode = useCode;

                var insertedRec = 0;
                ctx.transferInfoTables.Add(trT);
                try
                {

                    insertedRec = ctx.SaveChanges();
                }
                catch (DbEntityValidationException ee)
                {
                    foreach (var error in ee.EntityValidationErrors)
                    {
                        foreach (var thisError in error.ValidationErrors)
                        {
                            var errorMessage = thisError.ErrorMessage;
                        }
                    }
                }
                if (insertedRec > 0)
                {

                    var mystageCheck = ctx.ApplicationSavedStages.FirstOrDefault(p => p.APPLICATION_NO.Equals(AppNumber));
                    if (mystageCheck == null)
                    {
                        ApplicationSavedStage applicationSavedStage = new ApplicationSavedStage();
                        applicationSavedStage.APPLICATION_NO = AppNumber;
                        applicationSavedStage.CURRENT_TAG = 1;
                        ctx.ApplicationSavedStages.Add(applicationSavedStage);
                        ctx.SaveChanges();
                    }

                    AuditTableForApplication audit = new AuditTableForApplication();
                    audit.subUser_id = userD.id;
                    audit.subFirst_name = userD.sub_First;
                    audit.subLast_name = userD.sub_Last;
                    audit.subUser_role = userD.sub_Role;
                    audit.AppNumber = AppNumber;
                    audit.App_Status = App_Status;
                    audit.transferType = transferType;
                    audit.ratesNumber = ratesNumber;
                    audit.firm_owner = firm_Owner;
                    audit.TimeCap = DateTime.Now.TimeOfDay;
                    audit.DateCap = DateTime.Now;
                    audit.StageSaved = "TransferInfo";
                    audit.Action = "Insert";

                    ctx.AuditTableForApplications.Add(audit);
                    ctx.SaveChanges();

                    output.msg = 1;
                    output.updateOrDelete = "i";
                }
            }
            else
            {
                //transferInfoTable trT = new transferInfoTable();
                checkApp.propertyType = propertyType;
                checkApp.transferType = transferType;
                checkApp.ratesNumber = ratesNumber;
                checkApp.sellingPrice = double.Parse(sellingPrice);
                checkApp.propertyKey = propertyKey;
                checkApp.organOfState = organOfState;

                var d = dateOfFinal;

                if (d.Equals(""))
                {
                    checkApp.dateOfFinal = null;
                }
                else
                {
                    checkApp.dateOfFinal = DateTime.Parse(dateOfFinal);
                }


                checkApp.newSubConfirm = newSubConfirm;
                checkApp.consolidation = consolidation;
                checkApp.Division_dec = Division_dec;
                checkApp.Portion_dec = Portion_dec;
                checkApp.deeds_info = deeds_info;
                checkApp.executorName = executorName;
                checkApp.executorID = executorID;
                checkApp.executorCell = executorCell;
                checkApp.executorEmail = executorEmail;
                checkApp.executorDeceased = executorDeceased;
                checkApp.executorDeceasedID = executorDeceasedID;
                checkApp.followOnLinked = followOnLinked;
                checkApp.erfDescription = erfDescription;
                checkApp.extent = extent;
                checkApp.category = category;
                checkApp.physicalAddress = physicalAddress;
                checkApp.Real_Rights = Real_Rights;
                checkApp.Exclusive_UserArea = Exclusive_UserArea;
                checkApp.realRightConfirm = realRightConfirm;
                checkApp.schemeName = schemeName;
                checkApp.originalSsNo = originalSsNo;
                checkApp.newSsNo = newSsNo;
                checkApp.realRightDescription = realRightDescription;
                checkApp.deedsTown = deedsTown;
                checkApp.propertyOwnerConfirm = propertyOwnerConfirm;
                checkApp.AppNumber = AppNumber;
                checkApp.Property_info = int.Parse(Property_info);
                checkApp.rate_numEntered = rate_numEntered;
                checkApp.sub_AgentData = sub_AgentData;
                checkApp.App_Status = App_Status;
                checkApp.firm_owner = firm_Owner;
                checkApp.con_Com = null;


                string str = saleDate;
                string[] format = { "yyyy-MM-dd" };
                DateTime date;

                checkApp.saleDate = DateTime.Parse(str);
                checkApp.VolumeNumber = VolumeNumber;
                checkApp.useCode = useCode;
                ctx.Entry(checkApp).State = EntityState.Modified;
                var insertedRec = ctx.SaveChanges();

                if (insertedRec > 0)
                {
                    AuditTableForApplication audit = new AuditTableForApplication();
                    audit.subUser_id = userD.id;
                    audit.subFirst_name = userD.sub_First;
                    audit.subLast_name = userD.sub_Last;
                    audit.subUser_role = userD.sub_Role;
                    audit.AppNumber = AppNumber;
                    audit.App_Status = App_Status;
                    audit.transferType = transferType;
                    audit.ratesNumber = ratesNumber;
                    audit.firm_owner = firm_Owner;
                    audit.TimeCap = DateTime.Now.TimeOfDay;
                    audit.DateCap = DateTime.Now;
                    audit.StageSaved = "TransferInfo";
                    audit.Action = "Updated";

                    ctx.AuditTableForApplications.Add(audit);
                    ctx.SaveChanges();

                    output.msg = 1;
                    output.updateOrDelete = "u";
                }



            }

            Outline outline = new Outline();
            outline.output = output;
            saveR.outline = outline;


            return Content(String.Format("{0}({1});",
                callback,
                new JavaScriptSerializer().Serialize(saveR)),
                "application/javascript");

        }
        public static string Base64Encode(string plainText)
        {
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            return System.Convert.ToBase64String(plainTextBytes);
        }

        public JsonResult VerifyMyEmail(string q)
        {
            var response = 0;
            IRCAMEntities ctx = new IRCAMEntities();
            var reco = ctx.sub_users.FirstOrDefault(x => x.sub_Email.Equals(q));
            if (reco != null)
            {
                response = 1;
            }
            else
            {
                response = 0;
            }

            // dynamic jsonResults = response;
            var json = response;
            var jsonResults = Json(json, JsonRequestBehavior.AllowGet);
            jsonResults.MaxJsonLength = int.MaxValue;
            return jsonResults;
        }


        [HttpPost]
        public ActionResult ReAllApps(int outgoingUser, int User)
        {
            IRCAMEntities ctx = new IRCAMEntities();
            try
            {
                var some = ctx.transferInfoTables.Where(x => x.sub_AgentData == outgoingUser).ToList();
                some.ForEach(a =>
                {
                    a.sub_AgentData = User;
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
            return Content(JsonConvert.SerializeObject(""), "application/json");
        }

        public ActionResult DisplayPurchaserNL(string id)
        {
            IRCAMEntities ctx = new IRCAMEntities();
            int attorneyID = Convert.ToInt32(id);
            // var record = new List<sub_users>();
            var record = (from d in ctx.PurchaserInfoTables
                          where d.id_ofPur == attorneyID
                          select new
                          {

                              id = d.id_ofPur,
                              pur_type = d.Pur_Type,
                              Pur_Gender = d.Pur_Gender,
                              Pur_Title = d.Pur_Title,
                              Pur_Marital = d.Pur_Marital,
                              Pur_First = d.Pur_First,
                              Pur_Last = d.Pur_Last,
                              Pur_ID_Num = d.Pur_ID_Num,
                              Pur_DOB = d.Pur_DOB,
                              Pur_Age = d.Pur_Age,
                              Pur_Passport = d.Pur_Passport,
                              Pur_Country_OI = d.Pur_Country_OI,
                              Pur_Nationality = d.Pur_Nationality,
                              Pur_Date_Expiry = d.Pur_Date_Expiry,
                              //Pur_Date_Expiry=d.Pur_Date_Expiry,
                              Pur_Cell = d.Pur_Cell,
                              Pur_Home = d.Pur_Home,
                              Pur_Work = d.Pur_Work,
                              Pur_Email = d.Pur_Email,
                              JuristicType = d.JuristicType,
                              DeemedName = d.DeemedName,
                              DeemedID = d.DeemedID,
                              DeemedTradName = d.DeemedTradName,
                              Res_Addresses = d.Res_Addresses,
                              Post_Sub = d.Post_Sub,
                              Post_Postal = d.Post_Postal,
                              Dom_Addresses = d.Dom_Addresses,
                              Dom_Sub = d.Dom_Sub,
                              AppNumber = d.AppNumber,
                              Property_info = d.Property_info,
                              rate_numEntered = d.rate_numEntered,
                              sub_AgentData = d.sub_AgentData,
                              App_Status = d.App_Status,
                              con_Com = d.con_Com,
                              firm_owner = d.firm_owner


                          }).ToList();


            return Content(JsonConvert.SerializeObject(record), "application/json");
        }
        /// <summary>
        /// Gets list of documents.
        /// </summary>
        /// <param name="appNumber"></param>
        /// <returns></returns>
        public async Task<ActionResult> AdministratorIRCAMDMSAPISearch(string appNumber)
        {
            if (string.IsNullOrEmpty(appNumber)) return null;
            IEnumerable<tb_Attachment> attachments = new List<tb_Attachment>();

            using (IRCAMEntities iRCAMEntities = new IRCAMEntities())
            {
                attachments = await iRCAMEntities.tb_Attachment.Where(a => a.IDNo == appNumber).ToListAsync();
            }
            return Json(attachments, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult FetchDocuments(string ApplicationNumber)
        {
            FetchDocsSearchRequest fetchDocsSearchRequest = new FetchDocsSearchRequest();
            SearchRequest searchRequest = new SearchRequest();
            searchRequest.FolderName = ApplicationNumber;
            fetchDocsSearchRequest.Search_Request = searchRequest;

            var SEARCHDOC = ConfigurationManager.AppSettings["searchDocURL"];
            string baseAddress = SEARCHDOC;
            var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));
            http.Accept = "application/json";
            http.ContentType = "application/json";
            http.Method = "POST";

            string parsedContent = Newtonsoft.Json.JsonConvert.SerializeObject(fetchDocsSearchRequest);
            ASCIIEncoding encoding = new ASCIIEncoding();
            Byte[] bytes = encoding.GetBytes(parsedContent);

            Stream newStream = http.GetRequestStream();
            newStream.Write(bytes, 0, bytes.Length);
            newStream.Close();

            var response = http.GetResponse();

            var stream = response.GetResponseStream();
            var sr = new StreamReader(stream);
            var content = sr.ReadToEnd();

            var jsData = JsonConvert.DeserializeObject<GetAllDocs>(content);
            string jsonData = JsonConvert.SerializeObject(content);

            JavaScriptSerializer jsJson = new JavaScriptSerializer() { MaxJsonLength = Int32.MaxValue };

            var json = jsJson.Serialize(content);

            var jsonResults = Json(json, JsonRequestBehavior.AllowGet);

            return Json(content, JsonRequestBehavior.AllowGet);
        }


        public JsonResult AddFile(HttpPostedFileBase file, string folderName, string UploaderName, string queryId)
        {
            try
            {
                if (file == null || file.ContentLength <= 0)
                    return Json(new { optStatus = "ERROR", message = "No file uploaded" }, JsonRequestBehavior.AllowGet);

                if (string.IsNullOrEmpty(queryId) || !int.TryParse(queryId, out int qId))
                    return Json(new { optStatus = "ERROR", message = "Invalid or missing queryId" }, JsonRequestBehavior.AllowGet);

                byte[] thePictureAsBytes;
                using (var reader = new BinaryReader(file.InputStream))
                {
                    thePictureAsBytes = reader.ReadBytes(file.ContentLength);
                }

                var base64File = Convert.ToBase64String(thePictureAsBytes);
                var fileName = file.FileName;

                var sharepointLink = UploadFileToSharePoint(base64File, fileName);

                using (var iRCAM = new IRCAMEntities())
                {
                    var attachment = new tb_Attachment
                    {
                        IDNo = folderName,
                        FileName = fileName,
                        SharepointLink = sharepointLink,
                        Description = UploaderName,
                        ApplicationID = folderName,
                        DateAdded = DateTime.Now,
                        IsActive = true,
                        IsDeleted = false,
                        queryId = qId
                    };

                    iRCAM.tb_Attachment.Add(attachment);
                    iRCAM.SaveChanges();

                    var uploadResult = new UploadResult
                    {
                        name = fileName,
                        link_url = sharepointLink,
                        createdBy = "WebAPI",
                        creation_Date = DateTime.Now,
                        attachmentId = attachment.AttachmentId.ToString(),
                    };

                    return Json(new AddFile
                    {
                        optStatus = "SUCCESS",
                        destinationURL = sharepointLink,
                        UpladDetails = new UpladDetails { UploadResult = uploadResult }
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Upload Error: " + ex);
                return Json(new
                {
                    optStatus = "ERROR",
                    message = "Upload failed: " + ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }




        //




        public JsonResult AddFile2(System.Web.Mvc.FormCollection form, HttpPostedFileBase file, string folderName, string UploaderName)
        {
            var httpRequest = HttpContext.Request.Files;
            if (httpRequest.Count > 0)
            {
                var filedata = HttpContext.Request.Files[0];
                var fileSize = filedata.ContentLength;
                var fileName = filedata.FileName;
                var guid = Guid.NewGuid();
                var thePictureAsBytes = new byte[filedata.ContentLength];

                using (var theReader = new BinaryReader(filedata.InputStream))
                {
                    thePictureAsBytes = theReader.ReadBytes(filedata.ContentLength);
                }

                var filecontent = Convert.ToBase64String(thePictureAsBytes);
                var newFileName = filedata.FileName;

                var uploadRequest = new UploadRequest
                {
                    FileContent = filecontent,
                    FileName = newFileName,
                    DestinationFolderName = folderName,
                    Description = UploaderName,
                    ReferenceNumber = UploaderName
                };

                var sharepointLink = UploadFileToSharePoint(filecontent, fileName);

                var iRCAM = new IRCAMEntities();
                var tb_Attachment = new tb_Attachment
                {
                    IDNo = folderName,
                    SharepointLink = sharepointLink,
                    FileName = fileName,
                    IsDeleted = false,
                    IsActive = true,
                    DateAdded = DateTime.Now,
                    Description = UploaderName,
                    ApplicationID = folderName
                };

                iRCAM.tb_Attachment.Add(tb_Attachment);
                iRCAM.SaveChanges();

                var attachmentId = tb_Attachment.AttachmentId;

                var uploadResult = new UploadResult
                {
                    name = newFileName,
                    link_url = sharepointLink,
                    createdBy = "WebAPI",
                    creation_Date = DateTime.Now,
                    object_ID = guid.ToString(),
                    reference_Number = guid.ToString(),
                    attachmentId = attachmentId.ToString(),
                    Category = tb_Attachment.Description
                };

                var upladDetails = new UpladDetails
                {
                    UploadResult = uploadResult
                };

                var addFile = new AddFile
                {
                    optStatus = "SUCCESS",
                    destinationURL = sharepointLink,
                    UpladDetails = upladDetails
                };

                try
                {
                    return Json(addFile, JsonRequestBehavior.AllowGet);
                }
                catch
                {
                    return Json("An error has occurred while processing your request. Please try again later.", JsonRequestBehavior.AllowGet);
                }
            }
            else
            {
                return Json("No file uploaded.", JsonRequestBehavior.AllowGet);
            }
        }





        //






        public JsonResult AddFile11(System.Web.Mvc.FormCollection form, HttpPostedFileBase file, string folderName, string UploaderName)
        {
            var httpRequest = HttpContext.Request.Files;
            if (httpRequest.Count > 0)
            {
                HttpPostedFileBase filedata = HttpContext.Request.Files[0];
                StringBuilder sb = new StringBuilder();
                int fileSize = filedata.ContentLength;
                string fileName = filedata.FileName;


                byte[] thePictureAsBytes = new byte[filedata.ContentLength];
                using (BinaryReader theReader = new BinaryReader(filedata.InputStream))
                {
                    thePictureAsBytes = theReader.ReadBytes(filedata.ContentLength);
                }
                SharePointDocument uploadResponse = DocumentManagementHelper.UploadFile(thePictureAsBytes, fileName, UploaderName);

                return Json(uploadResponse, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return null;
            }
        }

        #region
        public static string UploadFileToSharePoint(string fileContent, string FileName)
        {
            ClientContext clientContext = new ClientContext(ConfigurationManager.AppSettings["SHAREPOINT_SITE_URL"].ToString())
            {
                Credentials = new NetworkCredential(ConfigurationManager.AppSettings["SHAREPOINT_USERNAME"].ToString(),
               ConfigurationManager.AppSettings["SHAREPOINT_PASSWORD"].ToString(),
               ConfigurationManager.AppSettings["SHAREPOINT_DOMAIN"].ToString()),
                RequestTimeout = 480000
            };

            Random random = new Random();


            Web web = clientContext.Web;
            clientContext.Load(web, w => w.ServerRelativeUrl);
            clientContext.ExecuteQuery();
            string fileName = FileName;
            string libraryName = ConfigurationManager.AppSettings["SHAREPOINT_LIBRARY_NAME"].ToString();

            // Convert the Base64 string back to byte array
            byte[] fileContentBytes = Convert.FromBase64String(fileContent);

            string serverRelativeUrl = $"{web.ServerRelativeUrl}/{libraryName}/{fileName}";
            int chunkSize = 1048576;
            MemoryStream memoryStream = new MemoryStream(fileContentBytes);
            byte[] buffer = new byte[chunkSize];
            FileCreationInformation fileCreationInfo = new FileCreationInformation
            {
                //ContentStream = memoryStream,
                Url = serverRelativeUrl,
                Overwrite = true,
                Content = fileContentBytes,
            };

            List docsLibrary = web.Lists.GetByTitle(libraryName);
            clientContext.Load(docsLibrary.RootFolder);
            clientContext.ExecuteQuery();
            Microsoft.SharePoint.Client.File uploadedFile = docsLibrary.RootFolder.Files.Add(fileCreationInfo);
            clientContext.Load(uploadedFile);
            clientContext.ExecuteQuery();


            memoryStream.Dispose();

            return ConfigurationManager.AppSettings["SHAREPOINT_SITE"].ToString() + serverRelativeUrl;


        }
        #endregion


        public JsonResult prepaids(string pr, string appn)
        {
            IRCAMEntities ctx = new IRCAMEntities();

            dynamic json = null;

            PrepaidElectricityMeter prepaidElectricityMeter = new PrepaidElectricityMeter();
            prepaidElectricityMeter.APPLICATION_NO = appn;
            prepaidElectricityMeter.ELECTRICITY_PREPAID_METER = pr;

            ctx.PrepaidElectricityMeters.Add(prepaidElectricityMeter);
            ctx.SaveChanges();


            var jsonResults = json;
            // jsonResults.MaxJsonLength = int.MaxValue;
            return Json("Successful", JsonRequestBehavior.AllowGet);
        }
        //==============genericServRate==================//
        public ContentResult genericServRate(string callback, string q)
        {
            var baseURL = "http://10.10.7.101:29022";

            var descrpt = AESEncrytDecry.DecryptStringAES(q);

            var base64EncodedBytes = System.Convert.FromBase64String(descrpt);

            var fullURL = baseURL + System.Text.Encoding.UTF8.GetString(base64EncodedBytes);

            var Returnedjson = ""; var passingParam = "";

            var paramz = System.Text.Encoding.UTF8.GetString(base64EncodedBytes);

            if (paramz.Contains("?"))
            {
                passingParam = System.Text.Encoding.UTF8.GetString(base64EncodedBytes) + "&callback=" + callback;
            }
            else
            {
                passingParam = System.Text.Encoding.UTF8.GetString(base64EncodedBytes) + "?callback=" + callback;
            }

            var client = new RestClient(baseURL);
            var request = new RestRequest(passingParam, Method.GET);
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

        public struct ServiceCategory
        {
            public int Value
            {
                get;
                set;
            }
            public String Text
            {
                get;
                set;
            }
        }

        public class JSONNetResult : ActionResult
        {
            private readonly JObject _data;
            public JSONNetResult(JObject data)
            {
                _data = data;
            }

            public override void ExecuteResult(ControllerContext context)
            {
                var response = context.HttpContext.Response;
                response.ContentType = "application/json";
                response.Write(_data.ToString(Newtonsoft.Json.Formatting.None));
            }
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

        public class GetAllDocs
        {
            public List<SearchDetail> SearchDetails { get; set; }
        }

        public class ResolveQueriesRequest
        {
            public List<int> queryIds { get; set; }
            public string appNo { get; set; }
        }
        public class SearchRequest
        {
            public string FolderName { get; set; }
        }

        public class FetchDocsSearchRequest
        {
            public SearchRequest Search_Request { get; set; }
        }

        public class UploadRequest
        {
            public string FileName { get; set; }
            public string DestinationFolderName { get; set; }
            public string DocumentType { get; set; }
            public string DocumentSubType { get; set; }
            public string ReferenceNumber { get; set; }
            public string Description { get; set; }
            public string FileContent { get; set; }
        }

        public class UploadRequestRoot
        {
            public UploadRequest UploadRequest { get; set; }
        }

        public class UploadResult
        {
            public string attachmentid { get; set; }
            public string name { get; set; }
            public string link_url { get; set; }
            public string createdBy { get; set; }
            public DateTime creation_Date { get; set; }
            public string object_ID { get; set; }
            public string reference_Number { get; set; }
            public object Category { get; set; }
            public string attachmentId { get; set; }
        }

        public class UpladDetails
        {
            public UploadResult UploadResult { get; set; }
        }

        public class dynamicDataForBillModelReq
        {
            public string waterAccountNo { get; set; }
            public string waterMeterNo { get; set; }
            public string electricityAccountNo { get; set; }
            public string electricityMeterNo { get; set; }
            public string prePaidElectricity { get; set; }
            public string rateNum { get; set; }
            public string propertyKey { get; set; }
            //public int userCaptureId { get; set; }
            public int Pin { get; set; }
            //public string AppNum { get; set; }
            //public int firm_Owner { get; set; }
        }

        public class UploadResponse
        {
            public string optStatus { get; set; }
            public string destinationURL { get; set; }
            public UpladDetails UpladDetails { get; set; }
        }

        public class UploadResponseRoot
        {
            public UploadResponse Upload_Response { get; set; }
        }

        public class obj
        {
            public string Sender { get; set; }
            public string Reciever { get; set; }
            public string BadgeCountBO { get; set; }
            public string Message { get; set; }
            public string ApplicationNumber { get; set; }
            public string SenderEmailAddress { get; set; }
            public string RecieverEmailAddress { get; set; }
            public string Role { get; set; }
            public string BadgeCountATT { get; set; }
        }

        public class objs
        {
            public int subUser_id { get; set; }
            public string subFirst_name { get; set; }
            public string subLast_name { get; set; }
            public string subUser_role { get; set; }
            public string AppNumber { get; set; }
            public string App_Status { get; set; }
            public string transferType { get; set; }
            public string ratesNumber { get; set; }
            public int firm_Owner { get; set; }
            public string TimeCap { get; set; }
            public string DateCap { get; set; }
            public string StageSaved { get; set; }
            public string Action { get; set; }
            public string PayInSlip { get; set; }
        }

        public class Deptobj
        {
            public string Sender { get; set; }
            public string Reciever { get; set; }
            public string BadgeCountBO { get; set; }
            public string Message { get; set; }
            public string ApplicationNumber { get; set; }
            public string SenderEmailAddress { get; set; }
            public string RecieverEmailAddress { get; set; }
            public string Role { get; set; }
            public string DPID { get; set; }
            //public string DocType { get; set; }
        }

        public class Output
        {
            public int msg { get; set; }
            public string updateOrDelete { get; set; }
        }

        public class Outline
        {
            public Output output { get; set; }
        }

        public class SaveResponse
        {
            public Outline outline { get; set; }
        }

        public class GetBillData
        {
            public int billsId { get; set; }
            public string waterAccountNo { get; set; }
            public string waterMeterNo { get; set; }
            public string electricityAccountNo { get; set; }
            public string electricityMeterNo { get; set; }
            public string prePaidElectricity { get; set; }
            public string rateNum { get; set; }
            public string propertyKey { get; set; }
            public string userCaptureId { get; set; }
            public string Pin { get; set; }
            public string AppNum { get; set; }
            public string firm_Owner { get; set; }
        }
        public class GEtdynamicDataForCc
        {
            public int idCc { get; set; }
            public string ccMemberIDNo { get; set; }
            public string ccMemberName { get; set; }
            public string contact_no { get; set; }
            public string E_mail { get; set; }
            public string ccRegNum { get; set; }
            public string ccName { get; set; }
            public string ccNameTrading { get; set; }
            public string proxy { get; set; }
            public string rateNum { get; set; }
            public string propertyKey { get; set; }
        }
        public class GetdynamicDataForDirector
        {
            public int dirBusid { get; set; }
            public string directorsName { get; set; }
            public string directorsIdNo { get; set; }
            public string contact_no { get; set; }
            public string E_mail { get; set; }
            public string businessRegNo { get; set; }
            public string businessComName { get; set; }
            public string BusinessNameTradingAs { get; set; }
            public string Proxy { get; set; }
            public string rateNum { get; set; }
            public string propertyKey { get; set; }
        }

        public class GetdynamicDataForAssociation
        {
            public int idOfOther { get; set; }
            public string MemberIDNum { get; set; }
            public string memberName { get; set; }
            public string contactNum { get; set; }
            public string emailAddress { get; set; }
            public string Proxy { get; set; }
            public string Specify { get; set; }
            public string Name { get; set; }
            public string RegistrationNum { get; set; }
            public string rateNum { get; set; }
            public string propertyKey { get; set; }
        }

        public class GetdynamicDataForTrust
        {
            public int Trust_id { get; set; }
            public string truseetID { get; set; }
            public string trusteeName { get; set; }
            public string contact_no { get; set; }
            public string E_mail { get; set; }
            public string trustRegNum { get; set; }
            public string trustName { get; set; }
            public string trustTradeName { get; set; }
            public string Proxy { get; set; }
        }
    }
}