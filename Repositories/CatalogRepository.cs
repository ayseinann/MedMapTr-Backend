using MedMapTr.Entities.Dtos;
using MedMapTr.Entities.Models;
using Microsoft.EntityFrameworkCore;
using MedMapTr.Repositories.Data;

namespace MedMapTr.Repositories;

public class CatalogRepository : BaseRepository<City>, ICatalogRepository
{
    public CatalogRepository(MedMapDbContext db) : base(db) { }

    public IReadOnlyList<City> GetCities() =>
        Db.Cities.AsNoTracking().OrderBy(c => c.Id).ToList();

    public City AddCity(CityCreateRequest request)
    {
        var city = new City { Name = request.Name };
        Db.Cities.Add(city);
        SaveChanges();
        return city;
    }

    public City? UpdateCity(int id, CityUpdateRequest request)
    {
        var city = Db.Cities.FirstOrDefault(x => x.Id == id);
        if (city == null) return null;

        city.Name = request.Name;
        SaveChanges();
        return city;
    }

    public bool DeleteCity(int id)
    {
        var city = Db.Cities.FirstOrDefault(x => x.Id == id);
        if (city == null) return false;

        Db.Cities.Remove(city);
        SaveChanges();
        return true;
    }

    public IReadOnlyList<District> GetDistricts() =>
        Db.Districts.AsNoTracking().OrderBy(d => d.Id).ToList();

    public IReadOnlyList<District> GetDistrictsByCity(int cityId) =>
        Db.Districts.AsNoTracking().Where(x => x.CityId == cityId).OrderBy(d => d.Id).ToList();

    public District AddDistrict(DistrictCreateRequest request)
    {
        var district = new District
        {
            Name = request.Name,
            CityId = request.CityId
        };

        Db.Districts.Add(district);
        SaveChanges();
        return district;
    }

    public District? UpdateDistrict(int id, DistrictUpdateRequest request)
    {
        var district = Db.Districts.FirstOrDefault(x => x.Id == id);
        if (district == null) return null;

        district.Name = request.Name;
        district.CityId = request.CityId;
        SaveChanges();
        return district;
    }

    public bool DeleteDistrict(int id)
    {
        var district = Db.Districts.FirstOrDefault(x => x.Id == id);
        if (district == null) return false;

        Db.Districts.Remove(district);
        SaveChanges();
        return true;
    }

    public IReadOnlyList<Department> GetDepartments() =>
        Db.Departments.AsNoTracking().OrderBy(d => d.Id).ToList();

    public Department AddDepartment(DepartmentCreateRequest request)
    {
        var department = new Department
        {
            Name = request.Name,
            Code = request.Code
        };

        Db.Departments.Add(department);
        SaveChanges();
        return department;
    }

    public Department? UpdateDepartment(int id, DepartmentUpdateRequest request)
    {
        var department = Db.Departments.FirstOrDefault(x => x.Id == id);
        if (department == null) return null;

        department.Name = request.Name;
        department.Code = request.Code;
        SaveChanges();
        return department;
    }

    public bool DeleteDepartment(int id)
    {
        var department = Db.Departments.FirstOrDefault(x => x.Id == id);
        if (department == null) return false;

        Db.Departments.Remove(department);
        SaveChanges();
        return true;
    }

    public IReadOnlyList<SubDepartment> GetSubDepartments() =>
        Db.SubDepartments.AsNoTracking().OrderBy(s => s.Id).ToList();

    public IReadOnlyList<SubDepartment> GetSubDepartmentsByDepartment(int mainDepartmentId) =>
        Db.SubDepartments.AsNoTracking().Where(x => x.MainDepartmentId == mainDepartmentId).OrderBy(s => s.Id).ToList();

    public SubDepartment AddSubDepartment(SubDepartmentCreateRequest request)
    {
        var subDepartment = new SubDepartment
        {
            Name = request.Name,
            Code = request.Code,
            MainDepartmentId = request.MainDepartmentId
        };

        Db.SubDepartments.Add(subDepartment);
        SaveChanges();
        return subDepartment;
    }

    public SubDepartment? UpdateSubDepartment(int id, SubDepartmentUpdateRequest request)
    {
        var subDepartment = Db.SubDepartments.FirstOrDefault(x => x.Id == id);
        if (subDepartment == null) return null;

        subDepartment.Name = request.Name;
        subDepartment.Code = request.Code;
        subDepartment.MainDepartmentId = request.MainDepartmentId;
        SaveChanges();
        return subDepartment;
    }

    public bool DeleteSubDepartment(int id)
    {
        var subDepartment = Db.SubDepartments.FirstOrDefault(x => x.Id == id);
        if (subDepartment == null) return false;

        Db.SubDepartments.Remove(subDepartment);
        SaveChanges();
        return true;
    }
}
