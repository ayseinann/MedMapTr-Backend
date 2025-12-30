using MedMapTr.Entities.Models;
using Microsoft.EntityFrameworkCore;
using MedMapTr.Repositories.Data;

namespace MedMapTr.Repositories;

public class RecommendationRepository : BaseRepository<Hospital>, IRecommendationRepository
{
    public RecommendationRepository(MedMapDbContext db) : base(db) { }

    public async Task<List<int>> GetHospitalIdsForSubDepartmentAsync(int subDepartmentId, CancellationToken cancellationToken) =>
        await Db.HospitalSubDepartments
            .AsNoTracking()
            .Where(x => x.SubDepartmentId == subDepartmentId)
            .Select(x => x.HospitalId)
            .Distinct()
            .ToListAsync(cancellationToken);

    public async Task<List<Hospital>> GetHospitalsByIdsAsync(IEnumerable<int> hospitalIds, CancellationToken cancellationToken)
    {
        var ids = hospitalIds.Distinct().ToList();
        return ids.Count == 0
            ? new List<Hospital>()
            : await Db.Hospitals.AsNoTracking().Where(h => ids.Contains(h.Id)).ToListAsync(cancellationToken);
    }

    public async Task<Dictionary<int, District>> GetDistrictsByIdsAsync(IEnumerable<int> districtIds, CancellationToken cancellationToken)
    {
        var ids = districtIds.Distinct().ToList();
        if (ids.Count == 0) return new Dictionary<int, District>();

        return await Db.Districts
            .AsNoTracking()
            .Where(d => ids.Contains(d.Id))
            .ToDictionaryAsync(d => d.Id, cancellationToken);
    }

    public async Task<Dictionary<int, City>> GetCitiesByIdsAsync(IEnumerable<int> cityIds, CancellationToken cancellationToken)
    {
        var ids = cityIds.Distinct().ToList();
        if (ids.Count == 0) return new Dictionary<int, City>();

        return await Db.Cities
            .AsNoTracking()
            .Where(c => ids.Contains(c.Id))
            .ToDictionaryAsync(c => c.Id, cancellationToken);
    }

    public async Task<List<OccupancyRecord>> GetOccupanciesAsync(int subDepartmentId, IEnumerable<int> hospitalIds, CancellationToken cancellationToken)
    {
        var ids = hospitalIds.Distinct().ToList();
        if (ids.Count == 0) return new List<OccupancyRecord>();

        return await Db.Occupancies
            .AsNoTracking()
            .Where(o => o.SubDepartmentId == subDepartmentId && ids.Contains(o.HospitalId))
            .ToListAsync(cancellationToken);
    }
}
