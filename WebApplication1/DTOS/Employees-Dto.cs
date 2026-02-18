namespace WebApplication1.DTOs
{
    public class EmployeeDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public DateTime HireDate { get; set; }
        public decimal Salary { get; set; }
        public bool IsActive { get; set; }
    }

    public class CreateEmployeeDto
    {
        public required string FullName { get; set; }
        public required string Email { get; set; }
        public required string Phone { get; set; }

        public string Department { get; set; } = string.Empty;
        public required DateTime HireDate { get; set; }
        public required decimal Salary { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class UpdateStatusDto
    {
        public bool IsActive { get; set; }
    }

    public class EmployeeSearchDto
    {
        public string? Search { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 5;

        public string? SortBy { get; set; }
        public bool IsAscending { get; set; } = true;
    }

    public class PaginatedResult<T>
    {
        public List<T> Data { get; set; } = new();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    }
}