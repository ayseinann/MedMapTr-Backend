using MedMapTr.Entities.Dtos;
using MedMapTr.Entities.Models;

namespace MedMapTr.Repositories;

public interface IHospitalRepository
{
    IReadOnlyList<Hospital> GetAll();
    (IReadOnlyList<Hospital> Hospitals, int TotalCount) GetPaged(int page, int pageSize);
    Hospital? GetById(int id);
    IReadOnlyList<int> GetSubDepartmentIds(int hospitalId);
    IReadOnlyDictionary<int, List<int>> GetSubDepartmentsByHospitalIds(IEnumerable<int> hospitalIds);
    bool HospitalServesSubDepartment(int hospitalId, int subDepartmentId);
    IReadOnlyList<Hospital> FilterHospitals(HospitalFilterQuery filter);
    Hospital AddHospital(Hospital hospital, IReadOnlyCollection<int> subDepartmentIds);
    Hospital? UpdateHospital(int id, Hospital updatedValues, IReadOnlyCollection<int> subDepartmentIds);
    bool DeleteHospital(int id);

    IReadOnlyList<OccupancyRecord> GetOccupancies();
    OccupancyRecord? GetOccupancy(int hospitalId, int subDepartmentId);
    OccupancyRecord UpsertOccupancy(int hospitalId, int subDepartmentId, double occupancyRate);

    List<int> GetValidSubDepartmentIds(IEnumerable<int> subDepartmentIds);
}
