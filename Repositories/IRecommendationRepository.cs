using MedMapTr.Entities.Models;

namespace MedMapTr.Repositories;

public interface IRecommendationRepository
{
    Task<List<int>> GetHospitalIdsForSubDepartmentAsync(int subDepartmentId, CancellationToken cancellationToken);
    Task<List<Hospital>> GetHospitalsByIdsAsync(IEnumerable<int> hospitalIds, CancellationToken cancellationToken);
    Task<Dictionary<int, District>> GetDistrictsByIdsAsync(IEnumerable<int> districtIds, CancellationToken cancellationToken);
    Task<Dictionary<int, City>> GetCitiesByIdsAsync(IEnumerable<int> cityIds, CancellationToken cancellationToken);
    Task<List<OccupancyRecord>> GetOccupanciesAsync(int subDepartmentId, IEnumerable<int> hospitalIds, CancellationToken cancellationToken);
}
