using MedMapTr.Entities.Models;

namespace MedMapTr.Entities.Dtos;

public class HospitalDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public HospitalType Type { get; set; }
    public double Lat { get; set; }
    public double Lon { get; set; }
    public int DistrictId { get; set; }
    public string? Phone { get; set; }
    public List<int> SubDepartmentIds { get; set; } = new();
}
