namespace APPG.Api.Core.DTOs;

public class PagedResult<T>
{
    public required IEnumerable<T> Data { get; set; }
    public required Meta Meta { get; set; }
}

public class Meta
{
    public int Total { get; set; }
    public int Page { get; set; }
    public int Limit { get; set; }
}
