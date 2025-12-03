using StudentProfileManagement.Data.Repositories;
using StudentProfileManagement.Models.ViewModels;

namespace StudentProfileManagement.Services
{
    /// <summary>
    /// Implementation of subject service
    /// Provides subject data for dropdown lists and displays
    /// </summary>
    public class SubjectService : ISubjectService
    {
        private readonly ISubjectRepository _subjectRepository;
        private readonly ILogger<SubjectService> _logger;

        public SubjectService(ISubjectRepository subjectRepository, ILogger<SubjectService> logger)
        {
            _subjectRepository = subjectRepository;
            _logger = logger;
        }

        /// <summary>
        /// Retrieves all subjects as ViewModels
        /// This data is cached in production for better performance
        /// </summary>
        public async Task<IEnumerable<SubjectViewModel>> GetAllSubjectsAsync()
        {
            try
            {
                var subjects = await _subjectRepository.GetAllAsync();

                // Map to ViewModels
                return subjects.Select(s => new SubjectViewModel
                {
                    SubjectId = s.SubjectId,
                    SubjectName = s.SubjectName,
                    SubjectCode = s.SubjectCode
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving subjects");
                throw;
            }
        }
    }
}
