using MedMapTr.Entities.Dtos;
using MedMapTr.Entities.Models;
using MedMapTr.Services;
using Microsoft.AspNetCore.Mvc;

namespace MedMapTr.WebApi.Controllers;

[ApiController]
[Route("api/cities")]
public class CityController : ControllerBase
{
    private readonly ICatalogService _catalog;

    public CityController(ICatalogService catalog)
    {
        _catalog = catalog;
    }

    [HttpGet]
    public ActionResult<IEnumerable<City>> Get() => Ok(_catalog.GetCities());

    [HttpPost]
    public ActionResult<City> Create([FromBody] CityCreateRequest request)
    {
        var city = _catalog.CreateCity(request);
        return CreatedAtAction(nameof(Get), new { id = city.Id }, city);
    }

    [HttpPut("{id:int}")]
    public ActionResult<City> Update(int id, [FromBody] CityUpdateRequest request)
    {
        var city = _catalog.UpdateCity(id, request);
        return city is null ? NotFound() : Ok(city);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var deleted = _catalog.DeleteCity(id);
        return deleted ? NoContent() : NotFound();
    }
}
