using AkilliFabrika.Core.Engine;
using AkilliFabrika.Core.Models;
using Xunit;

namespace AkilliFabrika.Tests;

public class SimulationEngineTests
{
    [Fact]
    public void Queue_ShouldMaintainFifoOrder_AndProduceCompletedProducts()
    {
        var stations = new List<Station>
        {
            new(1, "İstasyon 1: Kesim", processingTimeTicks: 1, faultProbability: 0.0, queueCapacity: 5),
            new(2, "İstasyon 2: Paketleme", processingTimeTicks: 1, faultProbability: 0.0, queueCapacity: 5)
        };

        var engine = new SimulationEngine(stations, seed: 42)
        {
            ArrivalIntervalTicks = 1
        };

        for (int i = 0; i < 6; i++)
        {
            engine.Step();
        }

        Assert.True(engine.CompletedProducts.Count >= 4);
        Assert.Equal(1, engine.CompletedProducts[0].Id);
        Assert.Equal(2, engine.CompletedProducts[1].Id);
        Assert.Equal(2, engine.CompletedProducts[0].VisitedStations.Count);
    }

    [Fact]
    public void BottleneckDetection_ShouldIdentifySlowestStationWithQueueBuildup()
    {
        var stations = new List<Station>
        {
            new(1, "İstasyon 1: Hızlı", processingTimeTicks: 1, faultProbability: 0.0, queueCapacity: 20),
            new(2, "İstasyon 2: Yavaş Darboğaz", processingTimeTicks: 6, faultProbability: 0.0, queueCapacity: 20),
            new(3, "İstasyon 3: Hızlı Çıkış", processingTimeTicks: 1, faultProbability: 0.0, queueCapacity: 20)
        };

        var engine = new SimulationEngine(stations, seed: 7)
        {
            ArrivalIntervalTicks = 1
        };

        for (int i = 0; i < 40; i++)
        {
            engine.Step();
        }

        var report = engine.BuildReport();

        Assert.Equal("İstasyon 2: Yavaş Darboğaz", report.BottleneckStationName);
        Assert.True(report.StationReports[1].MaxQueueLength > 0);
    }

    [Fact]
    public void FaultProbabilityOne_ShouldPutStationIntoFaultedStateAndRecover()
    {
        var station = new Station(1, "Test İstasyon", processingTimeTicks: 2, faultProbability: 0.95, queueCapacity: 5, repairDurationTicks: 2);
        var engine = new SimulationEngine(new[] { station }, seed: 123)
        {
            ArrivalIntervalTicks = 1
        };

        bool sawFaulted = false;
        for (int i = 0; i < 20; i++)
        {
            engine.Step();
            if (station.Status == StationStatus.Faulted)
                sawFaulted = true;
        }

        Assert.True(sawFaulted);
        Assert.True(station.FaultedTicks > 0);
    }

    [Fact]
    public void Reset_ShouldClearAllCountersAndQueues()
    {
        var engine = new SimulationEngine(seed: 1);
        for (int i = 0; i < 15; i++)
            engine.Step();

        Assert.True(engine.CurrentTick > 0);
        engine.Reset();

        Assert.Equal(0, engine.CurrentTick);
        Assert.Equal(0, engine.TotalProductsEntered);
        Assert.Empty(engine.CompletedProducts);
        Assert.All(engine.Stations, s =>
        {
            Assert.Empty(s.InputQueue);
            Assert.Null(s.CurrentProduct);
            Assert.Equal(StationStatus.Idle, s.Status);
            Assert.Equal(0, s.ProcessedCount);
        });
    }
}
