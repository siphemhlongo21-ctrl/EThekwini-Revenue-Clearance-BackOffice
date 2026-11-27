using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RCS_BackOffice.Models
{
    public class InboxViewModel
    {
        public int Id { get; set; }
        public string ApplicationNumber { get; set; }
        public string Sender { get; set; }
        public string Message { get; set; }
        public DateTime? TimeStamp { get; set; }

        public string ReadStatus { get; set; }
    }
}