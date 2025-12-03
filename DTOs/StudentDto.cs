namespace StudentProfileManagement.DTOs
{
    /// <summary>
    /// Data Transfer Object for Student
    /// Used for API responses to shape the data and avoid exposing domain models directly
    /// </summary>
    public class StudentDto
    {
        public int StudentId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public int Age { get; set; }
        public string Address { get; set; } = string.Empty;
        public string? ImagePath { get; set; }
        
        // Collection of associated subjects
        public List<SubjectDto> Subjects { get; set; } = new();
    }
}
