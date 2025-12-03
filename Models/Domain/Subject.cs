using System.ComponentModel.DataAnnotations;

namespace StudentProfileManagement.Models.Domain
{
    /// <summary>
    /// Represents an academic subject in the system
    /// Subjects are pre-defined and students can enroll in multiple subjects
    /// </summary>
    public class Subject
    {
        // Primary Key - Auto-generated
        public int SubjectId { get; set; }

        // Subject name (e.g., "Mathematics", "English")
        [Required]
        [StringLength(100)]
        public string SubjectName { get; set; } = string.Empty;

        // Unique code for the subject (e.g., "MATH101", "ENG101")
        // This can be used for reporting and identification
        [Required]
        [StringLength(20)]
        public string SubjectCode { get; set; } = string.Empty;

        // Optional description providing more details about the subject
        [StringLength(500)]
        public string? Description { get; set; }

        // Navigation Property - represents the many-to-many relationship with students
        // One subject can have many students enrolled
        public virtual ICollection<StudentSubject> StudentSubjects { get; set; } = new List<StudentSubject>();
    }
}
