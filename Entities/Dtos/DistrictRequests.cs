namespace MedMapTr.Entities.Dtos;

public class DistrictCreateRequest
{
    public required string Name { get; set; }
    public int CityId { get; set; }
}

public class DistrictUpdateRequest
{
    public required string Name { get; set; }
    public int CityId { get; set; }
}
