using MedMapTr.Entities.Dtos;
using MedMapTr.Entities.Models;

namespace MedMapTr.Repositories;

public interface ICatalogRepository
{
    // Cities
    IReadOnlyList<City> GetCities();
    City AddCity(CityCreateRequest request);
    City? UpdateCity(int id, CityUpdateRequest request);
    bool DeleteCity(int id);

    // Districts
    IReadOnlyList<District> GetDistricts();
    IReadOnlyList<District> GetDistrictsByCity(int cityId);
    District AddDistrict(DistrictCreateRequest request);
    District? UpdateDistrict(int id, DistrictUpdateRequest request);
    bool DeleteDistrict(int id);

    // Departments
    IReadOnlyList<Department> GetDepartments();
    Department AddDepartment(DepartmentCreateRequest request);
    Department? UpdateDepartment(int id, DepartmentUpdateRequest request);
    bool DeleteDepartment(int id);

    // SubDepartments
    IReadOnlyList<SubDepartment> GetSubDepartments();
    IReadOnlyList<SubDepartment> GetSubDepartmentsByDepartment(int mainDepartmentId);
    SubDepartment AddSubDepartment(SubDepartmentCreateRequest request);
    SubDepartment? UpdateSubDepartment(int id, SubDepartmentUpdateRequest request);
    bool DeleteSubDepartment(int id);
}
