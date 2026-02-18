using Microsoft.AspNetCore.Mvc;
using WebApplication1.Entity;
using WebApplication1.Services;

[ApiController]
[Route("api/[controller]")]
public class DepartmentsController : ControllerBase
{
    private readonly IDepartmentService _departmentService;

    public DepartmentsController(IDepartmentService departmentService)
    {
        _departmentService = departmentService;
    }

    [HttpGet]
    public ActionResult<string[]> GetAll()
    {
        var result = _departmentService.GetAll();
        return Ok(result);
    }
}
