namespace MedMapTr.Entities.Models;

public class OccupancyRecord : BaseEntity
{
    public int HospitalId { get; set; }
    public int SubDepartmentId { get; set; }
    public double OccupancyRate { get; set; }
}
