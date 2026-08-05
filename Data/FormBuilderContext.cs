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
        public DbSet<UploadedFile> UploadedFiles => Set<UploadedFile>();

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

            // Configure FormFieldValue -> UploadedFile (one-to-one)
            // When a FormFieldValue is deleted, delete its file record too
            modelBuilder.Entity<FormFieldValue>()
                .HasOne(v => v.UploadedFile)
                .WithOne(f => f.FormFieldValue)
                .HasForeignKey<UploadedFile>(f => f.FormFieldValueId)
                .OnDelete(DeleteBehavior.Cascade);

            // Geo coordinates precision for SQL Server
            modelBuilder.Entity<FormSubmission>()
                .Property(s => s.Latitude)
                .HasPrecision(9, 6);

            modelBuilder.Entity<FormSubmission>()
                .Property(s => s.Longitude)
                .HasPrecision(9, 6);
        }
    }
}
