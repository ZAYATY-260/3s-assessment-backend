using WebApplication1.Entity;

namespace WebApplication1.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly ILogger<DepartmentService> _logger;

        public DepartmentService(ILogger<DepartmentService> logger)
        {
            _logger = logger;
        }

        public string[] GetAll()
        {
            var allDepartments = Enum.GetValues<Departments>()
                                     .Select(d => d.ToString())
                                     .ToArray();
            return allDepartments;
        }

    }
}
