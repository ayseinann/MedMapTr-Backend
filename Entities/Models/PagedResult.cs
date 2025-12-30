using System.Text.Json.Serialization;

namespace MedMapTr.Entities.Models;

public class PagedResult<T>
{
    public IEnumerable<T> Items { get; set; } = Enumerable.Empty<T>();
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }

    [JsonIgnore]
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
}
