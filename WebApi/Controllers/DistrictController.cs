using MedMapTr.Entities.Dtos;
using MedMapTr.Entities.Models;
using MedMapTr.Services;
using Microsoft.AspNetCore.Mvc;

namespace MedMapTr.WebApi.Controllers;

[ApiController]
[Route("api/districts")]
public class DistrictController : ControllerBase
{
    private readonly ICatalogService _catalog;

    public DistrictController(ICatalogService catalog)
    {
        _catalog = catalog;
    }

    [HttpGet]
    public ActionResult<IEnumerable<District>> Get() => Ok(_catalog.GetDistricts());

    [HttpGet("by-city/{cityId:int}")]
    public ActionResult<IEnumerable<District>> GetByCity(int cityId) =>
        Ok(_catalog.GetDistrictsByCity(cityId));

    [HttpPost]
    public ActionResult<District> Create([FromBody] DistrictCreateRequest request)
    {
        var district = _catalog.CreateDistrict(request);
        return CreatedAtAction(nameof(Get), new { id = district.Id }, district);
    }

    [HttpPut("{id:int}")]
    public ActionResult<District> Update(int id, [FromBody] DistrictUpdateRequest request)
    {
        var district = _catalog.UpdateDistrict(id, request);
        return district is null ? NotFound() : Ok(district);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var deleted = _catalog.DeleteDistrict(id);
        return deleted ? NoContent() : NotFound();
    }
}
