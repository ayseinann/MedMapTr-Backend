using MedMapTr.Entities.Dtos;
using MedMapTr.Entities.Models;
using MedMapTr.Services;
using Microsoft.AspNetCore.Mvc;

namespace MedMapTr.WebApi.Controllers;

[ApiController]
[Route("api/subdepartments")]
public class SubDepartmentController : ControllerBase
{
    private readonly ICatalogService _catalog;

    public SubDepartmentController(ICatalogService catalog)
    {
        _catalog = catalog;
    }

    [HttpGet]
    public ActionResult<IEnumerable<SubDepartment>> Get() => Ok(_catalog.GetSubDepartments());

    [HttpGet("~/api/departments/{mainDepartmentId:int}/subdepartments")]
    public ActionResult<IEnumerable<SubDepartment>> GetByDepartment(int mainDepartmentId) =>
        Ok(_catalog.GetSubDepartmentsByDepartment(mainDepartmentId));

    [HttpPost]
    public ActionResult<SubDepartment> Create([FromBody] SubDepartmentCreateRequest request)
    {
        var sub = _catalog.CreateSubDepartment(request);
        return CreatedAtAction(nameof(Get), new { id = sub.Id }, sub);
    }

    [HttpPut("{id:int}")]
    public ActionResult<SubDepartment> Update(int id, [FromBody] SubDepartmentUpdateRequest request)
    {
        var sub = _catalog.UpdateSubDepartment(id, request);
        return sub is null ? NotFound() : Ok(sub);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var deleted = _catalog.DeleteSubDepartment(id);
        return deleted ? NoContent() : NotFound();
    }
}
