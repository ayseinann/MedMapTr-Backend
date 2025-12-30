using MedMapTr.Entities.Dtos;
using MedMapTr.Entities.Models;
using MedMapTr.Services;
using Microsoft.AspNetCore.Mvc;

namespace MedMapTr.WebApi.Controllers;

[ApiController]
[Route("api/departments")]
public class DepartmentController : ControllerBase
{
    private readonly ICatalogService _catalog;

    public DepartmentController(ICatalogService catalog)
    {
        _catalog = catalog;
    }

    [HttpGet]
    public ActionResult<IEnumerable<Department>> Get() => Ok(_catalog.GetDepartments());

    [HttpPost]
    public ActionResult<Department> Create([FromBody] DepartmentCreateRequest request)
    {
        var department = _catalog.CreateDepartment(request);
        return CreatedAtAction(nameof(Get), new { id = department.Id }, department);
    }

    [HttpPut("{id:int}")]
    public ActionResult<Department> Update(int id, [FromBody] DepartmentUpdateRequest request)
    {
        var department = _catalog.UpdateDepartment(id, request);
        return department is null ? NotFound() : Ok(department);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var deleted = _catalog.DeleteDepartment(id);
        return deleted ? NoContent() : NotFound();
    }
}
