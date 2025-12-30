using MedMapTr.Entities.Dtos;
using MedMapTr.Entities.Models;
using Microsoft.EntityFrameworkCore;
using MedMapTr.Repositories.Data;

namespace MedMapTr.Repositories;

public class HospitalRepository : BaseRepository<Hospital>, IHospitalRepository
{
    public HospitalRepository(MedMapDbContext db) : base(db) { }

    public override IReadOnlyList<Hospital> GetAll() =>
        Db.Hospitals.AsNoTracking().OrderBy(h => h.Id).ToList();

    public (IReadOnlyList<Hospital> Hospitals, int TotalCount) GetPaged(int page, int pageSize)
    {
        var query = Db.Hospitals.AsNoTracking().OrderBy(x => x.Id);
        var total = query.Count();
        var hospitals = query.Skip((page - 1) * pageSize).Take(pageSize).ToList();
        return (hospitals, total);
    }

    public override Hospital? GetById(int id) =>
        Db.Hospitals.AsNoTracking().FirstOrDefault(x => x.Id == id);

    public IReadOnlyList<int> GetSubDepartmentIds(int hospitalId) =>
        Db.HospitalSubDepartments
            .AsNoTracking()
            .Where(x => x.HospitalId == hospitalId)
            .Select(x => x.SubDepartmentId)
            .ToList();

    public IReadOnlyDictionary<int, List<int>> GetSubDepartmentsByHospitalIds(IEnumerable<int> hospitalIds)
    {
        var ids = hospitalIds.Distinct().ToList();
        if (ids.Count == 0)
        {
            return new Dictionary<int, List<int>>();
        }

        return Db.HospitalSubDepartments
            .AsNoTracking()
            .Where(x => ids.Contains(x.HospitalId))
            .GroupBy(x => x.HospitalId)
            .ToDictionary(
                g => g.Key,
                g => g.Select(x => x.SubDepartmentId).Distinct().ToList());
    }

    public bool HospitalServesSubDepartment(int hospitalId, int subDepartmentId) =>
        Db.HospitalSubDepartments
            .AsNoTracking()
            .Any(x => x.HospitalId == hospitalId && x.SubDepartmentId == subDepartmentId);

    public IReadOnlyList<Hospital> FilterHospitals(HospitalFilterQuery filter)
    {
        IQueryable<Hospital> hospitalsQuery = Db.Hospitals.AsNoTracking();

        if (filter.CityId is not null)
        {
            var districtIds = Db.Districts
                .AsNoTracking()
                .Where(x => x.CityId == filter.CityId)
                .Select(x => x.Id);

            hospitalsQuery = hospitalsQuery.Where(h => districtIds.Contains(h.DistrictId));
        }

        if (filter.DistrictId is not null)
        {
            hospitalsQuery = hospitalsQuery.Where(h => h.DistrictId == filter.DistrictId);
        }

        if (filter.SubDepartmentId is not null)
        {
            var subDepartmentId = filter.SubDepartmentId.Value;

            var hospitalIds = Db.HospitalSubDepartments
                .AsNoTracking()
                .Where(x => x.SubDepartmentId == subDepartmentId)
                .Select(x => x.HospitalId)
                .Distinct();

            hospitalsQuery = hospitalsQuery.Where(h => hospitalIds.Contains(h.Id));
        }

        if (filter.Type is not null)
        {
            hospitalsQuery = hospitalsQuery.Where(h => h.Type == filter.Type);
        }

        if (filter.MaxOccupancy is not null)
        {
            var max = filter.MaxOccupancy.Value;
            var allowedHospitalIds = Db.Occupancies
                .AsNoTracking()
                .Where(o => o.OccupancyRate <= max)
                .Select(o => o.HospitalId)
                .Distinct()
                .ToList();

            hospitalsQuery = hospitalsQuery.Where(h => allowedHospitalIds.Contains(h.Id));
        }

        return hospitalsQuery.ToList();
    }

    public Hospital AddHospital(Hospital hospital, IReadOnlyCollection<int> subDepartmentIds)
    {
        Db.Hospitals.Add(hospital);
        SaveChanges();

        AddHospitalSubDepartments(hospital.Id, subDepartmentIds);
        SaveChanges();

        return hospital;
    }

    public Hospital? UpdateHospital(int id, Hospital updatedValues, IReadOnlyCollection<int> subDepartmentIds)
    {
        var hospital = Db.Hospitals.FirstOrDefault(x => x.Id == id);
        if (hospital == null)
        {
            return null;
        }

        hospital.Name = updatedValues.Name;
        hospital.Lat = updatedValues.Lat;
        hospital.Lon = updatedValues.Lon;
        hospital.Type = updatedValues.Type;
        hospital.DistrictId = updatedValues.DistrictId;
        hospital.Phone = updatedValues.Phone;

        ReplaceHospitalSubDepartmentsAndOccupancies(id, subDepartmentIds);
        SaveChanges();

        return hospital;
    }

    public bool DeleteHospital(int id)
    {
        var hospital = Db.Hospitals.FirstOrDefault(x => x.Id == id);
        if (hospital == null)
        {
            return false;
        }

        var assignments = Db.HospitalSubDepartments.Where(x => x.HospitalId == id);
        var occupancies = Db.Occupancies.Where(o => o.HospitalId == id);

        Db.Hospitals.Remove(hospital);
        Db.HospitalSubDepartments.RemoveRange(assignments);
        Db.Occupancies.RemoveRange(occupancies);

        SaveChanges();
        return true;
    }

    public IReadOnlyList<OccupancyRecord> GetOccupancies() =>
        Db.Occupancies.AsNoTracking().ToList();

    public OccupancyRecord? GetOccupancy(int hospitalId, int subDepartmentId) =>
        Db.Occupancies
            .AsNoTracking()
            .FirstOrDefault(x => x.HospitalId == hospitalId && x.SubDepartmentId == subDepartmentId);

    public OccupancyRecord UpsertOccupancy(int hospitalId, int subDepartmentId, double occupancyRate)
    {
        var record = Db.Occupancies.FirstOrDefault(x => x.HospitalId == hospitalId && x.SubDepartmentId == subDepartmentId);
        if (record == null)
        {
            record = new OccupancyRecord
            {
                HospitalId = hospitalId,
                SubDepartmentId = subDepartmentId,
                OccupancyRate = occupancyRate
            };
            Db.Occupancies.Add(record);
        }
        else
        {
            record.OccupancyRate = occupancyRate;
        }

        SaveChanges();
        return record;
    }

    public List<int> GetValidSubDepartmentIds(IEnumerable<int> subDepartmentIds)
    {
        var distinctIds = subDepartmentIds
            .Distinct()
            .ToList();

        if (distinctIds.Count == 0)
        {
            return new List<int>();
        }

        return Db.SubDepartments
            .AsNoTracking()
            .Where(s => distinctIds.Contains(s.Id))
            .Select(s => s.Id)
            .ToList();
    }

    private void ReplaceHospitalSubDepartmentsAndOccupancies(int hospitalId, IReadOnlyCollection<int> desiredSubIds)
    {
        var desiredSet = desiredSubIds.Distinct().ToHashSet();

        var existingLinks = Db.HospitalSubDepartments
            .Where(x => x.HospitalId == hospitalId)
            .ToList();

        var toRemove = existingLinks
            .Where(x => !desiredSet.Contains(x.SubDepartmentId))
            .ToList();

        if (toRemove.Count > 0)
        {
            Db.HospitalSubDepartments.RemoveRange(toRemove);
        }

        var existingSubIdSet = existingLinks
            .Select(x => x.SubDepartmentId)
            .ToHashSet();

        var toAdd = desiredSet
            .Where(subId => !existingSubIdSet.Contains(subId))
            .Select(subId => new HospitalSubDepartment
            {
                HospitalId = hospitalId,
                SubDepartmentId = subId
            })
            .ToList();

        if (toAdd.Count > 0)
        {
            Db.HospitalSubDepartments.AddRange(toAdd);
        }

        var occupanciesToRemove = Db.Occupancies
            .Where(o => o.HospitalId == hospitalId && !desiredSet.Contains(o.SubDepartmentId))
            .ToList();

        if (occupanciesToRemove.Count > 0)
        {
            Db.Occupancies.RemoveRange(occupanciesToRemove);
        }
    }

    private void AddHospitalSubDepartments(int hospitalId, IReadOnlyCollection<int> subDepartmentIds)
    {
        if (subDepartmentIds.Count == 0)
        {
            return;
        }

        var distinct = subDepartmentIds.Distinct().ToList();
        var assignments = distinct
            .Select(subId => new HospitalSubDepartment
            {
                HospitalId = hospitalId,
                SubDepartmentId = subId
            })
            .ToList();

        Db.HospitalSubDepartments.AddRange(assignments);
    }
}
