using System.ComponentModel.DataAnnotations;

namespace StudentProfileManagement.Models.ViewModels
{
    /// <summary>
    /// ViewModel for displaying student information
    /// 
    /// ViewModels serve as a bridge between the domain model and the view
    /// Benefits:
    /// 1. Separation - domain models stay clean, views get exactly what they need
    /// 2. Security - don't expose internal IDs or sensitive data
    /// 3. Formatting - can include computed properties for display
    /// 4. Flexibility - can combine data from multiple entities
    /// </summary>
    public class StudentViewModel
    {
        public int StudentId { get; set; }

        [Display(Name = "First Name")]
        public string FirstName { get; set; } = string.Empty;

        [Display(Name = "Last Name")]
        public string LastName { get; set; } = string.Empty;

        [Display(Name = "Date of Birth")]
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }

        public string Address { get; set; } = string.Empty;

        [Display(Name = "Profile Picture")]
        public string? ImagePath { get; set; }

        // Collection of subjects the student is enrolled in
        // This is populated from the StudentSubject join table
        public List<SubjectViewModel> Subjects { get; set; } = new();

        // Computed property - combines first and last name
        // Not stored in database, calculated on-the-fly
        public string FullName => $"{FirstName} {LastName}";

        // Computed property - calculates age from date of birth
        public int Age
        {
            get
            {
                var today = DateTime.Today;
                var age = today.Year - DateOfBirth.Year;
                // Adjust if birthday hasn't occurred this year
                if (DateOfBirth.Date > today.AddYears(-age)) age--;
                return age;
            }
        }
    }

    /// <summary>
    /// Simple ViewModel for Subject display
    /// Used within StudentViewModel to show enrolled subjects
    /// </summary>
    public class SubjectViewModel
    {
        public int SubjectId { get; set; }
        public string SubjectName { get; set; } = string.Empty;
        public string SubjectCode { get; set; } = string.Empty;
    }
}
