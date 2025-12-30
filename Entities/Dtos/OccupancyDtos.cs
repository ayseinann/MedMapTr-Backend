using System;

namespace MedMapTr.Entities.Dtos;

public class OccupancyUpdateRequest
{
    public double? OccupancyRate { get; set; }
    public int? TotalBeds { get; set; }
    public int? OccupiedBeds { get; set; }

    public double? CalculateRate()
    {
        if (TotalBeds is > 0 && OccupiedBeds is >= 0)
        {
            var rate = (double)OccupiedBeds!.Value / TotalBeds!.Value;
            return Math.Clamp(rate, 0, 1);
        }

        return OccupancyRate.HasValue ? Math.Clamp(OccupancyRate.Value, 0, 1) : null;
    }
}
