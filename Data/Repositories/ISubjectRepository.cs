using StudentProfileManagement.Models.Domain;

namespace StudentProfileManagement.Data.Repositories
{
    /// <summary>
    /// Repository Interface for Subject entity
    /// Simpler than Student repository as subjects are mostly read-only
    /// </summary>
    public interface ISubjectRepository
    {
        /// <summary>
        /// Retrieves all subjects
        /// Used to populate dropdown lists for student enrollment
        /// </summary>
        Task<IEnumerable<Subject>> GetAllAsync();

        /// <summary>
        /// Retrieves a specific subject by ID
        /// </summary>
        Task<Subject?> GetByIdAsync(int id);
    }
}
