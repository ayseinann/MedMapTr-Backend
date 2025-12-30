namespace MedMapTr.Entities.Models;

public class District : BaseEntity
{
    public required string Name { get; set; }
    public int CityId { get; set; }
}
