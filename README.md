# Restoran Otomasyonu

Fırat Üniversitesi **Nesne Tabanlı Programlama** dersi dönem projesi.
Hazırlayan: **Melih Ahmet Kocaman** (250541088)

Küçük ve orta ölçekli bir restoranın günlük işlerini yöneten masaüstü uygulaması: menü ve kategori yönetimi,
masa planı, garson bazlı sipariş alma, hesap kapatma (nakit / kart, indirim, para üstü), raporlar ve
Google Gemini destekli doğal dille sipariş girişi.

## Özellikler

- **Menü yönetimi:** kategoriler ve ürünler; ürünler silinmek yerine pasif yapılır, böylece geçmiş siparişler bozulmaz.
- **Masa ve personel yönetimi:** bölüm, kapasite ve durum bilgisiyle masalar; görevleriyle personel.
- **Sipariş:** masaya sipariş açma, ürün ekleme/çıkarma, adet ve mutfak notu. Ürünün fiyatı sipariş anında kalemde saklanır.
- **Hesap kapatma:** yüzde indirim, nakit ve kartla parçalı ödeme, para üstü hesabı, fiş.
- **Raporlar:** günlük ciro ve en çok satan ürünler.
- **Yapay zekâ:** "masa 3'e 2 adana 1 ayran" gibi doğal dille sipariş girişi ve gün sonu satış özeti (Google Gemini).
- **Girdi doğrulama:** tüm varlık property'leri hatalı değeri reddeder ve anlaşılır Türkçe mesaj verir.

## Kullanılan teknolojiler

| Alan | Teknoloji |
|---|---|
| Dil / platform | C#, .NET 10, Windows Forms |
| Arayüz | DevExpress WinForms 26.1 |
| Veritabanı | SQL Server LocalDB |
| Veri erişimi | Entity Framework Core 10 (Code First, Fluent API, migration'lar) |
| Yapay zekâ | Google Gemini API (HttpClient + JSON) |
| Geliştirme ortamı | Visual Studio 2026 Community |

## Proje yapısı

Uygulama katmanlı mimariyle dört ayrı projeye bölünmüştür. Her katman yalnızca altındaki katmanları tanır.

```
RestoranOtomasyonu.sln
├── RestoranOtomasyonu.Entities     Varlık sınıfları, enum'lar, doğrulama
│   ├── Temel/                      VarlikTemel (soyut), IPasifYapilabilir, Dogrula
│   ├── Enumlar/                    MasaDurumu, SiparisDurumu, PersonelRolu
│   └── Odemeler/                   Odeme (soyut) → NakitOdeme, KartOdeme
├── RestoranOtomasyonu.DataAccess   EF Core DbContext, Fluent API, seed, migration'lar
│   ├── Ayarlar/                    appsettings.json'dan bağlantı dizesi okuma
│   ├── Yapilandirmalar/            IEntityTypeConfiguration sınıfları
│   ├── BaslangicVerisi/            Örnek menü, masa ve personel
│   └── Migrations/
├── RestoranOtomasyonu.Business     Servisler ve iş kuralları
└── RestoranOtomasyonu.WinUI        DevExpress formları (giriş noktası)
```

### Veritabanı tabloları ve ilişkiler

| İlişki | Tür | Silme davranışı |
|---|---|---|
| Kategoriler → Urunler | 1-N | Restrict |
| Masalar → Siparisler | 1-N | Restrict |
| Personeller → Siparisler | 1-N | Restrict |
| Siparisler → SiparisKalemleri | 1-N | Cascade |
| Urunler → SiparisKalemleri | 1-N | Restrict |
| Siparisler → Odemeler | 1-N | Cascade |

`Odemeler` tablosu kalıtımı **TPH (Table Per Hierarchy)** ile saklar: `NakitOdeme` ve `KartOdeme` aynı tablodadır,
`OdemeTuru` sütunu satırın hangi sınıfa ait olduğunu belirtir.

## Kurulum ve çalıştırma

### Gereksinimler

- Windows 10/11
- Visual Studio 2026 Community (".NET masaüstü geliştirme" iş yükü) ve .NET 10 SDK veya üstü
- SQL Server LocalDB (Visual Studio ile birlikte gelir; `sqllocaldb info` ile kontrol edilebilir)
- DevExpress WinForms 26.1 (30 günlük deneme sürümü yeterlidir)
- Google Gemini API anahtarı (yalnızca yapay zekâ özellikleri için)

### 1. DevExpress denemesini kurun

[devexpress.com](https://www.devexpress.com/products/try/) adresinden **Unified Installer**'ı indirip WinForms
bileşenlerini kurun. Kurulum, Visual Studio'ya `DevExpress 26.1 Local` adlı bir NuGet kaynağı ekler;
`dotnet nuget list source` komutuyla görülebilir.

### 2. Projeyi indirin

```powershell
git clone https://github.com/MelihAhmetKocaman/RestoranOtomasyonu.git
cd RestoranOtomasyonu
```

### 3. Bağlantı ayarını oluşturun

Bağlantı dizesi repoda tutulmaz. Örnek dosyayı kopyalayın, gerekirse sunucu adını değiştirin:

```powershell
Copy-Item RestoranOtomasyonu.WinUI\appsettings.example.json RestoranOtomasyonu.WinUI\appsettings.json
```

### 4. Veritabanını oluşturun

```powershell
dotnet tool install --global dotnet-ef
dotnet ef database update --project RestoranOtomasyonu.DataAccess --startup-project RestoranOtomasyonu.WinUI
```

Bu komut LocalDB üzerinde `RestoranOtomasyonuDb` veritabanını, tabloları ve örnek verileri
(5 kategori, 24 ürün, 12 masa, 3 personel) oluşturur.

### 5. Gemini API anahtarını tanımlayın

[aistudio.google.com](https://aistudio.google.com/apikey) adresinden ücretsiz bir anahtar alın ve kullanıcı ortam
değişkeni olarak kaydedin. Anahtar koda veya repoya yazılmaz.

```powershell
setx GEMINI_API_KEY "anahtarınız"
```

Komuttan sonra Visual Studio'yu yeniden açın. Anahtar tanımlı değilse uygulama çalışır, yalnızca yapay zekâ
özellikleri kullanıldığında uyarı verir.

### 6. Çalıştırın

`RestoranOtomasyonu.sln` dosyasını Visual Studio ile açın, `RestoranOtomasyonu.WinUI` projesini başlangıç projesi
yapıp **F5** ile çalıştırın. Komut satırından:

```powershell
dotnet run --project RestoranOtomasyonu.WinUI
```
