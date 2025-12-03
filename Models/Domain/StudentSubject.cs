namespace StudentProfileManagement.Models.Domain
{
    /// <summary>
    /// Join table entity for the many-to-many relationship between Students and Subjects
    /// This is required because:
    /// - One student can enroll in multiple subjects
    /// - One subject can have multiple students enrolled
    /// This pattern is called a "junction table" or "associative entity"
    /// </summary>
    public class StudentSubject
    {
        // Composite Primary Key Part 1 - Foreign Key to Student
        // Together with SubjectId, this forms a composite primary key
        // This ensures a student can only be enrolled in a subject once
        public int StudentId { get; set; }

        // Composite Primary Key Part 2 - Foreign Key to Subject
        public int SubjectId { get; set; }

        // Additional property - tracks when the student enrolled in this subject
        // This demonstrates that join tables can have their own properties
        public DateTime EnrollmentDate { get; set; }

        // Navigation Properties - allow EF to navigate the relationships
        // These enable us to access related Student and Subject objects
        
        // Reference to the Student entity
        public virtual Student Student { get; set; } = null!;

        // Reference to the Subject entity
        public virtual Subject Subject { get; set; } = null!;

        // Note: The null! syntax tells the compiler "trust me, this will be set by EF"
        // It's a way to satisfy nullable reference types while working with EF navigation properties
    }
}
