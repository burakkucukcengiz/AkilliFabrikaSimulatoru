using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using AkilliFabrika.Core.Models;
using Avalonia.Media;

namespace AkilliFabrika.App.ViewModels;

public class StationViewModel : INotifyPropertyChanged
{
    private readonly Station _station;

    public StationViewModel(Station station)
    {
        _station = station;
        Refresh(0);
    }

    public int Id => _station.Id;
    public string Name => _station.Name;
    public bool HasNextArrow => _station.Id < 4;

    public int ProcessingTimeTicks
    {
        get => _station.ProcessingTimeTicks;
        set
        {
            if (_station.ProcessingTimeTicks != value)
            {
                _station.ProcessingTimeTicks = Math.Max(1, value);
                OnPropertyChanged();
            }
        }
    }

    public int FaultProbabilityPercent
    {
        get => (int)Math.Round(_station.FaultProbability * 100);
        set
        {
            double normalized = Math.Clamp(value / 100.0, 0.0, 0.95);
            if (Math.Abs(_station.FaultProbability - normalized) > 0.001)
            {
                _station.FaultProbability = normalized;
                OnPropertyChanged();
            }
        }
    }

    public int QueueCapacity
    {
        get => _station.QueueCapacity;
        set
        {
            if (_station.QueueCapacity != value)
            {
                _station.QueueCapacity = Math.Max(1, value);
                OnPropertyChanged();
                OnPropertyChanged(nameof(QueueText));
            }
        }
    }

    public string StatusText { get; private set; } = "BOŞ";
    public IBrush StatusColor { get; private set; } = SolidColorBrush.Parse("#64748B");
    public IBrush StatusBadgeBackground { get; private set; } = SolidColorBrush.Parse("#F1F5F9");
    public string CurrentProductText { get; private set; } = "Bekliyor...";
    public double ProgressPercent { get; private set; }
    public string QueueText { get; private set; } = "Kuyruk: 0 / 10";
    public string ProcessedText { get; private set; } = "İşlenen: 0";
    public string EfficiencyText { get; private set; } = "Verimlilik: %0.0";
    public ObservableCollection<int> QueueItems { get; } = new();

    public void Refresh(int totalTicks)
    {
        switch (_station.Status)
        {
            case StationStatus.Working:
                StatusText = "ÇALIŞIYOR";
                StatusColor = SolidColorBrush.Parse("#16A34A");
                StatusBadgeBackground = SolidColorBrush.Parse("#DCFCE7");
                break;
            case StationStatus.Faulted:
                StatusText = $"ARIZALI ({_station.RemainingRepairTicks}t)";
                StatusColor = SolidColorBrush.Parse("#DC2626");
                StatusBadgeBackground = SolidColorBrush.Parse("#FEE2E2");
                break;
            case StationStatus.Blocked:
                StatusText = "TIKALI";
                StatusColor = SolidColorBrush.Parse("#D97706");
                StatusBadgeBackground = SolidColorBrush.Parse("#FEF3C7");
                break;
            default:
                StatusText = "BOŞ";
                StatusColor = SolidColorBrush.Parse("#64748B");
                StatusBadgeBackground = SolidColorBrush.Parse("#F1F5F9");
                break;
        }

        CurrentProductText = _station.CurrentProduct != null
            ? $"Ürün #{_station.CurrentProduct.Id}"
            : "Bekliyor...";

        ProgressPercent = _station.CurrentProgressPercent;
        QueueText = $"Kuyruk: {_station.InputQueue.Count} / {_station.QueueCapacity}";
        ProcessedText = $"İşlenen: {_station.ProcessedCount}";
        EfficiencyText = $"Verimlilik: %{_station.GetEfficiencyPercent(totalTicks):0.0}";

        QueueItems.Clear();
        int visibleCount = Math.Min(_station.InputQueue.Count, 10);
        for (int i = 0; i < visibleCount; i++)
        {
            QueueItems.Add(i);
        }

        OnPropertyChanged(nameof(StatusText));
        OnPropertyChanged(nameof(StatusColor));
        OnPropertyChanged(nameof(StatusBadgeBackground));
        OnPropertyChanged(nameof(CurrentProductText));
        OnPropertyChanged(nameof(ProgressPercent));
        OnPropertyChanged(nameof(QueueText));
        OnPropertyChanged(nameof(ProcessedText));
        OnPropertyChanged(nameof(EfficiencyText));
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
