namespace StudentProfileManagement.Services
{
    /// <summary>
    /// Service interface for image file operations
    /// 
    /// Services contain business logic and coordinate between controllers and repositories
    /// This service specifically handles file upload, validation, and storage
    /// </summary>
    public interface IImageService
    {
        /// <summary>
        /// Saves an uploaded image file to the file system
        /// </summary>
        /// <param name="imageFile">The uploaded file from the form</param>
        /// <param name="folder">The folder path where the image should be saved</param>
        /// <returns>The relative path to the saved image</returns>
        Task<string> SaveImageAsync(IFormFile imageFile, string folder);

        /// <summary>
        /// Deletes an image file from the file system
        /// </summary>
        /// <param name="imagePath">The path to the image file</param>
        /// <returns>True if deletion was successful</returns>
        Task<bool> DeleteImageAsync(string imagePath);

        /// <summary>
        /// Validates that an uploaded file is a valid image
        /// Checks file type and size
        /// </summary>
        /// <param name="imageFile">The file to validate</param>
        /// <returns>True if valid, false otherwise</returns>
        bool ValidateImage(IFormFile imageFile, out string errorMessage);
    }
}
