using StudentProfileManagement.Data.Repositories;
using StudentProfileManagement.Models.Domain;
using StudentProfileManagement.Models.ViewModels;

namespace StudentProfileManagement.Services
{
    /// <summary>
    /// Implementation of student business logic service
    /// Handles data transformation, business rules, and coordinates repository operations
    /// </summary>
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _studentRepository;
        private readonly ISubjectRepository _subjectRepository;
        private readonly IImageService _imageService;
        private readonly ILogger<StudentService> _logger;
        private readonly IConfiguration _configuration;

        /// <summary>
        /// Constructor with dependency injection
        /// Multiple dependencies are injected to coordinate different operations
        /// </summary>
        public StudentService(
            IStudentRepository studentRepository,
            ISubjectRepository subjectRepository,
            IImageService imageService,
            ILogger<StudentService> logger,
            IConfiguration configuration)
        {
            _studentRepository = studentRepository;
            _subjectRepository = subjectRepository;
            _imageService = imageService;
            _logger = logger;
            _configuration = configuration;
        }

        /// <summary>
        /// Retrieves all students and maps them to ViewModels
        /// </summary>
        public async Task<IEnumerable<StudentViewModel>> GetAllStudentsAsync()
        {
            try
            {
                // Get students from repository (includes subjects via eager loading)
                var students = await _studentRepository.GetAllAsync();

                // Map domain entities to ViewModels
                // This transformation separates internal data structure from presentation
                return students.Select(MapToViewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all students");
                throw;
            }
        }

        /// <summary>
        /// Retrieves a specific student by ID
        /// </summary>
        public async Task<StudentViewModel?> GetStudentByIdAsync(int id)
        {
            try
            {
                var student = await _studentRepository.GetByIdAsync(id);
                
                // Return null if student not found (controller will handle 404)
                return student == null ? null : MapToViewModel(student);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving student {StudentId}", id);
                throw;
            }
        }

        /// <summary>
        /// Creates a new student with optional profile picture
        /// This method demonstrates transaction coordination and business logic
        /// </summary>
        public async Task<StudentViewModel> CreateStudentAsync(CreateStudentViewModel model, IFormFile? imageFile)
        {
            try
            {
                // Step 1: Handle image upload if provided
                string? imagePath = null;
                if (imageFile != null && imageFile.Length > 0)
                {
                    // Get folder path from configuration
                    var imageFolder = _configuration["FileStorage:StudentImagesPath"] ?? "wwwroot/images/students";
                    
                    // Save image and get the path
                    imagePath = await _imageService.SaveImageAsync(imageFile, imageFolder);
                }

                // Step 2: Create the Student entity from ViewModel
                var student = new Student
                {
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    DateOfBirth = model.DateOfBirth,
                    Address = model.Address,
                    ImagePath = imagePath
                    // CreatedDate is set automatically in DbContext.SaveChangesAsync
                };

                // Step 3: Create StudentSubject relationships
                // For each selected subject ID, create a join table entry
                foreach (var subjectId in model.SelectedSubjectIds)
                {
                    student.StudentSubjects.Add(new StudentSubject
                    {
                        SubjectId = subjectId,
                        EnrollmentDate = DateTime.UtcNow
                    });
                }

                // Step 4: Save to database
                // The repository handles the actual database operation
                var createdStudent = await _studentRepository.CreateAsync(student);

                _logger.LogInformation("Student created successfully: {StudentId}", createdStudent.StudentId);

                // Step 5: Return as ViewModel
                // We need to reload to get the full subject details
                return (await GetStudentByIdAsync(createdStudent.StudentId))!;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating student");
                
                // If there was an error and we saved an image, try to clean it up
                // This prevents orphaned files in the file system
                if (imageFile != null)
                {
                    // Cleanup logic would go here
                }
                
                throw;
            }
        }

        /// <summary>
        /// Updates an existing student
        /// Handles image replacement and subject updates
        /// </summary>
        public async Task<StudentViewModel> UpdateStudentAsync(int id, EditStudentViewModel model, IFormFile? imageFile)
        {
            try
            {
                // Step 1: Get existing student
                var student = await _studentRepository.GetByIdAsync(id);
                if (student == null)
                {
                    throw new InvalidOperationException($"Student with ID {id} not found");
                }

                // Step 2: Handle image update if new image provided
                string? newImagePath = student.ImagePath;
                if (imageFile != null && imageFile.Length > 0)
                {
                    var imageFolder = _configuration["FileStorage:StudentImagesPath"] ?? "wwwroot/images/students";
                    
                    // Save new image
                    newImagePath = await _imageService.SaveImageAsync(imageFile, imageFolder);
                    
                    // Delete old image if it exists
                    if (!string.IsNullOrEmpty(student.ImagePath))
                    {
                        await _imageService.DeleteImageAsync(student.ImagePath);
                    }
                }

                // Step 3: Update student properties
                student.FirstName = model.FirstName;
                student.LastName = model.LastName;
                student.DateOfBirth = model.DateOfBirth;
                student.Address = model.Address;
                student.ImagePath = newImagePath;
                // ModifiedDate is set automatically in DbContext.SaveChangesAsync

                // Step 4: Update subject relationships
                // Clear existing relationships
                student.StudentSubjects.Clear();
                
                // Add new relationships
                foreach (var subjectId in model.SelectedSubjectIds)
                {
                    student.StudentSubjects.Add(new StudentSubject
                    {
                        StudentId = student.StudentId,
                        SubjectId = subjectId,
                        EnrollmentDate = DateTime.UtcNow
                    });
                }

                // Step 5: Save changes
                await _studentRepository.UpdateAsync(student);

                _logger.LogInformation("Student updated successfully: {StudentId}", id);

                // Step 6: Return updated ViewModel
                return (await GetStudentByIdAsync(id))!;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating student {StudentId}", id);
                throw;
            }
        }

        /// <summary>
        /// Deletes a student and their profile picture
        /// </summary>
        public async Task<bool> DeleteStudentAsync(int id)
        {
            try
            {
                // Step 1: Get student to access image path
                var student = await _studentRepository.GetByIdAsync(id);
                if (student == null)
                {
                    return false;
                }

                // Step 2: Delete from database first
                // Cascade delete will remove StudentSubject relationships automatically
                var deleted = await _studentRepository.DeleteAsync(id);

                // Step 3: Delete image file if it exists
                if (deleted && !string.IsNullOrEmpty(student.ImagePath))
                {
                    await _imageService.DeleteImageAsync(student.ImagePath);
                }

                _logger.LogInformation("Student deleted successfully: {StudentId}", id);

                return deleted;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting student {StudentId}", id);
                throw;
            }
        }

        /// <summary>
        /// Maps a Student entity to StudentViewModel
        /// This is a private helper method for data transformation
        /// </summary>
        private StudentViewModel MapToViewModel(Student student)
        {
            return new StudentViewModel
            {
                StudentId = student.StudentId,
                FirstName = student.FirstName,
                LastName = student.LastName,
                DateOfBirth = student.DateOfBirth,
                Address = student.Address,
                ImagePath = student.ImagePath,
                // Map subjects from the join table
                Subjects = student.StudentSubjects.Select(ss => new SubjectViewModel
                {
                    SubjectId = ss.Subject.SubjectId,
                    SubjectName = ss.Subject.SubjectName,
                    SubjectCode = ss.Subject.SubjectCode
                }).ToList()
            };
        }
    }
}
