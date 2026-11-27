using RCS_BackOffice.Models.IRCAMDBModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RCS_BackOffice.Helpers
{
    public class ApplicationSetting
    {
        public string AppSettingId { get; set; }
        public string AppSettingName { get; set; }
        public string AppSettingKey { get; set; }
        public string AppSettingValue { get; set; }
        public string AppSettingDescription { get; set; }
        public ApplicationSetting() { }

        public ApplicationSetting(string key)
        {
            using (IRCAMEntities iRCAMEntities = new IRCAMEntities())
            {
                AppSetting appSetting = iRCAMEntities.AppSettings.FirstOrDefault(a => a.Key == key);
                AppSettingKey = appSetting?.Key;
                AppSettingValue = appSetting?.Value;
                AppSettingName = appSetting?.Name;
                AppSettingDescription = appSetting?.Description;
            }
        }
    }
}