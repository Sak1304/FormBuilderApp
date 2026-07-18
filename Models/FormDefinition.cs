using System.ComponentModel.DataAnnotations;

namespace FormBuilderApp.Models
{
    public class FormDefinition
    {
        public int Id { get; set; }

        [Required, StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public List<FormField> Fields { get; set; } = new();
        public List<FormSubmission> Submissions { get; set; } = new();
    }
}
