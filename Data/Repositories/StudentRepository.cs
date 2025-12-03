using Microsoft.EntityFrameworkCore;
using StudentProfileManagement.Models.Domain;

namespace StudentProfileManagement.Data.Repositories
{
    /// <summary>
    /// Concrete implementation of IStudentRepository
    /// This class handles all database operations for Student entities
    /// </summary>
    public class StudentRepository : IStudentRepository
    {
        // Private readonly field - injected via constructor (Dependency Injection)
        // readonly ensures it can only be set in the constructor
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// Constructor - receives DbContext through Dependency Injection
        /// DI Container (configured in Program.cs) automatically provides the context
        /// </summary>
        public StudentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Retrieves all students with their associated subjects
        /// </summary>
        public async Task<IEnumerable<Student>> GetAllAsync()
        {
            // Include() - Eager Loading: loads related data in the same query
            // This prevents the N+1 query problem (one query for students, N queries for subjects)
            // ThenInclude() - loads data related to the included entity (Subject from StudentSubject)
            // AsNoTracking() - improves performance for read-only queries
            //   - EF doesn't track changes to these entities
            //   - Reduces memory overhead
            //   - Use for queries where you won't modify the data
            // ToListAsync() - executes the query and returns results as a list
            //   - Async version prevents blocking the thread while waiting for database
            return await _context.Students
                .Include(s => s.StudentSubjects)      // Load the join table records
                .ThenInclude(ss => ss.Subject)        // Load the actual Subject entities
                .AsNoTracking()                        // Read-only optimization
                .ToListAsync();                        // Execute and materialize results
        }

        /// <summary>
        /// Retrieves a single student by ID with their subjects
        /// </summary>
        public async Task<Student?> GetByIdAsync(int id)
        {
            // FirstOrDefaultAsync - returns first match or null if not found
            // Alternative: SingleOrDefaultAsync (throws if multiple matches)
            // We use Include here too because we want the subjects for display
            return await _context.Students
                .Include(s => s.StudentSubjects)
                .ThenInclude(ss => ss.Subject)
                .FirstOrDefaultAsync(s => s.StudentId == id);
        }

        /// <summary>
        /// Creates a new student in the database
        /// </summary>
        public async Task<Student> CreateAsync(Student student)
        {
            // CreatedDate is set automatically in DbContext.SaveChangesAsync override
            // But we could set it here too if we wanted more control
            
            // Add() - marks the entity as Added in the change tracker
            // The entity is not actually inserted until SaveChangesAsync is called
            _context.Students.Add(student);
            
            // SaveChangesAsync() - commits all pending changes to the database
            // Returns the number of rows affected
            // This is when the actual INSERT SQL statement is executed
            await _context.SaveChangesAsync();
            
            // After SaveChanges, the StudentId property is populated with the generated ID
            return student;
        }

        /// <summary>
        /// Updates an existing student's information
        /// </summary>
        public async Task<Student> UpdateAsync(Student student)
        {
            // ModifiedDate is set automatically in DbContext.SaveChangesAsync override
            
            // Update() - marks all properties as modified in the change tracker
            // Alternative: Attach() + manual property marking for partial updates
            // EF will generate an UPDATE statement for all columns
            _context.Students.Update(student);
            
            await _context.SaveChangesAsync();
            
            return student;
        }

        /// <summary>
        /// Deletes a student from the database
        /// </summary>
        public async Task<bool> DeleteAsync(int id)
        {
            // FindAsync - efficient way to retrieve by primary key
            // Uses cached entity if already loaded, otherwise queries database
            var student = await _context.Students.FindAsync(id);
            
            // Guard clause - return false if student doesn't exist
            if (student == null)
                return false;
            
            // Remove() - marks the entity for deletion
            // Cascade delete (configured in DbContext) will also delete StudentSubject records
            _context.Students.Remove(student);
            
            await _context.SaveChangesAsync();
            
            return true;
        }

        /// <summary>
        /// Checks if a student exists without loading the full entity
        /// </summary>
        public async Task<bool> ExistsAsync(int id)
        {
            // AnyAsync - returns true/false without loading data
            // More efficient than GetByIdAsync when you only need to check existence
            // Translates to SQL: SELECT CASE WHEN EXISTS(...) THEN 1 ELSE 0 END
            return await _context.Students.AnyAsync(s => s.StudentId == id);
        }
    }
}
