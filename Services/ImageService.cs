namespace StudentProfileManagement.Services
{
    /// <summary>
    /// Implementation of image file handling service
    /// Handles file upload validation, storage, and deletion
    /// </summary>
    public class ImageService : IImageService
    {
        // Allowed file extensions for security
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".gif" };
        
        // Maximum file size: 5MB
        private const long MaxFileSize = 5 * 1024 * 1024;

        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<ImageService> _logger;

        /// <summary>
        /// Constructor with dependency injection
        /// IWebHostEnvironment - provides info about the web hosting environment (paths, etc.)
        /// ILogger - for logging errors and information
        /// </summary>
        public ImageService(IWebHostEnvironment environment, ILogger<ImageService> logger)
        {
            _environment = environment;
            _logger = logger;
        }

        /// <summary>
        /// Validates an uploaded image file
        /// Checks file type and size for security
        /// </summary>
        public bool ValidateImage(IFormFile imageFile, out string errorMessage)
        {
            errorMessage = string.Empty;

            // Check if file exists and has content
            if (imageFile == null || imageFile.Length == 0)
            {
                errorMessage = "No file selected";
                return false;
            }

            // Check file size
            if (imageFile.Length > MaxFileSize)
            {
                errorMessage = $"File size exceeds the maximum limit of {MaxFileSize / (1024 * 1024)}MB";
                return false;
            }

            // Get file extension and convert to lowercase for comparison
            var extension = Path.GetExtension(imageFile.FileName).ToLowerInvariant();

            // Check if extension is in allowed list
            if (!AllowedExtensions.Contains(extension))
            {
                errorMessage = $"Invalid file type. Only {string.Join(", ", AllowedExtensions)} are allowed";
                return false;
            }

            // Additional security: check MIME type
            // This prevents files with fake extensions (e.g., virus.exe renamed to virus.jpg)
            var allowedMimeTypes = new[] { "image/jpeg", "image/png", "image/gif" };
            if (!allowedMimeTypes.Contains(imageFile.ContentType.ToLowerInvariant()))
            {
                errorMessage = "Invalid file content type";
                return false;
            }

            return true;
        }

        /// <summary>
        /// Saves an uploaded image to the file system
        /// </summary>
        public async Task<string> SaveImageAsync(IFormFile imageFile, string folder)
        {
            try
            {
                // Validate the image first
                if (!ValidateImage(imageFile, out string errorMessage))
                {
                    throw new InvalidOperationException(errorMessage);
                }

                // Get the wwwroot path (where static files are served from)
                var webRootPath = _environment.WebRootPath;

                // Combine with the folder path (e.g., "images/students")
                var uploadPath = Path.Combine(webRootPath, folder);

                // Create directory if it doesn't exist
                // This ensures the folder structure is created automatically
                if (!Directory.Exists(uploadPath))
                {
                    Directory.CreateDirectory(uploadPath);
                }

                // Generate unique filename to prevent conflicts
                // Format: {timestamp}_{guid}_{originalname}
                // This ensures no two files have the same name
                var timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
                var uniqueId = Guid.NewGuid().ToString("N").Substring(0, 8);
                var extension = Path.GetExtension(imageFile.FileName);
                var fileName = $"{timestamp}_{uniqueId}{extension}";

                // Full path where file will be saved
                var filePath = Path.Combine(uploadPath, fileName);

                // Save the file to disk
                // Using FileStream for efficient file writing
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    // CopyToAsync - asynchronously copies uploaded file to disk
                    // This doesn't block the thread while writing
                    await imageFile.CopyToAsync(fileStream);
                }

                // Return relative path (used in database and for serving the image)
                // Format: /images/students/filename.jpg
                var relativePath = $"/{folder.Replace("\\", "/")}/{fileName}";

                _logger.LogInformation("Image saved successfully: {FilePath}", relativePath);

                return relativePath;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving image file");
                throw;
            }
        }

        /// <summary>
        /// Deletes an image file from the file system
        /// </summary>
        public async Task<bool> DeleteImageAsync(string imagePath)
        {
            try
            {
                // Check if path is provided
                if (string.IsNullOrWhiteSpace(imagePath))
                {
                    return false;
                }

                // Convert relative path to physical path
                // Remove leading slash and combine with wwwroot
                var fileName = imagePath.TrimStart('/');
                var filePath = Path.Combine(_environment.WebRootPath, fileName);

                // Check if file exists before attempting deletion
                if (File.Exists(filePath))
                {
                    // Delete the file
                    // Using Task.Run because File.Delete is synchronous
                    await Task.Run(() => File.Delete(filePath));
                    
                    _logger.LogInformation("Image deleted successfully: {FilePath}", imagePath);
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting image file: {ImagePath}", imagePath);
                return false;
            }
        }
    }
}
