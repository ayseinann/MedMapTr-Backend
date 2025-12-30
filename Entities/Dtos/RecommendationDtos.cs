using MedMapTr.Entities.Models;

namespace MedMapTr.Entities.Dtos;

public class RecommendationRequest
{
    public double OriginLat { get; set; }
    public double OriginLon { get; set; }
    public int SubDepartmentId { get; set; }
    public int? MaxResults { get; set; }
}

public class RecommendationOptionDto
{
    public int HospitalId { get; set; }
    public string? HospitalName { get; set; }
    public HospitalType Type { get; set; }
    public int DistrictId { get; set; }
    public string? DistrictName { get; set; }
    public string? CityName { get; set; }
    public double Lat { get; set; }
    public double Lon { get; set; }
    public double DistanceKm { get; set; }
    public double TravelTimeMinutes { get; set; }
    public double OccupancyRate { get; set; }
}

public class RecommendationResponse
{
    public List<RecommendationOptionDto> Results { get; set; } = new();
}
