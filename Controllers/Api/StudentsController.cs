using Microsoft.AspNetCore.Mvc;
using StudentProfileManagement.DTOs;
using StudentProfileManagement.Services;

namespace StudentProfileManagement.Controllers.Api
{
    /// <summary>
    /// RESTful API Controller for Student Management
    /// Provides endpoints to retrieve student data in JSON format
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _studentService;
        private readonly ILogger<StudentsController> _logger;

        public StudentsController(IStudentService studentService, ILogger<StudentsController> logger)
        {
            _studentService = studentService;
            _logger = logger;
        }

        /// <summary>
        /// GET: api/students
        /// Retrieves all students with their associated subjects
        /// </summary>
        /// <returns>List of students</returns>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<StudentDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<StudentDto>>> GetStudents()
        {
            try
            {
                var students = await _studentService.GetAllStudentsAsync();

                // Map ViewModel to DTO
                // In a real app, use AutoMapper
                var studentDtos = students.Select(s => new StudentDto
                {
                    StudentId = s.StudentId,
                    FirstName = s.FirstName,
                    LastName = s.LastName,
                    FullName = s.FullName,
                    DateOfBirth = s.DateOfBirth,
                    Age = s.Age,
                    Address = s.Address,
                    ImagePath = s.ImagePath,
                    Subjects = s.Subjects.Select(sub => new SubjectDto
                    {
                        SubjectId = sub.SubjectId,
                        SubjectName = sub.SubjectName,
                        SubjectCode = sub.SubjectCode
                    }).ToList()
                });

                return Ok(studentDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving students via API");
                return StatusCode(StatusCodes.Status500InternalServerError, "Error retrieving data from the database");
            }
        }

        /// <summary>
        /// GET: api/students/5
        /// Retrieves a specific student by ID
        /// </summary>
        /// <param name="id">Student ID</param>
        /// <returns>Student details</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(StudentDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<StudentDto>> GetStudent(int id)
        {
            try
            {
                var student = await _studentService.GetStudentByIdAsync(id);

                if (student == null)
                {
                    return NotFound($"Student with ID {id} not found");
                }

                // Map ViewModel to DTO
                var studentDto = new StudentDto
                {
                    StudentId = student.StudentId,
                    FirstName = student.FirstName,
                    LastName = student.LastName,
                    FullName = student.FullName,
                    DateOfBirth = student.DateOfBirth,
                    Age = student.Age,
                    Address = student.Address,
                    ImagePath = student.ImagePath,
                    Subjects = student.Subjects.Select(sub => new SubjectDto
                    {
                        SubjectId = sub.SubjectId,
                        SubjectName = sub.SubjectName,
                        SubjectCode = sub.SubjectCode
                    }).ToList()
                };

                return Ok(studentDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving student {StudentId} via API", id);
                return StatusCode(StatusCodes.Status500InternalServerError, "Error retrieving data from the database");
            }
        }
    }
}
