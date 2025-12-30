namespace MedMapTr.Entities.Dtos;

public class DepartmentCreateRequest
{
    public required string Name { get; set; }
    public required string Code { get; set; }
}

public class DepartmentUpdateRequest
{
    public required string Name { get; set; }
    public required string Code { get; set; }
}
