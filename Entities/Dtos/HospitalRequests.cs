using MedMapTr.Entities.Models;

namespace MedMapTr.Entities.Dtos;

public class HospitalCreateRequest
{
    public required string Name { get; set; }
    public double Lat { get; set; }
    public double Lon { get; set; }
    public HospitalType Type { get; set; }
    public int DistrictId { get; set; }
    public string? Phone { get; set; }
    public List<int> SubDepartmentIds { get; set; } = new();
}

public class HospitalUpdateRequest
{
    public required string Name { get; set; }
    public double Lat { get; set; }
    public double Lon { get; set; }
    public HospitalType Type { get; set; }
    public int DistrictId { get; set; }
    public string? Phone { get; set; }
    public List<int> SubDepartmentIds { get; set; } = new();
}

public class HospitalFilterQuery
{
    public int? CityId { get; set; }
    public int? DistrictId { get; set; }
    public int? SubDepartmentId { get; set; }
    public HospitalType? Type { get; set; }
    public double? MaxOccupancy { get; set; }
}
