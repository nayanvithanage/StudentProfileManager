using StudentProfileManagement.Models.Domain;

namespace StudentProfileManagement.Data.Repositories
{
    /// <summary>
    /// Repository Interface for Student entity
    /// 
    /// The Repository Pattern provides an abstraction layer between the business logic and data access
    /// Benefits:
    /// 1. Separation of Concerns - business logic doesn't need to know about database details
    /// 2. Testability - easy to mock for unit testing
    /// 3. Maintainability - changes to data access don't affect business logic
    /// 4. Reusability - common data operations defined once
    /// 
    /// This interface defines the contract that any Student repository must implement
    /// </summary>
    public interface IStudentRepository
    {
        Task<IEnumerable<Student>> GetAllAsync();

        Task<Student?> GetByIdAsync(int id);

        Task<Student> CreateAsync(Student student);

        Task<Student> UpdateAsync(Student student);

        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}
