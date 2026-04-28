namespace DefaultSite.DAL.Data;

public class FilterDto
{
    public int PageSize { get; set; }

    public int Page { get; set; }

    public int? WarehouseId { get; set; }

    public int? ProductType { get; set; }

    public long? FromTicks { get; set; }

    public long? ToTicks { get; set; }
}