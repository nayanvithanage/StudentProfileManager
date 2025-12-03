using Microsoft.EntityFrameworkCore;
using StudentProfileManagement.Models.Domain;

namespace StudentProfileManagement.Data.Repositories
{
    /// <summary>
    /// Implementation of Subject repository
    /// Subjects are pre-seeded and rarely change, making them ideal for caching
    /// </summary>
    public class SubjectRepository : ISubjectRepository
    {
        private readonly ApplicationDbContext _context;

        public SubjectRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Retrieves all subjects
        /// AsNoTracking is used since subjects are read-only in this application
        /// </summary>
        public async Task<IEnumerable<Subject>> GetAllAsync()
        {
            // OrderBy - sorts subjects alphabetically by name
            // This ensures consistent ordering in dropdown lists
            return await _context.Subjects
                .AsNoTracking()
                .OrderBy(s => s.SubjectName)
                .ToListAsync();
        }

        /// <summary>
        /// Retrieves a specific subject by ID
        /// </summary>
        public async Task<Subject?> GetByIdAsync(int id)
        {
            return await _context.Subjects
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.SubjectId == id);
        }
    }
}
