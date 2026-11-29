using System.Collections.ObjectModel;
using AkilliFabrika.App.ViewModels;
using AkilliFabrika.Core.Engine;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Threading;

namespace AkilliFabrika.App;

public partial class MainWindow : Window
{
    private readonly SimulationEngine _engine;
    private readonly DispatcherTimer _timer;
    private readonly ObservableCollection<StationViewModel> _stationViewModels = new();

    public MainWindow()
    {
        InitializeComponent();

        _engine = new SimulationEngine();
        foreach (var station in _engine.Stations)
        {
            _stationViewModels.Add(new StationViewModel(station));
        }

        ParametersItemsControl.ItemsSource = _stationViewModels;
        StationsItemsControl.ItemsSource = _stationViewModels;

        _timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(500)
        };
        _timer.Tick += (_, _) =>
        {
            _engine.Step();
            RefreshUi();
        };

        RefreshUi();
    }

    private void Start_Click(object? sender, RoutedEventArgs e)
    {
        _engine.Start();
        _timer.Start();
        StartButton.IsEnabled = false;
        PauseButton.IsEnabled = true;
    }

    private void Pause_Click(object? sender, RoutedEventArgs e)
    {
        _engine.Pause();
        _timer.Stop();
        StartButton.IsEnabled = true;
        PauseButton.IsEnabled = false;
    }

    private void Step_Click(object? sender, RoutedEventArgs e)
    {
        _engine.Step();
        RefreshUi();
    }

    private void Reset_Click(object? sender, RoutedEventArgs e)
    {
        _timer.Stop();
        _engine.Reset();
        StartButton.IsEnabled = true;
        PauseButton.IsEnabled = false;
        RefreshUi();
    }

    private void SpeedSlider_ValueChanged(object? sender, RangeBaseValueChangedEventArgs e)
    {
        if (SpeedLabel == null || _timer == null) return;

        double speed = Math.Max(0.5, e.NewValue);
        SpeedLabel.Text = $"Hız: {speed:0.0}x";
        _timer.Interval = TimeSpan.FromMilliseconds(500.0 / speed);
    }

    private void ArrivalInterval_ValueChanged(object? sender, NumericUpDownValueChangedEventArgs e)
    {
        if (_engine == null || !e.NewValue.HasValue) return;
        _engine.ArrivalIntervalTicks = (int)e.NewValue.Value;
    }

    private async void OpenReport_Click(object? sender, RoutedEventArgs e)
    {
        var report = _engine.BuildReport();
        var window = new ReportWindow(report);
        await window.ShowDialog(this);
    }

    private void RefreshUi()
    {
        TickText.Text = $"Adım: {_engine.CurrentTick}";

        foreach (var vm in _stationViewModels)
        {
            vm.Refresh(_engine.CurrentTick);
        }

        var report = _engine.BuildReport();
        ProducedCountText.Text = report.TotalProductsProduced.ToString();
        InProgressText.Text = report.ProductsInProgress.ToString();
        LineEfficiencyText.Text = $"%{report.LineEfficiencyPercent:0.0}";
        AvgCycleTimeText.Text = $"{report.AverageCycleTimeTicks:0.0} tick";

        if (_engine.CurrentTick == 0)
        {
            BottleneckBannerTitle.Text = "Darboğaz Analizi: Bekleniyor";
            BottleneckBannerSubtitle.Text = "Simülasyonu başlattığınızda tıkanıklık noktası burada vurgulanır.";
        }
        else
        {
            BottleneckBannerTitle.Text = $"Darboğaz: {report.BottleneckStationName}";
            BottleneckBannerSubtitle.Text = report.BottleneckReason;
        }
    }
}
