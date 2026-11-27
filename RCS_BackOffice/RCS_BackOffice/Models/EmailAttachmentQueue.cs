namespace RCS_BackOffice.Models
{
    internal class EmailAttachmentQueue
    {
        public int ApplicationId { get; set; }
        public byte[] Attachment { get; set; }
        public string ContentType { get; set; }
        public int EmailQueueId { get; set; }
        public string Filename { get; set; }
    }
}