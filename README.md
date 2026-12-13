# Alacak Takip

Küçük işletmeler için müşteri, alacak ve tahsilat takip uygulaması.
ASP.NET Core 8 Web API + Entity Framework Core + PostgreSQL ile yazılmış, arayüzü JavaScript ve Bootstrap ile hazırlanmıştır.

![Alacak Takip ekran görüntüsü](docs/ekran-goruntusu.png)

> Ekran görüntüsündeki müşteri ve tutarlar tanıtım için uydurulmuş örnek verilerdir.

## Özellikler

- **Müşteriler:** ekleme, listeleme, silme (alacağı olan müşteri silinemez)
- **Alacaklar:** müşteriye vadeli alacak yazma, silme, açıklamada anlık arama
- **Tahsilatlar:** alacağa ödeme alma (kalan borçtan fazla tahsilat yapılamaz), silme
- **Özet:** toplam alacak, tahsil edilen, kalan ve vadesi geçmiş tutar

## Teknolojiler

| Katman | Kullanılan |
|---|---|
| API | ASP.NET Core 8 Web API, Controller'lar, DTO ve validation |
| Veritabanı | PostgreSQL, Entity Framework Core 8 (Npgsql), migration'lar |
| Arayüz | HTML, JavaScript (`fetch`), Bootstrap 5 |
| Güvenlik | Veritabanı şifresi kodda değil, .NET User Secrets'ta |

## API Uçları

| Metot | Adres | Açıklama |
|---|---|---|
| GET | `/api/musteriler` | Müşteri listesi |
| POST | `/api/musteriler` | Müşteri ekle |
| PUT | `/api/musteriler/{id}` | Müşteri güncelle |
| DELETE | `/api/musteriler/{id}` | Müşteri sil |
| GET | `/api/alacaklar` | Alacaklar (müşteri adı, ödenen, kalan ve tahsilatlarıyla) |
| GET | `/api/alacaklar/{id}` | Tek alacak |
| POST | `/api/alacaklar` | Alacak ekle |
| PUT | `/api/alacaklar/{id}` | Alacak güncelle |
| DELETE | `/api/alacaklar/{id}` | Alacak sil |
| POST | `/api/alacaklar/{id}/tahsilatlar` | Tahsilat al |
| DELETE | `/api/alacaklar/tahsilatlar/{id}` | Tahsilat sil |
| GET | `/api/ozet` | Özet rakamlar |

## Çalıştırma

1. PostgreSQL kurulu ve çalışır durumda olmalı.
2. Proje klasöründe veritabanı bağlantısını User Secrets'a kaydedin (şifre kodda tutulmaz):
   ```
   cd AlacakTakip1
   dotnet user-secrets set "ConnectionStrings:Varsayilan" "Host=localhost;Port=5432;Database=alacaktakip;Username=postgres;Password=SIFRENIZ"
   ```
3. Veritabanını oluşturun:
   ```
   dotnet ef database update
   ```
4. Çalıştırın ve tarayıcıda açın:
   ```
   dotnet run
   ```
   Adres: http://localhost:5086

## Proje Yapısı

```
AlacakTakip1/
├── Controllers/   MusterilerController, AlacaklarController, OzetController
├── Data/          AppDbContext
├── Dtos/          Kayıt ve cevap DTO'ları
├── Migrations/    EF Core migration'ları
├── Models/        Musteri, Alacak, Tahsilat
└── wwwroot/       index.html, js/app.js
```

## Bu proje nasıl yazıldı?

Bu bir öğrenme projesidir ve yapay zekâ desteğiyle yazılmıştır:

1. Önce yapay zekâya (Claude) projenin satır satır açıklamalı örnek bir sürümünü hazırlattım; kodu okuyarak ve anlatım videosunu izleyerek öğrendim.
2. Sonra Visual Studio'da boş bir projeden başlayıp uygulamayı adım adım yeniden yazdım; örnek proje "cevap anahtarı" olarak yanımdaydı.
3. Modelleri, veritabanı bağlantısını, migration'ları ve müşteri API'sini kendim yazdım.
4. Tahsilat ekleme ve özet hesapları gibi zorlandığım yerlerde kodu yapay zekâ yazdı veya tamamladı; ben inceleyip nasıl çalıştığını öğrendim.
5. Arayüzün HTML iskeletini yapay zekâ hazırladı; JavaScript fonksiyonlarını verilen şablonlara bakarak ben yazdım, hatalarımı yapay zekâ kontrol etti ve birlikte düzelttik.
6. Müşteriye "Adres" alanını ve alacak arama kutusunu tarif edilen adımları izleyerek kendim ekledim.

## Sıradaki adımlar

- Müşteri detay sayfası (tüm alacaklar ve ödeme geçmişi)
- Listelerde sayfalama
- Servis katmanı, kullanıcı girişi (JWT) ve birim testler
