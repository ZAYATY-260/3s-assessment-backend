using Microsoft.AspNetCore.Mvc;
using WebApplication1.DTOs;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;

        public EmployeesController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        [HttpGet]
        public async Task<ActionResult<PaginatedResult<EmployeeDto>>> GetAll([FromQuery] EmployeeSearchDto searchDto)
        {
            var result = await _employeeService.GetAll(searchDto);
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<EmployeeDto>> Create(CreateEmployeeDto dto)
        {
            var employee = await _employeeService.Create(dto);
            return CreatedAtAction(nameof(GetAll), new { id = employee.Id }, employee);
        }

        [HttpGet("history")]
        public async Task<ActionResult<List<EmployeeDto>>> DeleteHistory()
        {
            var result = await _employeeService.DeleteHistory();
            return Ok(result);
        }


        [HttpPut]
        [HttpPut("{id}/status")]
        public async Task<ActionResult> Update_status (int id , [FromBody] UpdateStatusDto dto)
        {
            var result = await _employeeService.Update_Status(id , dto);
            if (!result)
                return NotFound(new { message = "Employee not found" });

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var result = await _employeeService.Delete(id);
            if (!result)
                return NotFound(new { message = "Employee not found" });

            return NoContent();
        }
    }
}