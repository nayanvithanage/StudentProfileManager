namespace StudentProfileManagement.DTOs
{
    /// <summary>
    /// Data Transfer Object for Subject
    /// </summary>
    public class SubjectDto
    {
        public int SubjectId { get; set; }
        public string SubjectName { get; set; } = string.Empty;
        public string SubjectCode { get; set; } = string.Empty;
    }
}
