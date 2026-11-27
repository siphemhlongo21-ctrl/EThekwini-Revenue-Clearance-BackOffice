using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RCS_BackOffice.Models
{
    public class ResetPassword
    {
        public string NewPassword { get; set; }
        public string GUID { get; set; }
        public string Confirm { get; set; }
    }
}