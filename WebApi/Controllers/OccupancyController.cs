using MedMapTr.Entities.Dtos;
using MedMapTr.Entities.Models;
using MedMapTr.Services;
using Microsoft.AspNetCore.Mvc;

namespace MedMapTr.WebApi.Controllers;

[ApiController]
[Route("api/occupancies")]
public class OccupancyController : ControllerBase
{
    private readonly IHospitalService _hospitalService;

    public OccupancyController(IHospitalService hospitalService)
    {
        _hospitalService = hospitalService;
    }

    [HttpGet]
    public ActionResult<IEnumerable<OccupancyRecord>> ListOccupancies()
    {
        return Ok(_hospitalService.GetOccupancies());
    }

    [HttpPut("{hospitalId:int}/{subDepartmentId:int}")]
    public ActionResult<OccupancyRecord> UpdateOccupancy(int hospitalId, int subDepartmentId, [FromBody] OccupancyUpdateRequest request)
    {
        var hospital = _hospitalService.GetHospital(hospitalId);
        if (hospital == null)
        {
            return NotFound($"Hospital {hospitalId} not found");
        }

        if (!_hospitalService.HospitalServesSubDepartment(hospitalId, subDepartmentId))
        {
            return BadRequest("Hospital does not serve requested sub department");
        }

        var rate = request.CalculateRate();
        if (rate is null)
        {
            return BadRequest("Provide totalBeds/occupiedBeds or an occupancyRate.");
        }

        var updated = _hospitalService.UpsertOccupancy(hospitalId, subDepartmentId, rate.Value);
        return Ok(updated);
    }
}
