using MedMapTr.Entities.Dtos;
using MedMapTr.Entities.Models;
using MedMapTr.Repositories;

namespace MedMapTr.Services;

public class CatalogService : ICatalogService
{
    private readonly ICatalogRepository _repo;

    public CatalogService(ICatalogRepository repo)
    {
        _repo = repo;
    }

    public IReadOnlyCollection<City> GetCities() => _repo.GetCities();

    public City CreateCity(CityCreateRequest request)
    {
        return _repo.AddCity(request);
    }

    public City? UpdateCity(int id, CityUpdateRequest request)
    {
        return _repo.UpdateCity(id, request);
    }

    public bool DeleteCity(int id)
    {
        return _repo.DeleteCity(id);
    }

    public IReadOnlyCollection<District> GetDistricts() => _repo.GetDistricts();

    public IReadOnlyCollection<District> GetDistrictsByCity(int cityId) =>
        _repo.GetDistrictsByCity(cityId);

    public District CreateDistrict(DistrictCreateRequest request)
    {
        return _repo.AddDistrict(request);
    }

    public District? UpdateDistrict(int id, DistrictUpdateRequest request)
    {
        return _repo.UpdateDistrict(id, request);
    }

    public bool DeleteDistrict(int id)
    {
        return _repo.DeleteDistrict(id);
    }

    public IReadOnlyCollection<Department> GetDepartments() => _repo.GetDepartments();

    public Department CreateDepartment(DepartmentCreateRequest request)
    {
        return _repo.AddDepartment(request);
    }

    public Department? UpdateDepartment(int id, DepartmentUpdateRequest request)
    {
        return _repo.UpdateDepartment(id, request);
    }

    public bool DeleteDepartment(int id)
    {
        return _repo.DeleteDepartment(id);
    }

    public IReadOnlyCollection<SubDepartment> GetSubDepartments() => _repo.GetSubDepartments();

    public IReadOnlyCollection<SubDepartment> GetSubDepartmentsByDepartment(int mainDepartmentId) =>
        _repo.GetSubDepartmentsByDepartment(mainDepartmentId);

    public SubDepartment CreateSubDepartment(SubDepartmentCreateRequest request)
    {
        return _repo.AddSubDepartment(request);
    }

    public SubDepartment? UpdateSubDepartment(int id, SubDepartmentUpdateRequest request)
    {
        return _repo.UpdateSubDepartment(id, request);
    }

    public bool DeleteSubDepartment(int id)
    {
        return _repo.DeleteSubDepartment(id);
    }
}
