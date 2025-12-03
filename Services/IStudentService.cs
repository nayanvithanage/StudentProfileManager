using StudentProfileManagement.Models.ViewModels;

namespace StudentProfileManagement.Services
{
    /// <summary>
    /// Service interface for student business logic
    /// 
    /// This service sits between the controller and repository layers
    /// Responsibilities:
    /// 1. Business logic and validation
    /// 2. Data transformation (Entity ↔ ViewModel)
    /// 3. Coordinating multiple repositories
    /// 4. Transaction management
    /// </summary>
    public interface IStudentService
    {
        /// <summary>
        /// Retrieves all students as ViewModels
        /// </summary>
        Task<IEnumerable<StudentViewModel>> GetAllStudentsAsync();

        /// <summary>
        /// Retrieves a specific student by ID as ViewModel
        /// </summary>
        Task<StudentViewModel?> GetStudentByIdAsync(int id);

        /// <summary>
        /// Creates a new student from the create ViewModel
        /// </summary>
        /// <param name="model">The create ViewModel with student data</param>
        /// <param name="imageFile">Optional profile picture file</param>
        /// <returns>The created student as ViewModel</returns>
        Task<StudentViewModel> CreateStudentAsync(CreateStudentViewModel model, IFormFile? imageFile);

        /// <summary>
        /// Updates an existing student
        /// </summary>
        /// <param name="id">The student ID to update</param>
        /// <param name="model">The edit ViewModel with updated data</param>
        /// <param name="imageFile">Optional new profile picture</param>
        /// <returns>The updated student as ViewModel</returns>
        Task<StudentViewModel> UpdateStudentAsync(int id, EditStudentViewModel model, IFormFile? imageFile);

        /// <summary>
        /// Deletes a student
        /// </summary>
        /// <param name="id">The student ID to delete</param>
        /// <returns>True if deletion was successful</returns>
        Task<bool> DeleteStudentAsync(int id);
    }
}
