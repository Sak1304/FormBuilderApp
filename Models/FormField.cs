namespace FormBuilderApp.Models
{
    public class FormField
    {
        public int Id { get; set; }

        public int FormDefinitionId { get; set; }
        public FormDefinition? FormDefinition { get; set; }

        public string Label { get; set; } = string.Empty;

        public FormFieldType FieldType { get; set; }

        public bool IsRequired { get; set; }

        public int Order { get; set; }

        // Only used for Dropdown / Radio - stored as a single comma separated string
        public string? OptionsCsv { get; set; }

        // Convenience accessor used by the views, not mapped as a separate column
        public List<string> Options =>
            string.IsNullOrWhiteSpace(OptionsCsv)
                ? new List<string>()
                : OptionsCsv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
    }
}
