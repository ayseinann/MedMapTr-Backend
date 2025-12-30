namespace MedMapTr.Entities.Models;

public class SubDepartment : BaseEntity
{
    public required string Name { get; set; }
    public required string Code { get; set; }
    public int MainDepartmentId { get; set; }
}
