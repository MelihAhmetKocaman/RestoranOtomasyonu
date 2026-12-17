using DevExpress.XtraEditors;

namespace RestoranOtomasyonu.WinUI.Moduller;

/// <summary>
/// Ana formun içerik alanında gösterilen tüm ekranların (modüllerin) soyut taban sınıfı.
/// Ana form modülleri bu tip üzerinden tanır; hangi modül açık olursa olsun "Yenile" düğmesi
/// aynı Yenile() çağrısıyla çalışır (çok biçimlilik).
/// </summary>
public abstract class ModulTemel : XtraUserControl
{
    /// <summary>Modülü içerik alanını dolduracak şekilde hazırlar.</summary>
    protected ModulTemel()
    {
        Dock = DockStyle.Fill;
        Padding = new Padding(16);
    }

    /// <summary>Pencere başlığında ve durum çubuğunda görünen modül adı.</summary>
    public abstract string Baslik { get; }

    /// <summary>Modülün verilerini veritabanından yeniden yükler.</summary>
    public abstract void Yenile();

    /// <summary>Ana formun durum çubuğuna mesaj yazar.</summary>
    protected void DurumYaz(string mesaj) => (FindForm() as AnaForm)?.DurumYaz(mesaj);
}
