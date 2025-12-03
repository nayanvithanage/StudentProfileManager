using Microsoft.EntityFrameworkCore;
using StudentProfileManagement.Models.Domain;

namespace StudentProfileManagement.Data
{
    /// <summary>
    /// ApplicationDbContext is the bridge between your domain models and the database
    /// It inherits from DbContext which is the primary class for interacting with the database
    /// 
    /// Key Responsibilities:
    /// 1. Define DbSet properties for each entity (represents tables)
    /// 2. Configure entity relationships and constraints
    /// 3. Handle database migrations
    /// 4. Provide methods for querying and saving data
    /// </summary>
    public class ApplicationDbContext : DbContext
    {
        // Constructor - receives configuration options (like connection string) via Dependency Injection
        // This pattern allows the connection string to be configured in appsettings.json
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSet Properties - each represents a table in the database
        // DbSet<T> provides methods like Add, Remove, Find, etc.
        // These are the entry points for LINQ queries against the database
        
        /// <summary>
        /// Students table - stores all student records
        /// </summary>
        public DbSet<Student> Students { get; set; }

        /// <summary>
        /// Subjects table - stores all available subjects
        /// </summary>
        public DbSet<Subject> Subjects { get; set; }

        /// <summary>
        /// StudentSubjects table - join table for many-to-many relationship
        /// </summary>
        public DbSet<StudentSubject> StudentSubjects { get; set; }

        /// <summary>
        /// OnModelCreating is called when the model is being created
        /// This is where we configure:
        /// - Relationships between entities
        /// - Constraints (unique, required, etc.)
        /// - Default values
        /// - Seed data
        /// - Custom table/column names
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Call base implementation first (important for proper initialization)
            base.OnModelCreating(modelBuilder);

            // Configure the many-to-many relationship between Student and Subject
            // This is done through the StudentSubject join table

            // Step 1: Define composite primary key for StudentSubject
            // A composite key means both StudentId AND SubjectId together form the primary key
            // This ensures a student can only enroll in a subject once
            modelBuilder.Entity<StudentSubject>()
                .HasKey(ss => new { ss.StudentId, ss.SubjectId });

            // Step 2: Configure the relationship from StudentSubject to Student
            // "HasOne" - Each StudentSubject has one Student
            // "WithMany" - Each Student has many StudentSubjects
            // "HasForeignKey" - StudentId is the foreign key
            // "OnDelete(DeleteBehavior.Cascade)" - When a student is deleted, delete their enrollments
            modelBuilder.Entity<StudentSubject>()
                .HasOne(ss => ss.Student)
                .WithMany(s => s.StudentSubjects)
                .HasForeignKey(ss => ss.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            // Step 3: Configure the relationship from StudentSubject to Subject
            // Similar to above, but for the Subject side of the relationship
            modelBuilder.Entity<StudentSubject>()
                .HasOne(ss => ss.Subject)
                .WithMany(s => s.StudentSubjects)
                .HasForeignKey(ss => ss.SubjectId)
                .OnDelete(DeleteBehavior.Cascade);

            // Seed Data - pre-populate the database with initial subjects
            // This data will be inserted when migrations are applied
            // Useful for lookup tables that need default values
            modelBuilder.Entity<Subject>().HasData(
                new Subject
                {
                    SubjectId = 1,
                    SubjectName = "Mathematics",
                    SubjectCode = "MATH101",
                    Description = "Fundamental mathematics including algebra and calculus"
                },
                new Subject
                {
                    SubjectId = 2,
                    SubjectName = "English",
                    SubjectCode = "ENG101",
                    Description = "English language and literature"
                },
                new Subject
                {
                    SubjectId = 3,
                    SubjectName = "Science",
                    SubjectCode = "SCI101",
                    Description = "General science covering physics, chemistry, and biology"
                },
                new Subject
                {
                    SubjectId = 4,
                    SubjectName = "History",
                    SubjectCode = "HIST101",
                    Description = "World history and historical events"
                },
                new Subject
                {
                    SubjectId = 5,
                    SubjectName = "Computer Science",
                    SubjectCode = "CS101",
                    Description = "Introduction to programming and computer systems"
                }
            );

            // Additional configurations can be added here:
            // - Index creation for performance
            // - Column type specifications
            // - Default values
            // - Computed columns
            // Example: modelBuilder.Entity<Student>().HasIndex(s => s.FirstName);
        }

        /// <summary>
        /// Override SaveChangesAsync to automatically set audit fields
        /// This is called every time data is saved to the database
        /// It's a good place to implement cross-cutting concerns like auditing
        /// </summary>
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            // Get all entities that are being added or modified
            var entries = ChangeTracker.Entries()
                .Where(e => e.Entity is Student &&
                           (e.State == EntityState.Added || e.State == EntityState.Modified));

            foreach (var entry in entries)
            {
                var student = (Student)entry.Entity;

                // If adding a new student, set CreatedDate
                if (entry.State == EntityState.Added)
                {
                    student.CreatedDate = DateTime.UtcNow;
                }

                // If modifying an existing student, set ModifiedDate
                if (entry.State == EntityState.Modified)
                {
                    student.ModifiedDate = DateTime.UtcNow;
                }
            }

            // Call the base implementation to actually save the changes
            return base.SaveChangesAsync(cancellationToken);
        }
    }
}
