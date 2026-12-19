; Restoran Otomasyonu - Inno Setup kurulum betiği
; Derleme: önce Setup\KurulumOlustur.ps1 çalıştırılır (dotnet publish + ISCC).
; Elle derlemek için: ISCC.exe Setup\RestoranOtomasyonu.iss
; Kurulum dosyası Setup\Cikti klasörüne yazılır; bu klasör repoya konmaz, GitHub Release'e yüklenir.

#ifndef Surum
  #define Surum "1.0.0"
#endif
#define UygulamaAdi "Restoran Otomasyonu"
#define ExeAdi "RestoranOtomasyonu.exe"
#define Gelistirici "Melih Ahmet KOCAMAN"
#define KaynakKlasor "..\publish\win-x64"

[Setup]
AppId={{6B1F2C3A-8E4D-4F7B-9C2E-3D5A7B9E1F20}
AppName={#UygulamaAdi}
AppVersion={#Surum}
AppVerName={#UygulamaAdi} {#Surum}
AppPublisher={#Gelistirici}
AppPublisherURL=https://github.com/MelihAhmetKocaman/RestoranOtomasyonu
AppSupportURL=https://github.com/MelihAhmetKocaman/RestoranOtomasyonu/issues
AppCopyright=© 2026 {#Gelistirici}
VersionInfoVersion={#Surum}
VersionInfoDescription={#UygulamaAdi} Kurulumu
DefaultDirName={autopf}\{#UygulamaAdi}
DefaultGroupName={#UygulamaAdi}
DisableProgramGroupPage=yes
; Yönetici izni gerekmez; kullanıcı isterse tüm kullanıcılar için kurmayı seçebilir.
PrivilegesRequired=lowest
PrivilegesRequiredOverridesAllowed=dialog
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0
OutputDir=Cikti
OutputBaseFilename=RestoranOtomasyonu-Kurulum-{#Surum}
SetupIconFile=..\RestoranOtomasyonu.WinUI\uygulama.ico
UninstallDisplayIcon={app}\{#ExeAdi}
UninstallDisplayName={#UygulamaAdi}
Compression=lzma2/max
SolidCompression=yes
WizardStyle=modern
InfoBeforeFile=KurulumOncesi.txt
InfoAfterFile=KurulumSonrasi.txt
; Uygulama açıkken kurulum/kaldırma yapılmasın (Program.TekKopyaAdi ile aynı ad).
AppMutex=RestoranOtomasyonu.TekKopya

[Languages]
Name: "turkish"; MessagesFile: "compiler:Languages\Turkish.isl"

[Tasks]
Name: "masaustu"; Description: "Masaüstüne kısayol oluştur"; GroupDescription: "Ek simgeler:"

[Files]
; appsettings.json geliştiricinin kendi ayarıdır, kuruluma girmez. Uygulama bu durumda
; appsettings.example.json içindeki LocalDB bağlantısını kullanır.
Source: "{#KaynakKlasor}\*"; DestDir: "{app}"; Excludes: "appsettings.json,*.pdb"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\{#UygulamaAdi}"; Filename: "{app}\{#ExeAdi}"
Name: "{group}\{#UygulamaAdi} Kaldır"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#UygulamaAdi}"; Filename: "{app}\{#ExeAdi}"; Tasks: masaustu

[Run]
Filename: "{app}\{#ExeAdi}"; Description: "{#UygulamaAdi} uygulamasını şimdi başlat"; Flags: nowait postinstall skipifsilent

[Code]
const
  LocalDbAnahtari = 'SOFTWARE\Microsoft\Microsoft SQL Server Local DB\Installed Versions';

{ Uygulama verileri SQL Server LocalDB'de tutulur. Kurulu değilse kullanıcı uyarılır;
  kurulum yine de devam edebilir (LocalDB sonradan kurulabilir). }
function LocalDbKuruluMu: Boolean;
var
  Surumler: TArrayOfString;
begin
  Result := RegGetSubkeyNames(HKLM64, LocalDbAnahtari, Surumler) and (GetArrayLength(Surumler) > 0);
  if not Result then
    Result := RegGetSubkeyNames(HKLM32, LocalDbAnahtari, Surumler) and (GetArrayLength(Surumler) > 0);
end;

function InitializeSetup: Boolean;
begin
  Result := True;
  if not LocalDbKuruluMu then
    Result := MsgBox('Bu bilgisayarda SQL Server Express LocalDB bulunamadı.' + #13#10#13#10 +
      'Restoran Otomasyonu verilerini LocalDB üzerinde saklar. Kurulumdan sonra LocalDB''yi ' +
      'Microsoft''un sitesinden (SQL Server Express kurulumu > LocalDB) kurmanız gerekir.' + #13#10#13#10 +
      'Kuruluma yine de devam edilsin mi?', mbConfirmation, MB_YESNO) = IDYES;
end;
