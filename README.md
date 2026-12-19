# Restoran Otomasyonu

Fırat Üniversitesi **Nesne Tabanlı Programlama** dersi dönem projesi.
Hazırlayan: **Melih Ahmet Kocaman** (250541088)

Küçük ve orta ölçekli bir restoranın günlük işlerini yöneten masaüstü uygulaması: menü ve kategori yönetimi,
masa planı, garson bazlı sipariş alma, hesap kapatma (nakit / kart, indirim, para üstü), raporlar ve
Google Gemini destekli doğal dille sipariş girişi.

**İndir:** hazır kurulum dosyası (`RestoranOtomasyonu-Kurulum-1.0.0.exe`) projenin
[Releases](https://github.com/MelihAhmetKocaman/RestoranOtomasyonu/releases) sayfasındadır. Kurulum adımları
[aşağıda](#kurulum-dosyasıyla-önerilen) anlatılmıştır.

![Masa planı](docs/screenshots/02-masa-plani.png)

## Özellikler

- **Menü yönetimi:** kategoriler ve ürünler; ürünler silinmek yerine pasif yapılır, böylece geçmiş siparişler bozulmaz.
- **Masa ve personel yönetimi:** bölüm, kapasite ve durum bilgisiyle masalar; görevleriyle personel.
- **Sipariş:** masaya sipariş açma, ürün ekleme/çıkarma, adet ve mutfak notu. Ürünün fiyatı sipariş anında kalemde saklanır.
- **Hesap kapatma:** yüzde indirim, nakit ve kartla parçalı ödeme, para üstü hesabı, fiş.
- **Raporlar:** seçilen tarih aralığında ciro, sipariş sayısı, ortalama hesap, indirim ve iptaller; günlük (tek günde
  saatlik) ciro ve en çok satan 10 ürün grafikleri; ürün, gün, ödeme türü, garson ve saat tabloları.
  Rapor **Excel'e** (her tablo ayrı sayfada) ve grafikleriyle birlikte **PDF'e** aktarılır.
- **Yapay zekâ (Google Gemini):** "masa 3'e 2 adana 1 ayran" gibi doğal dille yazılan sipariş menüdeki ürünlere
  eşlenir, kullanıcı onaylayınca masaya eklenir; gün sonunda satışlar yorumlanıp öneriler verilir.
- **Girdi doğrulama:** tüm varlık property'leri hatalı değeri reddeder ve anlaşılır Türkçe mesaj verir.
  Düzenleme pencerelerinde hatalı alan `DXErrorProvider` ile işaretlenir, tüm hatalar tek mesajda listelenir.
- **Hata yönetimi:** kullanıcı her zaman anlaşılır bir Türkçe mesaj görür; veritabanı ve beklenmeyen hataların teknik
  ayrıntısı `%LocalAppData%\RestoranOtomasyonu\Gunluk` klasöründeki günlük dosyasına yazılır (30 günden eskiler silinir).
  Uygulama aynı anda yalnızca bir kez açılabilir.
- **PDF çıktıları:** fiş (A5) ve satış raporu (A4, grafik ve tablolarla) PDF olarak kaydedilir.
- **Türkçe arayüz:** DevExpress'in kendi metinleri de (mesaj kutusu düğmeleri, grid menüleri, arama ve filtre) Türkçedir.
- **Kurulum dosyası:** Inno Setup ile hazırlanmış Türkçe kurulum sihirbazı; .NET kurulu olmayan bilgisayarda da çalışır.

## Ekranlar

| Ekran | Ne yapılır |
|---|---|
| Ana Sayfa | Boş/dolu/rezerve masa sayısı, açık siparişler ve tutarı, satıştaki ürün sayısı |
| Kategoriler | Kategori ekleme, düzenleme, menü sırası; içinde ürün olan kategori silinmez, pasif yapılır |
| Menü | Kategoriye göre gruplu ürün listesi, arama; ürün ekleme, düzenleme, satıştan kaldırma |
| Masalar | Masa numarası, kapasite, bölüm; renkli durum sütunu ve rezervasyon |
| Personel | Ad, soyad, telefon, görev (garson, kasiyer, yönetici); son aktif yönetici korunur |
| Masa Planı | Bölümlere (Salon, Bahçe, Teras) göre gruplanmış renkli masa kutucukları (DevExpress TileControl): boş yeşil, dolu kırmızı, rezerve sarı. Dolu masada hesap tutarı, garson ve kaç dakikadır açık olduğu yazar. Masaya tıklanınca sipariş ekranı açılır |
| Sipariş ekranı | Solda kategoriye göre gruplu, aranabilir menü; sağda adisyon. Adet ve mutfak notuyla ürün ekleme, +1/−1, not yazma, çıkarma, garson ve sipariş notu, masa değiştirme, iptal. Boş masada ilk ürün eklenince sipariş açılır |
| Hesap kapatma | Yüzde indirim, nakit ya da kart (son 4 hane, taksit), yazarken güncellenen para üstü, parçalı ödeme (ör. yarısı nakit yarısı kart) |
| Fiş | Kalem notları ve birim fiyatlarıyla fiş; `.txt` veya PDF olarak kaydetme (Belgeler\RestoranOtomasyonu\Fisler) |
| Açık Siparişler | Tüm açık hesaplar: masa, garson, açılış saati, süre, tutar, ödenen, kalan ve alt toplamlar; 90 dakikayı geçen siparişler kırmızı. Buradan sipariş açma, hesap kapatma ve iptal |
| Satış Raporları | Başlangıç/bitiş tarihi ya da Bugün, Dün, Bu hafta, Bu ay düğmeleri; özet kartları, ciro ve en çok satanlar grafikleri (DevExpress ChartControl), alt sekmelerde tablolar; Excel ve PDF'e aktarma (Belgeler\RestoranOtomasyonu\Raporlar) |
| Yapay Zekâ Asistanı | **Doğal dille sipariş:** metin yazılır, Gemini önerisi tabloda gösterilir (ürün, adet, not, metindeki ifade, menüde bulunamayanlar); masa ve garson değiştirilebilir, yanlış satır çıkarılabilir, onaydan sonra siparişe eklenir. **Gün sonu özeti:** seçilen günün satışları yorumlanır, öne çıkanlar ve öneriler yazılır |
| Hakkında | Sürüm, geliştirici, kullanılan teknolojiler; veritabanı, çıktı ve hata günlüğü klasörleri; Gemini anahtarının tanımlı olup olmadığı |

Sipariş ekranında kısayollar: **F2** ürün arama, **Enter** veya çift tık ürünü ekler, adisyonda **+ / −** adet,
**Delete** kalemi çıkarır, **F9** hesap penceresini açar.

Tüm tanım ekranlarında: üstte **Yeni / Düzenle / Sil / Pasif yap** düğmeleri, anlık arama kutusu,
"Pasif kayıtları göster" seçeneği; satıra çift tıklama veya Enter ile düzenleme, Delete ile silme.
Pasif kayıtlar gri görünür. Silme her zaman onay sorusuyla yapılır.

### Ekran görüntüleri

| | |
|---|---|
| ![Ana sayfa](docs/screenshots/01-ana-sayfa.png) Ana sayfa | ![Sipariş ekranı](docs/screenshots/03-siparis-ekrani.png) Sipariş ekranı |
| ![Hesap kapatma](docs/screenshots/04-hesap-kapatma.png) Hesap kapatma | ![Fiş](docs/screenshots/05-fis.png) Fiş |
| ![Açık siparişler](docs/screenshots/06-acik-siparisler.png) Açık siparişler | ![Menü](docs/screenshots/09-menu.png) Menü |
| ![Doğrulama mesajı](docs/screenshots/11-dogrulama-mesaji.png) Doğrulama mesajı | ![İşaretli alanlar](docs/screenshots/12-dogrulama-alanlar.png) Hatalı alanlar `DXErrorProvider` ile işaretlenir |
| ![Satış raporları](docs/screenshots/17-satis-raporlari.png) Satış raporları | ![Yapay zekâ asistanı](docs/screenshots/18-yapay-zeka-asistani.png) Yapay zekâ asistanı |
| ![Rapor PDF](docs/screenshots/cikti-rapor-pdf-1.png) Rapor PDF çıktısı | ![Fiş PDF](docs/screenshots/cikti-fis-pdf-1.png) Fiş PDF çıktısı |

Diğer ekranlar (kategoriler, masalar, personel, düzenleme pencereleri, Hakkında) `docs/screenshots` klasöründedir.

### Arayüzde kullanılan OOP yapıları

- `ModulTemel` (soyut): ana formun her ekranı aynı `Yenile()` çağrısıyla yeniler (çok biçimlilik).
- `TanimModulTemel<TSatir>` (soyut, generic): araç çubuğu, arama, onay ve hata yönetimi bir kez yazılır;
  her ekran yalnızca hangi servisi çağıracağını söyler. Grid satırları `ListeSatiri` kaydından türetilir.
- `DuzenlemeFormuTemel<T>` (soyut, generic, `where T : VarlikTemel`): LayoutControl düzeni, Kaydet/Vazgeç ve
  doğrulama akışı ortaktır (şablon metot); alt sınıflar `AlanlariOlustur`, `Doldur`, `FormdanOku`,
  `ServiseKaydet` metotlarını uygular.
- `SiparisFormu` **partial** sınıftır: hesap bölümü ayrı dosyadadır (`SiparisFormu.Hesap.cs`) ve ana dosyaya
  partial metotlarla bağlanır.
- Hesap penceresi nakit ve kart ödemesini soyut `Odeme` tipiyle aynı servis metoduna gönderir; fişteki ödeme
  satırını her alt sınıf kendi `FisSatiri()` metoduyla yazar (çok biçimlilik). Rapor servisi de ödemeleri
  `OdemeTuruAdi` özelliğiyle gruplar; yeni bir ödeme türü eklense rapor kodu değişmez.
- `IYapayZekaServisi` (arayüz): asistan yalnızca bu arayüzü tanır. `GeminiServisi` onu uygular; testlerde aynı
  arayüzü uygulayan sahte bir servis verilerek internet olmadan denenebilir.
- `AsistanServisi` ve `AsistanModulu` **partial** sınıflardır: doğal dille sipariş ve gün sonu özeti ayrı dosyalardadır.
- Rapor satırları (`GunlukCiro`, `UrunSatisi` ...) değişmez **record** tiplerdir; Excel çıktısı tek bir generic
  `Sayfa<T>` metoduyla her tablo türünü yazar.
- Yapay zekâ istekleri `async/await` ile yapılır; istek sürerken ekran donmaz, düğmeler kilitlenir.

## Kullanılan teknolojiler

| Alan | Teknoloji |
|---|---|
| Dil / platform | C#, .NET 10, Windows Forms |
| Arayüz | DevExpress WinForms 26.1 (Ribbon, Grid, Layout, TileControl, ChartControl) |
| Çıktılar | DevExpress Printing (PDF fiş ve rapor), DevExpress XlExport (Excel raporu) |
| Veritabanı | SQL Server LocalDB |
| Veri erişimi | Entity Framework Core 10 (Code First, Fluent API, migration'lar) |
| Yapay zekâ | Google Gemini API (HttpClient + JSON) |
| Geliştirme ortamı | Visual Studio 2026 Community |
| Kurulum | Inno Setup 6 (self-contained win-x64 yayın) |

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
│   ├── Depolar/                    IDepo<T> (generic arayüz) ve EfDepo<T>
│   ├── Yapilandirmalar/            IEntityTypeConfiguration sınıfları
│   ├── BaslangicVerisi/            Örnek menü, masa ve personel
│   └── Migrations/
├── RestoranOtomasyonu.Business     Servisler ve iş kuralları
│   ├── Istisnalar/                 RestoranException (soyut) ve türevleri, HataCevirici
│   ├── Servisler/                  ServisTemel (soyut), Menu, Masa, Personel, Siparis, Rapor, Veritabani servisleri
│   ├── Raporlar/                   Rapor satırı record'ları ve RaporOzeti
│   └── YapayZeka/                  IYapayZekaServisi, GeminiServisi (HttpClient + JSON), AsistanServisi,
│                                   SiparisOnerisi
└── RestoranOtomasyonu.WinUI        DevExpress arayüzü (giriş noktası)
    ├── AnaForm.cs                  Ribbon menülü ana pencere, modüller arası geçiş
    ├── Moduller/                   ModulTemel (soyut), TanimModulTemel<T> (soyut, generic) ve ekranlar:
    │                               Giriş, Masa Planı, Açık Siparişler, Kategori, Menü, Masa, Personel,
    │                               Satış Raporları, Yapay Zekâ Asistanı
    ├── Formlar/                    DuzenlemeFormuTemel<T> (soyut, generic), ekleme/düzenleme pencereleri,
    │                               Sipariş, Hesap, Fiş ve Hakkında pencereleri
    ├── Yardimcilar/                Mesaj kutuları, hata günlüğü, DevExpress Türkçe metinleri, ikonlar,
    │                               Türkçe enum metinleri, fiş çıktısı (.txt/PDF), rapor çıktısı (Excel/PDF)
    └── Properties/PublishProfiles/ Kurulum için self-contained win-x64 yayın ayarı
Setup/                              Inno Setup betiği (RestoranOtomasyonu.iss), kurulum bilgi metinleri ve
                                    kurulum dosyasını üreten KurulumOlustur.ps1
docs/screenshots/                   Ekran görüntüleri (kurulum/ alt klasöründe kurulum adımları)
```

### Katmanlar arası akış ve hata yönetimi

- Arayüz yalnızca servisleri çağırır; servisler veritabanına `IDepo<T>` üzerinden ulaşır.
- Her servis metodu `ServisTemel.Calistir` içinde, kısa ömürlü bir `DbContext` ile ve `try/catch` altında çalışır.
- EF Core ve SQL Server hataları `HataCevirici` ile anlamlı mesajlı istisnalara çevrilir:
  `IsKuraliException` (kural ihlali), `DogrulamaException` (geçersiz girdi),
  `KayitBulunamadiException`, `VeritabaniException` (bağlantı/kayıt hatası), `YapayZekaException`
  (anahtar yok, internet yok, kota doldu, model cevabı anlaşılamadı).
- Arayüz bu mesajları `XtraMessageBox` ile gösterir; yakalanmayan hatalar da uygulamayı kapatmadan mesaj olarak gösterilir.
- Veritabanı ve beklenmeyen hataların iç istisnaları ve yığın izi `HataGunlugu` ile günlük dosyasına yazılır;
  mesajda dosyanın yeri belirtilir. Kullanıcının düzeltebileceği uyarılar (doğrulama, iş kuralı) günlüğe yazılmaz.
  Örnek: LocalDB'ye ulaşılamadığında uygulama açılmaz, nedenini ve günlüğün yerini söyler:

  ![Veritabanı hatası](docs/screenshots/20-veritabani-hatasi.png)
- Siparişlerde kullanılmış kategori, ürün, masa ve personel silinmez, pasif yapılır (`SilmeSonucu.PasifYapildi`).

### Başlıca iş kuralları

- Aynı adla iki kategori, aynı kategoride aynı adla iki ürün, aynı numaralı iki masa açılamaz.
- Dolu masaya ikinci sipariş açılamaz; dolu masa silinemez ya da pasif yapılamaz.
- Pasif ürün veya pasif kategorideki ürün siparişe eklenemez.
- Boş sipariş kapatılamaz; ödeme kalan tutarı aşamaz; nakit ödemede alınan para tutardan az olamaz.
- Ödeme alınmış sipariş iptal edilemez; tamamı ödenen sipariş kapanır ve masa boşalır.
- Kısmen ödenmiş hesapta adet azaltma ya da indirim, hesabı alınan ödemelerin altına düşüremez.
- Sipariş yalnızca boş ya da rezerve, aktif bir masaya taşınabilir; garson olarak yalnızca aktif personel atanabilir.
- Hiç ürün eklenmeden kapatılan sipariş ekranındaki boş sipariş otomatik iptal edilir, masa dolu görünmez.
- Sistemde en az bir aktif yönetici bulunmalıdır.
- Yapay zekâ yalnızca öneri yapar: modelin döndürdüğü ürün kimlikleri menüyle, masa numarası masalarla tekrar
  karşılaştırılır, adetler 1-99 arasına çekilir; kullanıcı onaylamadan hiçbir şey kaydedilmez. Öneri tek kayıtta
  eklenir; bir ürün eklenemezse hiçbiri eklenmez.
- Raporlarda yalnızca hesabı kapanmış siparişler kapanış tarihine göre sayılır; bir rapor en fazla 366 gün kapsar.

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

### Kurulum dosyasıyla (önerilen)

Gereksinimler: Windows 10/11 (64 bit) ve SQL Server Express LocalDB. .NET kurulu olması gerekmez; çalışma zamanı
uygulamayla birlikte gelir. Visual Studio kurulu bilgisayarlarda LocalDB genellikle hazırdır
(`sqllocaldb info` komutuyla kontrol edilebilir).

1. [Releases](https://github.com/MelihAhmetKocaman/RestoranOtomasyonu/releases) sayfasından
   `RestoranOtomasyonu-Kurulum-1.0.0.exe` dosyasını indirip çalıştırın.
2. "Yalnızca geçerli kullanıcı için kurulsun" seçeneği yönetici izni istemez.
3. Bilgiler sayfasını okuyup **Sonraki**, kurulum klasörünü onaylayıp **Sonraki**, isterseniz masaüstü kısayolunu
   seçip **Sonraki** ve **Kur** düğmelerine tıklayın. LocalDB bulunamazsa kurulum sizi uyarır.
4. Kurulum sonrası bilgiler sayfasında ilk açılış ve Gemini anahtarı anlatılır. **Bitti** ile uygulama başlar;
   ilk açılışta veritabanı ve örnek veriler otomatik oluşturulur.

| | | |
|---|---|---|
| ![Kurulum kipi](docs/screenshots/kurulum/01-kurulum-kipi.png) | ![Bilgiler](docs/screenshots/kurulum/02-bilgi.png) | ![Kurulum klasörü](docs/screenshots/kurulum/03-hedef-klasor.png) |
| ![Ek işlemler](docs/screenshots/kurulum/04-ek-islemler.png) | ![Kurulmaya hazır](docs/screenshots/kurulum/05-kurulmaya-hazir.png) | ![Kuruluyor](docs/screenshots/kurulum/06-kuruluyor.png) |
| ![Kurulum sonrası bilgiler](docs/screenshots/kurulum/07-kurulum-sonrasi-bilgi.png) | ![Tamamlandı](docs/screenshots/kurulum/08-tamamlandi.png) | ![İlk açılış](docs/screenshots/kurulum/09-ilk-acilis.png) |

Uygulama Denetim Masası > Programlar bölümünden kaldırılabilir. Kaldırma veritabanını silmez.

### Kaynak koddan çalıştırma

#### Gereksinimler

- Windows 10/11
- Visual Studio 2026 Community (".NET masaüstü geliştirme" iş yükü) ve .NET 10 SDK veya üstü
- SQL Server LocalDB (Visual Studio ile birlikte gelir; `sqllocaldb info` ile kontrol edilebilir)
- DevExpress WinForms 26.1 (30 günlük deneme sürümü yeterlidir)
- Google Gemini API anahtarı (yalnızca yapay zekâ özellikleri için)

#### 1. DevExpress denemesini kurun

[devexpress.com](https://www.devexpress.com/products/try/) adresinden **Unified Installer**'ı indirip WinForms
bileşenlerini kurun. Kurulum, Visual Studio'ya `DevExpress 26.1 Local` adlı bir NuGet kaynağı ekler;
`dotnet nuget list source` komutuyla görülebilir.

#### 2. Projeyi indirin

```powershell
git clone https://github.com/MelihAhmetKocaman/RestoranOtomasyonu.git
cd RestoranOtomasyonu
```

#### 3. Bağlantı ayarını oluşturun

Bağlantı dizesi repoda tutulmaz. Örnek dosyayı kopyalayın, gerekirse sunucu adını değiştirin:

```powershell
Copy-Item RestoranOtomasyonu.WinUI\appsettings.example.json RestoranOtomasyonu.WinUI\appsettings.json
```

#### 4. Veritabanı

Uygulama ilk açılışta bekleyen migration'ları kendisi uygular; LocalDB üzerinde `RestoranOtomasyonuDb`
veritabanı, tablolar ve örnek veriler (5 kategori, 24 ürün, 12 masa, 3 personel) otomatik oluşur.
İsterseniz aynı işi komut satırından da yapabilirsiniz:

```powershell
dotnet tool install --global dotnet-ef
dotnet ef database update --project RestoranOtomasyonu.DataAccess --startup-project RestoranOtomasyonu.WinUI
```

Veritabanına bağlanılamazsa uygulama açılış ekranından sonra nedenini bildiren bir mesaj gösterir.

#### 5. Gemini API anahtarını tanımlayın

[aistudio.google.com](https://aistudio.google.com/apikey) adresinden ücretsiz bir anahtar alın ve kullanıcı ortam
değişkeni olarak kaydedin. Anahtar koda veya repoya yazılmaz.

```powershell
setx GEMINI_API_KEY "anahtarınız"
```

Anahtar tanımlı değilse uygulama çalışır; Yapay Zekâ Asistanı ekranı ne yapılması gerektiğini yazar.
Varsayılan model `gemini-flash-latest`'tir; başka bir model için isteğe bağlı `GEMINI_MODEL` ortam değişkeni
tanımlanabilir. Google bazı projelerde ücretsiz kullanımı kapatır; bu durumda uygulama "faturalandırmayı açın ya da
başka bir hesapla anahtar alın" uyarısı verir.

#### 6. Çalıştırın

`RestoranOtomasyonu.sln` dosyasını Visual Studio ile açın, `RestoranOtomasyonu.WinUI` projesini başlangıç projesi
yapıp **F5** ile çalıştırın. Komut satırından:

```powershell
dotnet run --project RestoranOtomasyonu.WinUI
```

Uygulamanın exe dosyasının adı `RestoranOtomasyonu.exe`'dir.

#### 7. Kurulum dosyasını oluşturun (isteğe bağlı)

[Inno Setup 6](https://jrsoftware.org/isinfo.php) kuruluyken repo kökünden şu komut uygulamayı self-contained
olarak yayınlar (`publish\win-x64`) ve `Setup\Cikti\RestoranOtomasyonu-Kurulum-<sürüm>.exe` dosyasını üretir.
Sürüm numarası `RestoranOtomasyonu.WinUI.csproj` içindeki `Version` değerinden okunur.

```powershell
winget install --id JRSoftware.InnoSetup -e
powershell -ExecutionPolicy Bypass -File Setup\KurulumOlustur.ps1
```
