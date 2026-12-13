namespace AgencySettlement.Domain.Entities;

public class AgencyBooklet
{
    public long Id { get; set; }

    public int AgencyId { get; set; }

    public string PersianExecutionDate { get; set; } = null!;

    public int ActiveRangeNumber { get; set; }

    public DateTime CreatedAt { get; set; }

    public ICollection<AgencyBookletItem> Items { get; set; }
        = new List<AgencyBookletItem>();
}