using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RCS_BackOffice.Helpers;
using RCS_BackOffice.Models.IRCAMDBModels;
using RCS_BackOffice.Mvc.Models;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;

namespace RCS_BackOffice.Controllers
{
    public class AttorneyServicesController : Controller
    {
        IRCAMEntities _ctx = new IRCAMEntities();
        // GET: AttorneyServices
        public ActionResult Index()
        {
            return View();
        }

        public ContentResult checkAttoneryFFCNumber(string callback, string q)
        {
            string encryptedText = AESEncrytDecry.DecryptStringAES(q);

            FfcCheck resp = new FfcCheck();

            FFCResp dFFCResp = new FFCResp();

            var descrpt = AESEncrytDecry.DecryptStringAES(q);

            var base64EncodedBytes = System.Convert.FromBase64String(descrpt);
            var ffc = "FFC" + System.Text.Encoding.UTF8.GetString(base64EncodedBytes) + "/";
            var reco = _ctx.lawDump1.FirstOrDefault(c => c.dump_FFCNo.Contains(ffc));
            if (reco != null)
            {
                resp.Status = "1";

            }
            else
            {
                resp.Status = "0";
            }

            dFFCResp.FfcCheck = resp;

            return Content(String.Format("{0}({1});",
             callback,
             new JavaScriptSerializer().Serialize(dFFCResp)),
             "application/javascript");
        }

        public ContentResult generic105Serv(string callback, string q)
        {
            var baseURL = "http://10.10.6.105";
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

        [HttpGet]
        public ActionResult deleteDocAttBODB(string objectID)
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

        public ContentResult RegisterCompany(string callback, string q)
        {
            var response = new RegCompanyResponse();

            var descrpt = AESEncrytDecry.DecryptStringAES(q);
            var base64EncodedBytes = System.Convert.FromBase64String(descrpt);
            var paramz = System.Text.Encoding.UTF8.GetString(base64EncodedBytes);

            var dict = HttpUtility.ParseQueryString(paramz);
            string json = JsonConvert.SerializeObject(dict.Cast<string>().ToDictionary(k => k, v => dict[v]));
            StarBuildParams respObj = JsonConvert.DeserializeObject<StarBuildParams>(json);
            string lwfirm = respObj.law_Firm_Name;

            try
            {
                attorney_tb attorney = new attorney_tb();
                attorney.law_Firm_Name = respObj.law_Firm_Name;
                attorney.contactPerson = respObj.contactPerson;
                attorney.cell_no = respObj.cell_no;
                attorney.work_no = respObj.work_no;
                attorney.email_no = respObj.email_no;
                attorney.Physical_address = respObj.Physical_address;
                attorney.Status = respObj.Status;
                _ctx.attorney_tb.Add(attorney);
                var insertedRec = _ctx.SaveChanges();

                if (insertedRec > 0)
                {
                    int id = attorney.id;
                    response.statusMsg = "Success";
                    response.code = id + "";
                }
                else
                {
                    response.statusMsg = "Failure";
                    //response.code = id + "";
                }
            }
            catch (DbEntityValidationException e)
            {
                foreach (var eve in e.EntityValidationErrors)
                {
                    Console.WriteLine("Entity of type \"{0}\" in state \"{1}\" has the following validation errors:",
                        eve.Entry.Entity.GetType().Name, eve.Entry.State);
                    foreach (var ve in eve.ValidationErrors)
                    {
                        Console.WriteLine("- Property: \"{0}\", Error: \"{1}\"",
                            ve.PropertyName, ve.ErrorMessage);
                    }
                }
                throw;
            }

            return Content(String.Format("{0}({1});",
            callback,
            new JavaScriptSerializer().Serialize(response)),
            "application/javascript");
        }

        

        [HttpPost]
        public ActionResult DeleteAttachment(int attachmentId)
        {
            IRCAMEntities iRCAM = new IRCAMEntities();
            var attachment = iRCAM.tb_Attachment.FirstOrDefault(a => a.AttachmentId == attachmentId);

            if (attachment != null)
            {
                attachment.IsDeleted = true;

                attachment.IsActive = false;
                try
                {
                    iRCAM.tb_Attachment.Remove(attachment);
                    iRCAM.SaveChanges();
                    return Json("Success"); // Return success response
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                    return Json("Error"); // Return error response
                }
            }
            else
            {
                Console.WriteLine("Attachment not found.");
                return Json("Error"); // Return error response
            }
        }

        public ActionResult DeleteAttachments(int attachmentId, string applicationId)
        {
            IRCAMEntities iRCAM = new IRCAMEntities();
            var attachment = iRCAM.tb_Attachment.FirstOrDefault(a => a.AttachmentId == attachmentId && a.ApplicationID == applicationId && a.IsDeleted == false);

            if (attachment != null)
            {
                attachment.IsDeleted = true;

                attachment.IsActive = false;
                try
                {
                    iRCAM.SaveChanges();
                    return Json("Success"); // Return success response
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                    return Json("Error"); // Return error response
                }
            }
            else
            {
                Console.WriteLine("Attachment not found.");
                return Json("Error"); // Return error response
            }
        }

        public async Task<ActionResult> RemoveDocs(string q, string comm)
        {
            IRCAMEntities iRCAMEntities = new IRCAMEntities();
            dynamic json = "";

            var descrpt = AESEncrytDecry.DecryptStringAES(q);
            var base64EncodedBytes = System.Convert.FromBase64String(descrpt);
            var paramz = System.Text.Encoding.UTF8.GetString(base64EncodedBytes);

            string[] words = System.Text.RegularExpressions.Regex.Split(paramz, "objectID=");

            string sharePointLibrary = ConfigurationManager.AppSettings["SHAREPOINT_LIBRARY_NAME"];


            var attachmentId = iRCAMEntities.tb_Attachment
            .Where(a => a.SharepointLink == paramz)
            .Select(a => a.AttachmentId)
            .FirstOrDefault();

            if (attachmentId == 0)
            {
                return Json("Attachment not found", JsonRequestBehavior.AllowGet);
            }
            //L.M.20240730 - Check Email Attachents. //CommunicationBODEPARTMENTs
            CommunicationBOATT reco = iRCAMEntities.CommunicationBOATTs.FirstOrDefault(x => x.Message.Contains(paramz));
            // CommunicationBOATT reco = iRCAMEntities.CommunicationBOATTs.FirstOrDefault(x => x.Message.Contains(paramz));
            if (reco != null)
            {
                iRCAMEntities.CommunicationBOATTs.Remove(reco);
                iRCAMEntities.SaveChanges();
            }
            DeleteAttachment(attachmentId);

            var result = await DocumentManagementHelper.DeleteDocument(paramz, sharePointLibrary);

            if (result)
            {
                json = 200;
            }
            else
            {
                json = "Error";
            }

            var jsonResults = json;

            return Json(jsonResults, JsonRequestBehavior.AllowGet);
        }

        public async Task<ActionResult> RemoveDocsNo2(string q, string comm)
        {
            IRCAMEntities iRCAMEntities = new IRCAMEntities();
            dynamic json = "";

            var descrpt = AESEncrytDecry.DecryptStringAES(q);
            var base64EncodedBytes = System.Convert.FromBase64String(descrpt);
            var paramz = System.Text.Encoding.UTF8.GetString(base64EncodedBytes);

            string[] words = System.Text.RegularExpressions.Regex.Split(paramz, "objectID=");

            string sharePointLibrary = ConfigurationManager.AppSettings["SHAREPOINT_LIBRARY_NAME"];


            var attachmentId = iRCAMEntities.tb_Attachment
            .Where(a => a.SharepointLink == paramz)
            .Select(a => a.AttachmentId)
            .FirstOrDefault();

            if (attachmentId == 0)
            {
                return Json("Attachment not found", JsonRequestBehavior.AllowGet);
            }
            //L.M.20240730 - Check Email Attachents. //CommunicationBODEPARTMENTs
            CommunicationBODEPARTMENT reco = iRCAMEntities.CommunicationBODEPARTMENTs.FirstOrDefault(x => x.Message.Contains(paramz));
            // CommunicationBOATT reco = iRCAMEntities.CommunicationBOATTs.FirstOrDefault(x => x.Message.Contains(paramz));
            if (reco != null)
            {
                iRCAMEntities.CommunicationBODEPARTMENTs.Remove(reco);
                iRCAMEntities.SaveChanges();
            }
            DeleteAttachment(attachmentId);

            var result = await DocumentManagementHelper.DeleteDocument(paramz, sharePointLibrary);

            if (result)
            {
                json = 200;
            }
            else
            {
                json = "Error";
            }

            var jsonResults = json;

            return Json(jsonResults, JsonRequestBehavior.AllowGet);
        }

        public ActionResult VolumeNoEmail(string q)
        {
            dynamic json = "";

            var descrpt = AESEncrytDecry.DecryptStringAES(q);
            var base64EncodedBytes = System.Convert.FromBase64String(descrpt);
            var paramz = System.Text.Encoding.UTF8.GetString(base64EncodedBytes);

            var client = new RestClient("http://10.10.9.40:4145/");
            var request = new RestRequest(paramz, Method.GET);
            request.RequestFormat = DataFormat.Json;

            var response = client.Execute(request);

            var status = response.StatusCode;

            HttpStatusCode statusCode = response.StatusCode;
            int numericStatusCode = (int)statusCode;

            if (numericStatusCode == 200)
            {
                var returnedJson = response.Content;

                //dynamic api = JObject.Parse(returnedJson);

                json = returnedJson;
            }
            else
            {
                string jsondata = @"{
                      Error: 'Something Went Wrong'
                    }";
                json = "Error";
            }

            var jsonResults = json;

            return Json(jsonResults, JsonRequestBehavior.AllowGet);
            //return jsonResults;
        }


        public ActionResult RCSWebAPIGeneric(string q)
        {
            dynamic json = "";

            var descrpt = AESEncrytDecry.DecryptStringAES(q);
            var base64EncodedBytes = System.Convert.FromBase64String(descrpt);
            var paramz = System.Text.Encoding.UTF8.GetString(base64EncodedBytes);

            var client = new RestClient("http://10.10.6.105:4145/");
            var request = new RestRequest(paramz, Method.POST);
            request.RequestFormat = DataFormat.Json;

            var response = client.Execute(request);

            var status = response.StatusCode;

            HttpStatusCode statusCode = response.StatusCode;
            int numericStatusCode = (int)statusCode;

            if (numericStatusCode == 200)
            {
                var returnedJson = response.Content;

                //dynamic api = JObject.Parse(returnedJson);

                json = returnedJson;
            }
            else
            {
                string jsondata = @"{
                      Error: 'Something Went Wrong'
                    }";
                json = "Error";
            }

            var jsonResults = json;

            return Json(jsonResults, JsonRequestBehavior.AllowGet);
            //return jsonResults;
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

        public class FfcCheck
        {
            public string Status { get; set; }
        }

        public class FFCResp
        {
            [JsonProperty("FfcCheck")]
            public FfcCheck FfcCheck { get; set; }
        }

        public class StarBuildParams
        {
            public string law_Firm_Name { get; set; }
            public string contactPerson { get; set; }
            public string cell_no { get; set; }
            public string work_no { get; set; }
            public string email_no { get; set; }
            public string Physical_address { get; set; }
            public string Status { get; set; }
        }

        public class RegCompanyResponse
        {
            public string statusMsg { get; set; }
            public string code { get; set; }
        }
    }
}