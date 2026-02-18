using WebApplication1.DTOs;

namespace WebApplication1.Services
{
    public interface IEmployeeService
    {
        Task<PaginatedResult<EmployeeDto>> GetAll(EmployeeSearchDto searchDto);
        Task<EmployeeDto> Create(CreateEmployeeDto dto);
        Task<List<EmployeeDto>> DeleteHistory();
        Task<bool> Update_Status(int id , UpdateStatusDto dto);
        Task<bool> Delete(int id);
    }
}