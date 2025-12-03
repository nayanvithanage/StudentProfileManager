using StudentProfileManagement.Models.ViewModels;

namespace StudentProfileManagement.Services
{
    /// <summary>
    /// Service interface for subject operations
    /// Simpler than StudentService as subjects are mostly read-only
    /// </summary>
    public interface ISubjectService
    {
        /// <summary>
        /// Retrieves all subjects for dropdown lists
        /// </summary>
        Task<IEnumerable<SubjectViewModel>> GetAllSubjectsAsync();
    }
}
