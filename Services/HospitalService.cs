using MedMapTr.Entities.Dtos;
using MedMapTr.Entities.Models;
using MedMapTr.Repositories;

namespace MedMapTr.Services;

public class HospitalService : IHospitalService
{
    private readonly IHospitalRepository _hospitalRepository;

    public HospitalService(IHospitalRepository hospitalRepository)
    {
        _hospitalRepository = hospitalRepository;
    }

    public IReadOnlyCollection<HospitalDto> GetHospitals()
    {
        var hospitals = _hospitalRepository.GetAll();
        var subsByHospital = _hospitalRepository.GetSubDepartmentsByHospitalIds(hospitals.Select(h => h.Id));
        return MapHospitals(hospitals, subsByHospital).AsReadOnly();
    }

    public PagedResult<HospitalDto> GetHospitalsPaged(int page, int pageSize)
    {
        if (page < 1)
        {
            page = 1;
        }

        if (pageSize < 1)
        {
            pageSize = 10;
        }

        var (hospitals, total) = _hospitalRepository.GetPaged(page, pageSize);
        var subsByHospital = _hospitalRepository.GetSubDepartmentsByHospitalIds(hospitals.Select(h => h.Id));
        var items = MapHospitals(hospitals, subsByHospital);

        return new PagedResult<HospitalDto>
        {
            Items = items,
            PageNumber = page,
            PageSize = pageSize,
            TotalCount = total
        };
    }

    public HospitalDto? GetHospital(int id)
    {
        var hospital = _hospitalRepository.GetById(id);
        if (hospital is null)
        {
            return null;
        }

        var subDepartmentIds = _hospitalRepository.GetSubDepartmentIds(id);

        return ToDto(hospital, subDepartmentIds);
    }

    public bool HospitalServesSubDepartment(int hospitalId, int subDepartmentId)
    {
        return _hospitalRepository.HospitalServesSubDepartment(hospitalId, subDepartmentId);
    }

    public IReadOnlyCollection<HospitalDto> FilterHospitals(HospitalFilterQuery query)
    {
        var hospitals = _hospitalRepository.FilterHospitals(query);
        var subsByHospital = _hospitalRepository.GetSubDepartmentsByHospitalIds(hospitals.Select(h => h.Id));
        return MapHospitals(hospitals, subsByHospital).AsReadOnly();
    }

    public HospitalDto CreateHospital(HospitalCreateRequest request)
    {
        var hospital = new Hospital
        {
            Name = request.Name,
            Lat = request.Lat,
            Lon = request.Lon,
            Type = request.Type,
            DistrictId = request.DistrictId,
            Phone = request.Phone
        };

        var subDepartmentIds = _hospitalRepository.GetValidSubDepartmentIds(request.SubDepartmentIds);
        _hospitalRepository.AddHospital(hospital, subDepartmentIds);

        return ToDto(hospital, subDepartmentIds);
    }

    public HospitalDto? UpdateHospital(int id, HospitalUpdateRequest request)
    {
        var subDepartmentIds = _hospitalRepository.GetValidSubDepartmentIds(request.SubDepartmentIds);

        var updatedValues = new Hospital
        {
            Name = request.Name,
            Lat = request.Lat,
            Lon = request.Lon,
            Type = request.Type,
            DistrictId = request.DistrictId,
            Phone = request.Phone
        };

        var hospital = _hospitalRepository.UpdateHospital(id, updatedValues, subDepartmentIds);
        return hospital is null ? null : ToDto(hospital, subDepartmentIds);
    }

    public bool DeleteHospital(int id)
    {
        return _hospitalRepository.DeleteHospital(id);
    }

    public IReadOnlyCollection<OccupancyRecord> GetOccupancies() =>
        _hospitalRepository.GetOccupancies();

    public OccupancyRecord? GetOccupancy(int hospitalId, int subDepartmentId) =>
        _hospitalRepository.GetOccupancy(hospitalId, subDepartmentId);

    public OccupancyRecord UpsertOccupancy(int hospitalId, int subDepartmentId, double occupancyRate)
    {
        occupancyRate = Math.Clamp(occupancyRate, 0, 1);
        return _hospitalRepository.UpsertOccupancy(hospitalId, subDepartmentId, occupancyRate);
    }

    private static HospitalDto ToDto(Hospital hospital, IReadOnlyList<int> subDepartmentIds) =>
        new()
        {
            Id = hospital.Id,
            Name = hospital.Name,
            Lat = hospital.Lat,
            Lon = hospital.Lon,
            Type = hospital.Type,
            DistrictId = hospital.DistrictId,
            Phone = hospital.Phone,
            SubDepartmentIds = subDepartmentIds.Distinct().ToList()
        };

    private List<HospitalDto> MapHospitals(
        IReadOnlyList<Hospital> hospitals,
        IReadOnlyDictionary<int, List<int>> subDepartmentsByHospitalId)
    {
        if (hospitals.Count == 0)
        {
            return new List<HospitalDto>();
        }

        return hospitals
            .Select(h => ToDto(h, subDepartmentsByHospitalId.TryGetValue(h.Id, out var subIds) ? subIds : Array.Empty<int>()))
            .ToList();
    }
}
