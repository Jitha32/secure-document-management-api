namespace SecureDocumentAPI.Models
{
    public class Document
    {
        public int Id { get; set; }

        public string FileName { get; set; }

        public string S3Key { get; set; }

        public int UploadedBy { get; set; }

        public DateTime UploadDate { get; set; } = DateTime.UtcNow;
    }
}