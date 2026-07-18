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
            modelBuilder.Entity<FormDefinition>()
                .HasMany(f => f.Fields)
                .WithOne(x => x.FormDefinition)
                .HasForeignKey(x => x.FormDefinitionId);

            modelBuilder.Entity<FormDefinition>()
                .HasMany(f => f.Submissions)
                .WithOne(s => s.FormDefinition)
                .HasForeignKey(s => s.FormDefinitionId);

            modelBuilder.Entity<FormSubmission>()
                .HasMany(s => s.Values)
                .WithOne(v => v.FormSubmission)
                .HasForeignKey(v => v.FormSubmissionId);
        }
    }
}
