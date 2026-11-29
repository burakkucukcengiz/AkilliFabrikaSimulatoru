# Akıllı Fabrika ve Üretim Hattı Simülatörü

C# (.NET 8.0) ve Avalonia UI kullanılarak geliştirilmiş, hem **macOS** hem de **Windows** üzerinde doğrudan çalışabilen nesne yönelimli üretim hattı simülatörü.

## Özellikler
- **OOP Mimarisi (`AkilliFabrika.Core`)**: `Product`, `Station` (`Queue<Product>` tabanlı FIFO kuyruk), `SimulationEngine` ve `SimulationReport` sınıfları.
- **Canlı Görselleştirme (`AkilliFabrika.App`)**: İstasyonların anlık durumları (*Çalışıyor*, *Arızalı*, *Tıkalı*, *Boş*), ilerleme çubukları ve kuyrukta bekleyen ürün blokları.
- **Parametre Kontrolü**: Her istasyon için işlem süresi, arıza olasılığı (%) ve kuyruk kapasitesi canlı olarak değiştirilebilir.
- **Darboğaz (Bottleneck) Analizi**: Simülasyon sırasında ve sonunda en çok yığılma yaşanan istasyonu otomatik tespit eder ve detaylı performans raporu sunar.

## Kurulum ve Çalıştırma (macOS & Windows)

### Gereksinimler
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### Terminal Üzerinden Çalıştırma
```bash
git clone https://github.com/delilciyaavci/AkilliFabrikaSimulatoru.git
cd AkilliFabrikaSimulatoru

# Testleri çalıştır
dotnet test

# Masaüstü uygulamasını başlat
dotnet run --project src/AkilliFabrika.App
```

### Visual Studio 2022 (Windows) / JetBrains Rider
`AkilliFabrikaSimulatoru.sln` dosyasını açıp `AkilliFabrika.App` projesini başlangıç projesi olarak çalıştırabilirsiniz.
