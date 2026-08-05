namespace FormBuilderApp.Models
{
    public class FormFieldValue
    {
        public int Id { get; set; }

        public int FormSubmissionId { get; set; }
        public FormSubmission? FormSubmission { get; set; }

        public int FormFieldId { get; set; }
        public FormField? FormField { get; set; }

        // Used for all text-based fields (Text, Email, Number, etc.)
        public string? Value { get; set; }

        // Used only when FieldType == FileUpload
        public UploadedFile? UploadedFile { get; set; }
    }
}
