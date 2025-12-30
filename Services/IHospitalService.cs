using MedMapTr.Entities.Dtos;
using MedMapTr.Entities.Models;

namespace MedMapTr.Services;

public interface IHospitalService
{
    IReadOnlyCollection<HospitalDto> GetHospitals();
    PagedResult<HospitalDto> GetHospitalsPaged(int page, int pageSize);
    HospitalDto? GetHospital(int id);
    bool HospitalServesSubDepartment(int hospitalId, int subDepartmentId);
    IReadOnlyCollection<HospitalDto> FilterHospitals(HospitalFilterQuery query);
    HospitalDto CreateHospital(HospitalCreateRequest request);
    HospitalDto? UpdateHospital(int id, HospitalUpdateRequest request);
    bool DeleteHospital(int id);

    IReadOnlyCollection<OccupancyRecord> GetOccupancies();
    OccupancyRecord? GetOccupancy(int hospitalId, int subDepartmentId);
    OccupancyRecord UpsertOccupancy(int hospitalId, int subDepartmentId, double occupancyRate);
}
