using MedMapTr.Entities.Dtos;
using MedMapTr.Entities.Models;
using MedMapTr.Services;
using Microsoft.AspNetCore.Mvc;

namespace MedMapTr.WebApi.Controllers;

[ApiController]
[Route("api/hospitals")]
public class HospitalController : ControllerBase
{
    private readonly IHospitalService _hospitalService;

    public HospitalController(IHospitalService hospitalService)
    {
        _hospitalService = hospitalService;
    }

    [HttpGet]
    public ActionResult<PagedResult<HospitalDto>> ListHospitals([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        return Ok(_hospitalService.GetHospitalsPaged(page, pageSize));
    }

    [HttpGet("filtered")]
    public ActionResult<IEnumerable<HospitalDto>> ListFiltered([FromQuery] HospitalFilterQuery query)
    {
        return Ok(_hospitalService.FilterHospitals(query));
    }

    [HttpGet("{id:int}")]
    public ActionResult<HospitalDto> GetHospital(int id)
    {
        var hospital = _hospitalService.GetHospital(id);
        return hospital == null ? NotFound() : Ok(hospital);
    }

    [HttpPost]
    public ActionResult<HospitalDto> CreateHospital([FromBody] HospitalCreateRequest request)
    {
        var created = _hospitalService.CreateHospital(request);
        return CreatedAtAction(nameof(GetHospital), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public ActionResult<HospitalDto> UpdateHospital(int id, [FromBody] HospitalUpdateRequest request)
    {
        var updated = _hospitalService.UpdateHospital(id, request);
        if (updated == null)
        {
            return NotFound();
        }

        return Ok(updated);
    }

    [HttpDelete("{id:int}")]
    public IActionResult DeleteHospital(int id)
    {
        var deleted = _hospitalService.DeleteHospital(id);
        return deleted ? NoContent() : NotFound();
    }

    [HttpGet("{id:int}/occupancy")]
    public ActionResult<IEnumerable<OccupancyRecord>> GetHospitalOccupancy(int id)
    {
        var hospital = _hospitalService.GetHospital(id);
        if (hospital == null)
        {
            return NotFound();
        }

        var occupancies = _hospitalService.GetOccupancies().Where(x => x.HospitalId == id).ToList();
        return Ok(occupancies);
    }
}
