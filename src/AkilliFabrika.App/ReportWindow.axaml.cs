using System.Text;
using AkilliFabrika.Core.Models;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AkilliFabrika.App;

public partial class ReportWindow : Window
{
    private readonly string _plainTextReport = string.Empty;

    public ReportWindow()
    {
        InitializeComponent();
    }

    public ReportWindow(SimulationReport report) : this()
    {
        SummaryHeaderText.Text =
            $"Toplam Adım: {report.TotalTicks} | Giren: {report.TotalProductsEntered} | " +
            $"Üretilen: {report.TotalProductsProduced} | Ort. Çevrim: {report.AverageCycleTimeTicks} tick | " +
            $"Hat Verimliliği: %{report.LineEfficiencyPercent:0.0}";

        BottleneckTitleText.Text = $"Tespit Edilen Darboğaz: {report.BottleneckStationName}";
        BottleneckReasonText.Text = report.BottleneckReason;

        var sb = new StringBuilder();
        sb.AppendLine($"{"İstasyon",-26} {"İşlenen",8} {"Verim%",8} {"Arıza%",8} {"Tıkalı%",8} {"Ort.Kuy",8} {"MaksKuy",8}");
        sb.AppendLine(new string('-', 82));

        foreach (var s in report.StationReports)
        {
            sb.AppendLine(
                $"{s.StationName,-26} {s.ProcessedCount,8} {s.EfficiencyPercent,7:0.0}% {s.FaultRatePercent,7:0.0}% " +
                $"{s.BlockedRatePercent,7:0.0}% {s.AverageQueueLength,8:0.00} {s.MaxQueueLength,8}");
        }

        _plainTextReport = sb.ToString();
        ReportTextBox.Text = _plainTextReport;
    }

    private async void CopyReport_Click(object? sender, RoutedEventArgs e)
    {
        if (Clipboard != null)
        {
            await Clipboard.SetTextAsync(_plainTextReport);
        }
    }

    private void Close_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}
