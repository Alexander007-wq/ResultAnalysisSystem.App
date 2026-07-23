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
        modelBuilder.Entity<Student>().HasData(
    new Student
    {
        StudentId = 1,
        MatricNumber = "PUR001",
        FirstName = "Purity",
        LastName = "Okoro",
        Department = "Statistics",
        Level = "300",
        Email = "purity.okoro@example.com",
        IsActive = true,
        CreatedAt = new DateTime(2026, 1, 1)
    },
    new Student
    {
        StudentId = 2,
        MatricNumber = "PUR002",
        FirstName = "Ada",
        LastName = "Nwosu",
        Department = "Statistics",
        Level = "300",
        Email = "ada.nwosu@example.com",
        IsActive = true,
        CreatedAt = new DateTime(2026, 1, 1)
    },
    new Student
    {
        StudentId = 3,
        MatricNumber = "PUR003",
        FirstName = "Tolu",
        LastName = "Adeyemi",
        Department = "Statistics",
        Level = "300",
        Email = "tolu.adeyemi@example.com",
        IsActive = true,
        CreatedAt = new DateTime(2026, 1, 1)
    }
);

        modelBuilder.Entity<Course>().HasData(
            new Course
            {
                CourseId = 1,
                CourseCode = "STA301",
                CourseTitle = "Statistical Inference",
                CreditUnit = 3,
                Department = "Statistics",
                Level = "300",
                Semester = "First Semester",
                PassMark = 40,
                IsActive = true,
                CreatedAt = new DateTime(2026, 1, 1)
            },
            new Course
            {
                CourseId = 2,
                CourseCode = "STA302",
                CourseTitle = "Regression Analysis",
                CreditUnit = 3,
                Department = "Statistics",
                Level = "300",
                Semester = "First Semester",
                PassMark = 40,
                IsActive = true,
                CreatedAt = new DateTime(2026, 1, 1)
            },
            new Course
            {
                CourseId = 3,
                CourseCode = "STA303",
                CourseTitle = "Probability Theory",
                CreditUnit = 2,
                Department = "Statistics",
                Level = "300",
                Semester = "Second Semester",
                PassMark = 50,
                IsActive = true,
                CreatedAt = new DateTime(2026, 1, 1)
            }
        );
    }
}