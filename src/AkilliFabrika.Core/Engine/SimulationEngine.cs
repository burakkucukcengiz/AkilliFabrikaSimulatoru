using AkilliFabrika.Core.Models;

namespace AkilliFabrika.Core.Engine;

/// <summary>
/// Üretim hattındaki ürün girişini, istasyon adımlarını ve darboğaz analizini yöneten simülasyon motoru.
/// </summary>
public class SimulationEngine
{
    private readonly Random _rng;
    private int _nextProductId = 1;

    public List<Station> Stations { get; }
    public List<Product> CompletedProducts { get; } = new();

    public int CurrentTick { get; private set; }
    public int ArrivalIntervalTicks { get; set; } = 2;
    public int TotalProductsEntered { get; private set; }
    public int RejectedAtEntry { get; private set; }
    public bool IsRunning { get; private set; }

    public event Action? OnTickCompleted;

    public SimulationEngine(IEnumerable<Station>? initialStations = null, int? seed = null)
    {
        _rng = seed.HasValue ? new Random(seed.Value) : new Random();
        Stations = initialStations?.ToList() ?? CreateDefaultStations();
    }

    public static List<Station> CreateDefaultStations() =>
    [
        new Station(1, "İstasyon 1: Kesim", processingTimeTicks: 2, faultProbability: 0.02, queueCapacity: 10, repairDurationTicks: 4),
        new Station(2, "İstasyon 2: Montaj", processingTimeTicks: 4, faultProbability: 0.06, queueCapacity: 10, repairDurationTicks: 5),
        new Station(3, "İstasyon 3: Boya", processingTimeTicks: 3, faultProbability: 0.03, queueCapacity: 10, repairDurationTicks: 4),
        new Station(4, "İstasyon 4: Paketleme", processingTimeTicks: 2, faultProbability: 0.01, queueCapacity: 10, repairDurationTicks: 3)
    ];

    public void Start() => IsRunning = true;

    public void Pause() => IsRunning = false;

    public void Step()
    {
        CurrentTick++;

        // 1. Yeni ürün girişi (belirlenen aralıkla ilk istasyona)
        if (Stations.Count > 0 && ArrivalIntervalTicks > 0 && (ArrivalIntervalTicks == 1 || CurrentTick % ArrivalIntervalTicks == 1))
        {
            var product = new Product(_nextProductId++, CurrentTick);
            if (Stations[0].EnqueueProduct(product))
            {
                TotalProductsEntered++;
            }
            else
            {
                RejectedAtEntry++;
            }
        }

        // 2. İstasyonları sondan başa doğru çalıştır (aynı tick'te çift işlem olmaması için)
        for (int i = Stations.Count - 1; i >= 0; i--)
        {
            var current = Stations[i];
            var next = i < Stations.Count - 1 ? Stations[i + 1] : null;
            current.Step(next, CurrentTick, _rng, product => CompletedProducts.Add(product));
        }

        OnTickCompleted?.Invoke();
    }

    public void Reset()
    {
        IsRunning = false;
        CurrentTick = 0;
        _nextProductId = 1;
        TotalProductsEntered = 0;
        RejectedAtEntry = 0;
        CompletedProducts.Clear();

        foreach (var station in Stations)
        {
            station.Reset();
        }

        OnTickCompleted?.Invoke();
    }

    public int GetProductsInProgressCount()
    {
        return Stations.Sum(s => s.InputQueue.Count + (s.CurrentProduct != null ? 1 : 0));
    }

    public SimulationReport BuildReport()
    {
        var stationReports = new List<StationReport>();

        foreach (var s in Stations)
        {
            double efficiency = s.GetEfficiencyPercent(CurrentTick);
            double faultRate = CurrentTick == 0 ? 0 : Math.Round((double)s.FaultedTicks / CurrentTick * 100.0, 1);
            double blockedRate = CurrentTick == 0 ? 0 : Math.Round((double)s.BlockedTicks / CurrentTick * 100.0, 1);
            double avgQueue = Math.Round(s.AverageQueueLength, 2);

            // Darboğaz skoru: ortalama kuyruk yoğunluğu + arıza oranı + işlem süresi yükü
            double bottleneckScore = (avgQueue * 12.0) + (faultRate * 1.5) + (s.ProcessingTimeTicks * 2.0) - (blockedRate * 0.5);

            stationReports.Add(new StationReport
            {
                StationId = s.Id,
                StationName = s.Name,
                ProcessedCount = s.ProcessedCount,
                EfficiencyPercent = efficiency,
                FaultRatePercent = faultRate,
                BlockedRatePercent = blockedRate,
                AverageQueueLength = avgQueue,
                MaxQueueLength = s.MaxQueueLength,
                CurrentQueueLength = s.InputQueue.Count,
                BottleneckScore = Math.Round(bottleneckScore, 1)
            });
        }

        var bottleneck = stationReports
            .OrderByDescending(r => r.BottleneckScore)
            .FirstOrDefault();

        string bottleneckName = "Tespit Edilmedi";
        string bottleneckReason = "Simülasyon başlatılmadı.";

        if (CurrentTick > 0 && bottleneck != null)
        {
            bottleneckName = bottleneck.StationName;
            bottleneckReason =
                $"Ort. Kuyruk: {bottleneck.AverageQueueLength} ürün (Maks: {bottleneck.MaxQueueLength}), " +
                $"Arıza Oranı: %{bottleneck.FaultRatePercent}, Verimlilik: %{bottleneck.EfficiencyPercent}";
        }

        double avgCycleTime = CompletedProducts.Count == 0
            ? 0.0
            : Math.Round(CompletedProducts.Average(p => p.TotalCycleTimeTicks ?? 0), 1);

        double lineEfficiency = stationReports.Count == 0
            ? 0.0
            : Math.Round(stationReports.Average(r => r.EfficiencyPercent), 1);

        return new SimulationReport
        {
            TotalTicks = CurrentTick,
            TotalProductsEntered = TotalProductsEntered,
            TotalProductsProduced = CompletedProducts.Count,
            ProductsInProgress = GetProductsInProgressCount(),
            RejectedAtEntry = RejectedAtEntry,
            AverageCycleTimeTicks = avgCycleTime,
            LineEfficiencyPercent = lineEfficiency,
            BottleneckStationName = bottleneckName,
            BottleneckReason = bottleneckReason,
            StationReports = stationReports
        };
    }
}
