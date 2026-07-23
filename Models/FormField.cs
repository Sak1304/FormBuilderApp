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

        public string? OptionsCsv { get; set; }

        public List<string> Options =>
            string.IsNullOrWhiteSpace(OptionsCsv)
                ? new List<string>()
                : OptionsCsv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
    }
}
