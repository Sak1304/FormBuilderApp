using FormBuilderApp.Models;

namespace FormBuilderApp.ViewModels
{
    public class FormFieldViewModel
    {
        public string Label { get; set; } = string.Empty;
        public FormFieldType FieldType { get; set; }
        public bool IsRequired { get; set; }
        public string? OptionsCsv { get; set; }
    }
}
