namespace FormBuilderApp.ViewModels
{
    public class FormBuilderViewModel
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public List<FormFieldViewModel> Fields { get; set; } = new();
    }
}
