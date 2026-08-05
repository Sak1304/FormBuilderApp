namespace FormBuilderApp.Models
{
    public class FormSubmission
    {
        public int Id { get; set; }

        public int FormDefinitionId { get; set; }
        public FormDefinition? FormDefinition { get; set; }

        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;

        public List<FormFieldValue> Values { get; set; } = new();
        
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
    }
}
