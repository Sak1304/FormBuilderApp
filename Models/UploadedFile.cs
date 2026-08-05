namespace FormBuilderApp.Models
{
    public class UploadedFile
    {
        public int Id { get; set; }

        // Links back to the answer row that owns this file
        public int FormFieldValueId { get; set; }
        public FormFieldValue? FormFieldValue { get; set; }

        // What the user called the file: "John_Resume.pdf"
        public string OriginalFileName { get; set; } = string.Empty;

        // Unique name we generate to avoid collisions: "a1b2c3_John_Resume.pdf"
        public string StoredFileName { get; set; } = string.Empty;

        // Relative path inside wwwroot: "uploads/2024/01/a1b2c3_John_Resume.pdf"
        public string FilePath { get; set; } = string.Empty;

        // MIME type: "application/pdf" or "image/jpeg" or "image/png"
        public string ContentType { get; set; } = string.Empty;

        // File size in bytes so we can show "512 KB" in results
        public long FileSizeBytes { get; set; }

        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
    }
}
