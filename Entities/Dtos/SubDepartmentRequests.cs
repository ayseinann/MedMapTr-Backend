namespace MedMapTr.Entities.Dtos;

public class SubDepartmentCreateRequest
{
    public required string Name { get; set; }
    public required string Code { get; set; }
    public int MainDepartmentId { get; set; }
}

public class SubDepartmentUpdateRequest
{
    public required string Name { get; set; }
    public required string Code { get; set; }
    public int MainDepartmentId { get; set; }
}
