namespace AkilliFabrika.Core.Models;

/// <summary>
/// Üretim hattındaki bir istasyonun (makinenin) anlık çalışma durumu.
/// </summary>
public enum StationStatus
{
    Idle,       // Boş (Gri)
    Working,    // Çalışıyor (Yeşil)
    Faulted,    // Arızalı (Kırmızı)
    Blocked     // Çıkış kuyruğu dolu olduğu için bekliyor (Turuncu)
}
