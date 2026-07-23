using FormBuilderApp.Models;
using Microsoft.EntityFrameworkCore;

namespace FormBuilderApp.Data
{
    public class FormBuilderContext : DbContext
    {
        public FormBuilderContext(DbContextOptions<FormBuilderContext> options) : base(options) { }

        public DbSet<FormDefinition> FormDefinitions => Set<FormDefinition>();
        public DbSet<FormField> FormFields => Set<FormField>();
        public DbSet<FormSubmission> FormSubmissions => Set<FormSubmission>();
        public DbSet<FormFieldValue> FormFieldValues => Set<FormFieldValue>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure FormDefinition -> Fields relationship
            modelBuilder.Entity<FormDefinition>()
                .HasMany(f => f.Fields)
                .WithOne(x => x.FormDefinition)
                .HasForeignKey(x => x.FormDefinitionId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure FormDefinition -> Submissions relationship
            modelBuilder.Entity<FormDefinition>()
                .HasMany(f => f.Submissions)
                .WithOne(s => s.FormDefinition)
                .HasForeignKey(s => s.FormDefinitionId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure FormSubmission -> Values relationship
            // Use NoAction to prevent multiple cascade paths
            modelBuilder.Entity<FormSubmission>()
                .HasMany(s => s.Values)
                .WithOne(v => v.FormSubmission)
                .HasForeignKey(v => v.FormSubmissionId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure FormField -> FormFieldValues relationship
            // Use NoAction to prevent multiple cascade paths
            modelBuilder.Entity<FormField>()
                .HasMany<FormFieldValue>()
                .WithOne(v => v.FormField)
                .HasForeignKey(v => v.FormFieldId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
