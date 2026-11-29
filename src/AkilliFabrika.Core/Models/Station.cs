namespace AkilliFabrika.Core.Models;

/// <summary>
/// Üretim hattındaki tek bir istasyonu (makineyi) ve giriş kuyruğunu modeller.
/// </summary>
public class Station
{
    public int Id { get; }
    public string Name { get; set; }
    public int ProcessingTimeTicks { get; set; }
    public double FaultProbability { get; set; }
    public int QueueCapacity { get; set; }
    public int RepairDurationTicks { get; set; }

    public Queue<Product> InputQueue { get; } = new();
    public Product? CurrentProduct { get; private set; }
    public StationStatus Status { get; private set; } = StationStatus.Idle;

    public int RemainingWorkTicks { get; private set; }
    public int RemainingRepairTicks { get; private set; }

    // İstatistikler
    public int ProcessedCount { get; private set; }
    public int WorkingTicks { get; private set; }
    public int FaultedTicks { get; private set; }
    public int BlockedTicks { get; private set; }
    public int IdleTicks { get; private set; }
    public int MaxQueueLength { get; private set; }
    public long CumulativeQueueLength { get; private set; }
    public int TickSamples { get; private set; }

    public Station(
        int id,
        string name,
        int processingTimeTicks = 3,
        double faultProbability = 0.03,
        int queueCapacity = 8,
        int repairDurationTicks = 4)
    {
        Id = id;
        Name = name;
        ProcessingTimeTicks = Math.Max(1, processingTimeTicks);
        FaultProbability = Math.Clamp(faultProbability, 0.0, 0.95);
        QueueCapacity = Math.Max(1, queueCapacity);
        RepairDurationTicks = Math.Max(1, repairDurationTicks);
    }

    public bool CanAcceptProduct => InputQueue.Count < QueueCapacity;

    public double AverageQueueLength => TickSamples == 0
        ? 0.0
        : (double)CumulativeQueueLength / TickSamples;

    public double CurrentProgressPercent
    {
        get
        {
            if (CurrentProduct == null || ProcessingTimeTicks <= 0)
                return 0.0;
            int done = ProcessingTimeTicks - RemainingWorkTicks;
            return Math.Clamp((double)done / ProcessingTimeTicks * 100.0, 0.0, 100.0);
        }
    }

    public double GetEfficiencyPercent(int totalTicks)
    {
        if (totalTicks <= 0) return 0.0;
        return Math.Round((double)WorkingTicks / totalTicks * 100.0, 1);
    }

    public bool EnqueueProduct(Product product)
    {
        if (!CanAcceptProduct)
            return false;

        InputQueue.Enqueue(product);
        if (InputQueue.Count > MaxQueueLength)
            MaxQueueLength = InputQueue.Count;

        return true;
    }

    /// <summary>
    /// Bir simülasyon adımı (tick) ilerletir.
    /// </summary>
    public void Step(Station? nextStation, int currentTick, Random rng, Action<Product>? onLineCompleted)
    {
        TickSamples++;
        CumulativeQueueLength += InputQueue.Count;
        if (InputQueue.Count > MaxQueueLength)
            MaxQueueLength = InputQueue.Count;

        // 1. Arıza durumu kontrolü
        if (Status == StationStatus.Faulted)
        {
            FaultedTicks++;
            RemainingRepairTicks--;
            if (RemainingRepairTicks <= 0)
            {
                if (CurrentProduct != null)
                {
                    Status = RemainingWorkTicks > 0 ? StationStatus.Working : StationStatus.Blocked;
                }
                else
                {
                    Status = StationStatus.Idle;
                }
            }
            return;
        }

        // 2. Boştaysa kuyruktan sıradaki ürünü al
        if (CurrentProduct == null && InputQueue.Count > 0)
        {
            CurrentProduct = InputQueue.Dequeue();
            CurrentProduct.RecordStationVisit(Name);
            RemainingWorkTicks = ProcessingTimeTicks;
        }

        // 3. Hâlâ ürün yoksa boşta bekle
        if (CurrentProduct == null)
        {
            Status = StationStatus.Idle;
            IdleTicks++;
            return;
        }

        // 4. Ürün işleniyorsa işlem yap veya arıza olasılığını kontrol et
        if (RemainingWorkTicks > 0)
        {
            if (FaultProbability > 0 && rng.NextDouble() < FaultProbability)
            {
                Status = StationStatus.Faulted;
                RemainingRepairTicks = RepairDurationTicks;
                FaultedTicks++;
                return;
            }

            Status = StationStatus.Working;
            WorkingTicks++;
            RemainingWorkTicks--;

            if (RemainingWorkTicks > 0)
                return;
        }
        else
        {
            // Önceki adımdan çıkış kuyruğu dolu olduğu için bekliyordu
            if (nextStation != null && !nextStation.CanAcceptProduct)
            {
                Status = StationStatus.Blocked;
                BlockedTicks++;
                return;
            }
        }

        // 5. İşlem tamamlandı -> sonraki istasyona aktar veya hattan çıkar
        if (nextStation == null)
        {
            CurrentProduct.MarkCompleted(currentTick);
            ProcessedCount++;
            var finished = CurrentProduct;
            CurrentProduct = null;
            Status = InputQueue.Count > 0 ? StationStatus.Working : StationStatus.Idle;
            onLineCompleted?.Invoke(finished);
        }
        else if (nextStation.CanAcceptProduct)
        {
            nextStation.EnqueueProduct(CurrentProduct);
            ProcessedCount++;
            CurrentProduct = null;
            Status = InputQueue.Count > 0 ? StationStatus.Working : StationStatus.Idle;
        }
        else
        {
            Status = StationStatus.Blocked;
        }
    }

    public void Reset()
    {
        InputQueue.Clear();
        CurrentProduct = null;
        Status = StationStatus.Idle;
        RemainingWorkTicks = 0;
        RemainingRepairTicks = 0;
        ProcessedCount = 0;
        WorkingTicks = 0;
        FaultedTicks = 0;
        BlockedTicks = 0;
        IdleTicks = 0;
        MaxQueueLength = 0;
        CumulativeQueueLength = 0;
        TickSamples = 0;
    }
}
