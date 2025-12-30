namespace MedMapTr.Entities.Models;

public class Hospital : BaseEntity
{
    public required string Name { get; set; }
    public double Lat { get; set; }
    public double Lon { get; set; }
    public HospitalType Type { get; set; }
    public int DistrictId { get; set; }
    public string? Phone { get; set; }
}
