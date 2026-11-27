using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using static RCS_BackOffice.Controllers.AttorneysController;

namespace RCS_BackOffice.Models
{
    public class AddFile
    {
        public string optStatus { get; set; }
        public string destinationURL { get; set; }
        public UpladDetails UpladDetails { get; set; }
    }

    //public class UpladDetails
    //{
    //    public UploadResult UploadResult { get; set; }
    //}

    public class UploadResult
    {
        public string name { get; set; }
        public string link_url { get; set; }
        public string createdBy { get; set; }
        public DateTime creation_Date { get; set; }
        public string object_ID { get; set; }
        public string reference_Number { get; set; }
    }

}