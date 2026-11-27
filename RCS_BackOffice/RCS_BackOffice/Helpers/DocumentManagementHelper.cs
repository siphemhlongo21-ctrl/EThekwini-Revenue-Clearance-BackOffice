using Newtonsoft.Json;
using RCS_BackOffice.Keys;
using RCS_BackOffice.Models;
using RCS_BackOffice.Models.IRCAMDBModels;
using RCS_BackOffice.ViewModels;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using WebGrease.Activities;

namespace RCS_BackOffice.Helpers
{
    public static class DocumentManagementHelper
    {
        public static string SharePointSite { get; set; }
        public static string SharePointLibrary { get; set; }
        public static string SharePointApiBaseUrl { get; set; }
        public static string UserName { get; set; }
        public static string Password { get; set; }

        /// <summary>
        /// Initialises app settings
        /// </summary>
        private static void Init()
        {
            try
            {
                using (IRCAMEntities ircamDbContext = new IRCAMEntities())
                {
                    SharePointSite = ircamDbContext.AppSettings.FirstOrDefault(a => a.Key == AppSettingKeys.SharePointSite)?.Value;
                    SharePointLibrary = ircamDbContext.AppSettings.FirstOrDefault(a => a.Key == AppSettingKeys.SharePointLibrary)?.Value;
                    SharePointApiBaseUrl = ircamDbContext.AppSettings.FirstOrDefault(a => a.Key == AppSettingKeys.DocumentManagementBaseUrl)?.Value;
                    UserName = ircamDbContext.AppSettings.FirstOrDefault(a => a.Key == AppSettingKeys.SharePointUsername)?.Value;
                    Password = ircamDbContext.AppSettings.FirstOrDefault(a => a.Key == AppSettingKeys.SharePointPassword)?.Value;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public static SharePointDocument UploadFile(byte[] oFile, string fileName, string referenceId)
        {
            Init();
            try
            {
                DocumentViewModel documentViewModel = new DocumentViewModel
                {
                    SharePointSite = SharePointSite,
                    SharePointLibrary = SharePointLibrary,
                    FileContent = oFile,
                    ReferenceId = referenceId,
                    FileName = fileName,
                    Application = "RCS",
                    UserName = UserName,
                    Password = Password
                };

                var client = new HttpClient();
                string documentViewModelJson = JsonConvert.SerializeObject(documentViewModel);
                StringContent content = new StringContent(documentViewModelJson, Encoding.UTF8, "application/json");

                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, $"{SharePointApiBaseUrl}/api/dms-engine/upload")
                {
                    Content = content
                };

                client.Timeout = new TimeSpan(0, 20, 0);

                HttpResponseMessage result = client.SendAsync(request).Result;
                result.EnsureSuccessStatusCode();

                StreamReader loResponseStream = new StreamReader(result.Content.ReadAsStreamAsync().Result, Encoding.UTF8);
                string response_from_server = loResponseStream.ReadToEnd();

                var response = JsonConvert.DeserializeObject<SharePointDocument>(response_from_server);
                response.FileName = fileName;
                return response;
            }
            catch (Exception ex)
            {
                //TODO: Log Error
                return new SharePointDocument { ErrorMessage = ex.Message };
            }
        }

        /// <summary>
        /// Downloads the file from SharePoint.
        /// </summary>
        /// <param name="address">The SharePoint Address</param>
        /// <returns></returns>
        public static async Task<SharePointDocument> DownloadFile(string address)
        {
            Init();
            try
            {
                HttpClient client = new HttpClient();
                //L.M.20240606 - Encoded Url to handle special charecters on the filename.
                address = HttpUtility.UrlEncode(address, Encoding.UTF8);
                string url = $"{SharePointApiBaseUrl}/api/dms-engine/download?sharePointAddress={address}";

                var request = new HttpRequestMessage(HttpMethod.Get, url);

                var result = await client.SendAsync(request);
                result.EnsureSuccessStatusCode();

                StreamReader loResponseStream = new StreamReader(result.Content.ReadAsStreamAsync().Result, Encoding.UTF8);
                string response_from_server = loResponseStream.ReadToEnd();

                var response = JsonConvert.DeserializeObject<SharePointDocument>(response_from_server);
                return response;
            }
            catch (Exception ex)
            {
                //TODO: Log Error
                return new SharePointDocument { ErrorMessage = ex.Message };
            }
        }

        public static async Task<bool> DeleteDocument(string address, string library)
        {
            Init();
            try
            {

                HttpClient client = new HttpClient();
                //L.M.20240606 - Encoded Url to handle special charecters on the filename.
                address = HttpUtility.UrlEncode(address, Encoding.UTF8);
                IRCAMEntities iRCAMEntities = new IRCAMEntities();

                string baseUrl = iRCAMEntities.AppSettings.FirstOrDefault(a => a.Key == AppSettingKeys.DocumentManagementBaseUrl)?.Value;
                SharePointLibrary = !string.IsNullOrEmpty(library) ? library : SharePointLibrary;
                string url = $"{baseUrl}/api/dms-engine/delete?sharePointAddress={address}&sharePointLibrary={SharePointLibrary}";

                var request = new HttpRequestMessage(HttpMethod.Delete, url);


                var result = await client.SendAsync(request);
                result.EnsureSuccessStatusCode();
                return true;
            }
            catch (Exception)
            {
                //TODO: Log error on the database.
                return false;
            }

        }
    }
}