using Microsoft.AspNetCore.Mvc;
using StudentProfileManagement.Models.ViewModels;
using StudentProfileManagement.Services;

namespace StudentProfileManagement.Controllers
{
    /// <summary>
    /// StudentController handles all web UI requests for student management
    /// Inherits from Controller base class which provides MVC functionality
    /// 
    /// Responsibilities:
    /// 1. Receive HTTP requests
    /// 2. Validate input (ModelState)
    /// 3. Call appropriate Service methods
    /// 4. Return appropriate View or Redirect
    /// </summary>
    public class StudentController : Controller
    {
        private readonly IStudentService _studentService;
        private readonly ISubjectService _subjectService;
        private readonly ILogger<StudentController> _logger;

        /// <summary>
        /// Constructor with Dependency Injection
        /// Services are injected by the DI container
        /// </summary>
        public StudentController(
            IStudentService studentService,
            ISubjectService subjectService,
            ILogger<StudentController> logger)
        {
            _studentService = studentService;
            _subjectService = subjectService;
            _logger = logger;
        }

        /// <summary>
        /// GET: Student/Index
        /// Displays the list of all students
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            try
            {
                // Call service to get data
                var students = await _studentService.GetAllStudentsAsync();
                
                // Return View with data model
                return View(students);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading student list");
                // Redirect to a generic error page or show error message
                return RedirectToAction("Error", "Home");
            }
        }

        /// <summary>
        /// GET: Student/Details/5
        /// Displays details for a specific student
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var student = await _studentService.GetStudentByIdAsync(id);

                if (student == null)
                {
                    return NotFound(); // Returns 404 if student not found
                }

                return View(student);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading student details for ID {StudentId}", id);
                return RedirectToAction("Error", "Home");
            }
        }

        /// <summary>
        /// GET: Student/Create
        /// Displays the form to add a new student
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            // Populate ViewBag with subjects for the dropdown list
            // ViewBag is a dynamic property to pass data from Controller to View
            ViewBag.Subjects = await _subjectService.GetAllSubjectsAsync();
            
            return View(new CreateStudentViewModel());
        }

        /// <summary>
        /// POST: Student/Create
        /// Handles the submission of the Create form
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken] // Prevents Cross-Site Request Forgery (CSRF) attacks
        public async Task<IActionResult> Create(CreateStudentViewModel model, IFormFile? imageFile)
        {
            try
            {
                // Check if the model is valid based on Data Annotations
                if (ModelState.IsValid)
                {
                    await _studentService.CreateStudentAsync(model, imageFile);
                    
                    // TempData persists for a single redirect - good for success messages
                    TempData["SuccessMessage"] = "Student created successfully!";
                    
                    // Redirect to Index (Post-Redirect-Get pattern)
                    // Prevents duplicate form submission on refresh
                    return RedirectToAction(nameof(Index));
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating student");
                ModelState.AddModelError("", "An error occurred while saving the student. Please try again.");
            }

            // If we got here, something failed, redisplay form
            // Need to repopulate subjects dropdown
            ViewBag.Subjects = await _subjectService.GetAllSubjectsAsync();
            return View(model);
        }

        /// <summary>
        /// GET: Student/Edit/5
        /// Displays the form to edit an existing student
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var student = await _studentService.GetStudentByIdAsync(id);
                if (student == null)
                {
                    return NotFound();
                }

                // Map StudentViewModel to EditStudentViewModel
                // This pre-populates the form with existing data
                var editModel = new EditStudentViewModel
                {
                    StudentId = student.StudentId,
                    FirstName = student.FirstName,
                    LastName = student.LastName,
                    DateOfBirth = student.DateOfBirth,
                    Address = student.Address,
                    CurrentImagePath = student.ImagePath,
                    SelectedSubjectIds = student.Subjects.Select(s => s.SubjectId).ToList()
                };

                ViewBag.Subjects = await _subjectService.GetAllSubjectsAsync();
                return View(editModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading student for edit {StudentId}", id);
                return RedirectToAction("Error", "Home");
            }
        }

        /// <summary>
        /// POST: Student/Edit/5
        /// Handles the submission of the Edit form
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EditStudentViewModel model, IFormFile? imageFile)
        {
            if (id != model.StudentId)
            {
                return BadRequest();
            }

            try
            {
                if (ModelState.IsValid)
                {
                    await _studentService.UpdateStudentAsync(id, model, imageFile);
                    TempData["SuccessMessage"] = "Student updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating student {StudentId}", id);
                ModelState.AddModelError("", "An error occurred while updating the student.");
            }

            ViewBag.Subjects = await _subjectService.GetAllSubjectsAsync();
            return View(model);
        }

        /// <summary>
        /// GET: Student/Delete/5
        /// Displays the delete confirmation page
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var student = await _studentService.GetStudentByIdAsync(id);
                if (student == null)
                {
                    return NotFound();
                }

                return View(student);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading student for delete {StudentId}", id);
                return RedirectToAction("Error", "Home");
            }
        }

        /// <summary>
        /// POST: Student/Delete/5
        /// Handles the actual deletion
        /// ActionName("Delete") allows the method name to be DeleteConfirmed but route to be Delete
        /// </summary>
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _studentService.DeleteStudentAsync(id);
                TempData["SuccessMessage"] = "Student deleted successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting student {StudentId}", id);
                TempData["ErrorMessage"] = "Error deleting student.";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
