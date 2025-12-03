using System.ComponentModel.DataAnnotations;

namespace StudentProfileManagement.Models.ViewModels
{
    /// <summary>
    /// ViewModel for editing an existing student
    /// Similar to CreateStudentViewModel but includes StudentId
    /// </summary>
    public class EditStudentViewModel
    {
        // StudentId is included because we need to know which student to update
        // HiddenInput attribute (if added) would render this as a hidden field
        public int StudentId { get; set; }

        [Required(ErrorMessage = "First name is required")]
        [StringLength(50, ErrorMessage = "First name cannot exceed 50 characters")]
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last name is required")]
        [StringLength(50, ErrorMessage = "Last name cannot exceed 50 characters")]
        [Display(Name = "Last Name")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Date of birth is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        [DateNotInFuture(ErrorMessage = "Date of birth cannot be in the future")]
        public DateTime DateOfBirth { get; set; }

        [Required(ErrorMessage = "Address is required")]
        [StringLength(200, ErrorMessage = "Address cannot exceed 200 characters")]
        [DataType(DataType.MultilineText)]
        public string Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select at least one subject")]
        [MinLength(1, ErrorMessage = "Please select at least one subject")]
        [Display(Name = "Subjects")]
        public List<int> SelectedSubjectIds { get; set; } = new();

        // CurrentImagePath - stores the existing image path
        // Used to display current image and for deletion if a new image is uploaded
        public string? CurrentImagePath { get; set; }

        // Note: New image file (if uploaded) is handled as IFormFile in controller
    }
}
