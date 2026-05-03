# OBS (Öğrenci Bilgi Sistemi)

ASP.NET Core 8 ve MySQL (Pomelo) kullanan web uygulaması.

## Gereksinimler

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- MySQL 8.x

## Yerel kurulum

1. Depoyu klonlayın.
2. `OBS_App` içinde `appsettings.json` dosyasındaki `CHANGE_ME` değerlerini kendi ortamınıza göre düzenleyin **veya** (önerilen) kullanıcı gizlilerini kullanın:

```bash
cd OBS_App
dotnet user-secrets set "ConnectionStrings:mysql_connection" "server=localhost;port=3306;database=obs_app;user=root;password=SIZIN_SIFRENIZ"
dotnet user-secrets set "EmailSender:Host" "smtp.orneginiz.com"
dotnet user-secrets set "EmailSender:Port" "587"
dotnet user-secrets set "EmailSender:EnableSSL" "true"
dotnet user-secrets set "EmailSender:Username" "smtp_kullanici"
dotnet user-secrets set "EmailSender:Password" "smtp_sifre"
```

3. Veritabanı şeması uygulama ilk çalıştığında otomatik migrasyon ile oluşturulur; ardından demo roller, admin / öğretmen / öğrenci kullanıcıları, örnek fakülte–bölüm–ders ve öğretmen–öğrenci–ders ilişkileri eklenir.

```bash
dotnet run --project OBS_App
```

## Demo giriş

Giriş ekranı **e-posta** ile çalışır (kullanıcı adı değil).

| Rol        | E-posta                 | Şifre      |
|------------|-------------------------|------------|
| Admin      | `admin@demo.local`      | `Demo123!` |
| Öğretmen   | `ogretmen@demo.local`   | `Demo123!` |
| Öğrenci    | `ogrenci@demo.local`    | `Demo123!` |

Demo öğretmen ve öğrenci kayıtları aynı demo fakülte, bölüm ve `DEMO101` dersiyle ilişkilidir; öğrenci ders listesinde bu ders görünür.

Üretim ortamında bu hesapları devre dışı bırakın veya şifreleri değiştirin.

## Yapılandırma anahtarları

| Anahtar | Açıklama |
|--------|----------|
| `ConnectionStrings:mysql_connection` | MySQL bağlantı dizesi |
| `EmailSender:Host` | SMTP sunucusu |
| `EmailSender:Port` | SMTP portu (örn. 587) |
| `EmailSender:EnableSSL` | TLS kullanımı |
| `EmailSender:Username` / `Password` | SMTP kimlik bilgileri |

Şablon için [OBS_App/appsettings.Example.json](OBS_App/appsettings.Example.json) dosyasına bakın.

## Güvenlik notu (GitHub)

Bu repoya **gerçek** veritabanı veya SMTP şifresi commit etmeyin. Daha önce gerçek anahtarlar bir depoya veya geçmişe girdiyse, MySQL ve e-posta sağlayıcısı tarafında şifreleri **yenileyin (rotasyon)**.

## wwwroot görselleri

Kullanıcı yüklemeleri `wwwroot/img/` altında tutulur; bu yol `.gitignore` ile hariç tutulur. Repoda sabit demo görselleri için `wwwroot/img/sample/` kullanılabilir.
