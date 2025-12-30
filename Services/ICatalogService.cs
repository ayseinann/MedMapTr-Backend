using MedMapTr.Entities.Dtos;
using MedMapTr.Entities.Models;

namespace MedMapTr.Services;

public interface ICatalogService
{
    IReadOnlyCollection<City> GetCities();
    City CreateCity(CityCreateRequest request);
    City? UpdateCity(int id, CityUpdateRequest request);
    bool DeleteCity(int id);

    IReadOnlyCollection<District> GetDistricts();
    IReadOnlyCollection<District> GetDistrictsByCity(int cityId);
    District CreateDistrict(DistrictCreateRequest request);
    District? UpdateDistrict(int id, DistrictUpdateRequest request);
    bool DeleteDistrict(int id);

    IReadOnlyCollection<Department> GetDepartments();
    Department CreateDepartment(DepartmentCreateRequest request);
    Department? UpdateDepartment(int id, DepartmentUpdateRequest request);
    bool DeleteDepartment(int id);

    IReadOnlyCollection<SubDepartment> GetSubDepartments();
    IReadOnlyCollection<SubDepartment> GetSubDepartmentsByDepartment(int mainDepartmentId);
    SubDepartment CreateSubDepartment(SubDepartmentCreateRequest request);
    SubDepartment? UpdateSubDepartment(int id, SubDepartmentUpdateRequest request);
    bool DeleteSubDepartment(int id);
}
