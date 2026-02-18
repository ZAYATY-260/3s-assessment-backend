namespace WebApplication1.Entity
{
    public class Employees
    {
        public required int Id { get; set; }
        public required string FullName { get; set; }
        public required string Email { get; set; }
        public required string Phone { get; set; }
        public required string Department { get; set; } 
        public required DateTime HireDate { get; set; }
        public required decimal Salary { get; set; }
        public required bool IsActive { get; set; }
        public required bool IsDeleted { get; set; }

    }
}
