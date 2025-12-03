using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace StudentProfileManagement.Models.ViewModels
{
    /// <summary>
    /// ViewModel for creating a new student
    /// 
    /// Separate from StudentViewModel because:
    /// 1. No StudentId (it's auto-generated)
    /// 2. Different validation rules may apply
    /// 3. Includes file upload handling
    /// 4. May have different required fields
    /// </summary>
    public class CreateStudentViewModel
    {
        // Required attribute - ensures field is not empty
        // ErrorMessage - custom message shown when validation fails
        [Required(ErrorMessage = "First name is required")]
        [StringLength(50, ErrorMessage = "First name cannot exceed 50 characters")]
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last name is required")]
        [StringLength(50, ErrorMessage = "Last name cannot exceed 50 characters")]
        [Display(Name = "Last Name")]
        public string LastName { get; set; } = string.Empty;

        // DataType attribute helps render appropriate input control (date picker)
        [Required(ErrorMessage = "Date of birth is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        // Custom validation - ensure date is not in the future
        [DateNotInFuture(ErrorMessage = "Date of birth cannot be in the future")]
        public DateTime DateOfBirth { get; set; }

        [Required(ErrorMessage = "Address is required")]
        [StringLength(200, ErrorMessage = "Address cannot exceed 200 characters")]
        [DataType(DataType.MultilineText)]  // Renders as textarea
        public string Address { get; set; } = string.Empty;

        // SelectedSubjectIds - holds the IDs of subjects selected in the multi-select dropdown
        // Required - student must enroll in at least one subject
        [Required(ErrorMessage = "Please select at least one subject")]
        [MinLength(1, ErrorMessage = "Please select at least one subject")]
        [Display(Name = "Subjects")]
        public List<int> SelectedSubjectIds { get; set; } = new();

        // Note: Image file is handled separately in the controller
        // It's passed as IFormFile parameter, not part of the ViewModel
        // This is because file uploads require special handling
    }

    /// <summary>
    /// Custom validation attribute to ensure date is not in the future
    /// Demonstrates how to create custom validation logic
    /// </summary>
    public class DateNotInFutureAttribute : ValidationAttribute
    {
        // IsValid is called during model validation
        // value - the property value being validated
        // validationContext - provides context about the validation
        protected override ValidationResult IsValid(object? value, ValidationContext validationContext)
        {
            if (value is DateTime date)
            {
                // Check if date is in the future
                if (date > DateTime.Today)
                {
                    // Return error with custom message
                    return new ValidationResult(ErrorMessage ?? "Date cannot be in the future");
                }
            }

            // Validation passed
            return ValidationResult.Success!;
        }
    }
}
