namespace AkilliFabrika.Core.Models;

/// <summary>
/// Tek bir istasyonun simülasyon sonu performans özeti.
/// </summary>
public class StationReport
{
    public int StationId { get; init; }
    public string StationName { get; init; } = string.Empty;
    public int ProcessedCount { get; init; }
    public double EfficiencyPercent { get; init; }
    public double FaultRatePercent { get; init; }
    public double BlockedRatePercent { get; init; }
    public double AverageQueueLength { get; init; }
    public int MaxQueueLength { get; init; }
    public int CurrentQueueLength { get; init; }
    public double BottleneckScore { get; init; }
}

/// <summary>
/// Tüm üretim hattının simülasyon sonu analiz ve darboğaz raporu.
/// </summary>
public class SimulationReport
{
    public int TotalTicks { get; init; }
    public int TotalProductsEntered { get; init; }
    public int TotalProductsProduced { get; init; }
    public int ProductsInProgress { get; init; }
    public int RejectedAtEntry { get; init; }
    public double AverageCycleTimeTicks { get; init; }
    public double LineEfficiencyPercent { get; init; }
    public string BottleneckStationName { get; init; } = "Yok";
    public string BottleneckReason { get; init; } = "Henüz yeterli veri yok.";
    public IReadOnlyList<StationReport> StationReports { get; init; } = Array.Empty<StationReport>();
}
