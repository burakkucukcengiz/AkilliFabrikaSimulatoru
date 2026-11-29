namespace AkilliFabrika.Core.Models;

/// <summary>
/// Üretim bandında istasyonlar arasında ilerleyen tekil bir ürünü temsil eder.
/// </summary>
public class Product
{
    public int Id { get; }
    public int CreatedAtTick { get; }
    public int? CompletedAtTick { get; private set; }
    public List<string> VisitedStations { get; } = new();

    public Product(int id, int createdAtTick)
    {
        Id = id;
        CreatedAtTick = createdAtTick;
    }

    public void RecordStationVisit(string stationName)
    {
        VisitedStations.Add(stationName);
    }

    public void MarkCompleted(int tick)
    {
        CompletedAtTick = tick;
    }

    public int? TotalCycleTimeTicks => CompletedAtTick.HasValue
        ? CompletedAtTick.Value - CreatedAtTick
        : null;
}
