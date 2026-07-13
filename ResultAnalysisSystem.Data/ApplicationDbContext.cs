using Microsoft.EntityFrameworkCore;
using ResultAnalysisSystem.Domain.Entities;

namespace ResultAnalysisSystem.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext()
    {
    }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Student> Students { get; set; }

    public DbSet<Course> Courses { get; set; }

    public DbSet<ResultRecord> ResultRecords { get; set; }

    public DbSet<UploadBatch> UploadBatches { get; set; }

    public DbSet<UploadError> UploadErrors { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(
                "Server=(localdb)\\MSSQLLocalDB;Database=ResultAnalysisSystemDb;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Student>()
            .HasIndex(x => x.MatricNumber)
            .IsUnique();

        modelBuilder.Entity<Course>()
            .HasIndex(x => x.CourseCode)
            .IsUnique();

        modelBuilder.Entity<ResultRecord>()
            .HasOne(x => x.Student)
            .WithMany(x => x.ResultRecords)
            .HasForeignKey(x => x.StudentId);

        modelBuilder.Entity<ResultRecord>()
            .HasOne(x => x.Course)
            .WithMany(x => x.ResultRecords)
            .HasForeignKey(x => x.CourseId);

        modelBuilder.Entity<ResultRecord>()
            .HasOne(x => x.UploadBatch)
            .WithMany(x => x.ResultRecords)
            .HasForeignKey(x => x.UploadBatchId);

        modelBuilder.Entity<UploadError>()
            .HasOne(x => x.UploadBatch)
            .WithMany(x => x.UploadErrors)
            .HasForeignKey(x => x.UploadBatchId);

        modelBuilder.Entity<ResultRecord>()
            .HasIndex(x => new
            {
                x.StudentId,
                x.CourseId,
                x.AcademicSession,
                x.Semester
            })
            .IsUnique();
    }
}