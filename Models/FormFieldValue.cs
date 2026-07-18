namespace FormBuilderApp.Models
{
    public class FormFieldValue
    {
        public int Id { get; set; }

        public int FormSubmissionId { get; set; }
        public FormSubmission? FormSubmission { get; set; }

        public int FormFieldId { get; set; }
        public FormField? FormField { get; set; }

        public string? Value { get; set; }
    }
}
