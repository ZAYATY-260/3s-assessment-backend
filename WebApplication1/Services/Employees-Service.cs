using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Config;
using WebApplication1.DTOs;
using WebApplication1.Entity;

namespace WebApplication1.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly DB _context;
        private readonly IMapper _mapper;
        private readonly ILogger<EmployeeService> _logger;

        public EmployeeService(DB context, IMapper mapper, ILogger<EmployeeService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<PaginatedResult<EmployeeDto>> GetAll(EmployeeSearchDto searchDto)
        {
            var query = _context.Employees
                .Where(e => !e.IsDeleted)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchDto.Search))
            {
                var searchTerm = searchDto.Search.ToLower();
                query = query.Where(e =>
                    e.FullName.ToLower().Contains(searchTerm) ||
                    e.Email.ToLower().Contains(searchTerm) ||
                    e.Phone.Contains(searchTerm)
                );
            }

            if (!string.IsNullOrWhiteSpace(searchDto.SortBy))
            {
                query = searchDto.SortBy.ToLower() switch
                {
                    "fullname" => searchDto.IsAscending
                        ? query.OrderBy(e => e.FullName)
                        : query.OrderByDescending(e => e.FullName),
                    
                    "salary" => searchDto.IsAscending
                    ? query.OrderBy(e => e.Salary)
                    : query.OrderByDescending(e => e.Salary),

                    "hiredate" => searchDto.IsAscending
                        ? query.OrderBy(e => e.HireDate)
                        : query.OrderByDescending(e => e.HireDate),

                    _ => query.OrderBy(e => e.Id)
                };
            }
            else
            {
                query = query.OrderBy(e => e.Id);
            }


            var totalCount = await query.CountAsync();

            var employees = await query
                .Skip((searchDto.Page - 1) * searchDto.PageSize)
                .Take(searchDto.PageSize)
                .ProjectTo<EmployeeDto>(_mapper.ConfigurationProvider)
                .ToListAsync();

            _logger.LogInformation(
                "Retrieved {Count} employees (Page {Page}/{TotalPages})",
                employees.Count,
                searchDto.Page,
                Math.Ceiling(totalCount / (double)searchDto.PageSize)
            );

            return new PaginatedResult<EmployeeDto>
            {
                Data = employees,
                TotalCount = totalCount,
                Page = searchDto.Page,
                PageSize = searchDto.PageSize
            };
        }


        public async Task<EmployeeDto> Create(CreateEmployeeDto dto)
        {
            var employee = _mapper.Map<Employees>(dto);

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Created employee with ID {Id}", employee.Id);

            return _mapper.Map<EmployeeDto>(employee);
        }

        public async Task<List<EmployeeDto>> DeleteHistory()
        {
            var deletedEmployees = await _context.Employees
                .Where(e => e.IsDeleted)
                .Select(e => new EmployeeDto
                {
                    Id = e.Id,
                    FullName = e.FullName,
                    Email = e.Email,
                    Department = e.Department,
                    HireDate = e.HireDate,
                    Phone = e.Phone,
                    Salary = e.Salary

                })
                .ToListAsync();

            if (!deletedEmployees.Any())
            {
                _logger.LogInformation("No deleted employees found");
            }

            return deletedEmployees;
        }


        public async Task<bool> Update_Status(int id, UpdateStatusDto dto)
        {
            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.Id == id && !e.IsDeleted);

            if (employee == null)
            {
                _logger.LogWarning("Employee with ID {Id} not found", id);
                return false;
            }

            employee.IsActive = dto.IsActive;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Updated IsActive={Status} for employee ID {Id}", dto.IsActive, id);

            return true;
        }


        public async Task<bool> Delete(int id)
        {
            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.Id == id && !e.IsDeleted);

            if (employee == null)
            {
                _logger.LogWarning("Employee with ID {Id} not found for deletion", id);
                return false;
            }

            employee.IsDeleted = true;
            await _context.SaveChangesAsync();

            _logger.LogInformation("Soft deleted employee with ID {Id}", id);
            return true;
        }
    }
}