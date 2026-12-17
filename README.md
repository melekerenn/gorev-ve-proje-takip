# TaskFlow | Görev ve Proje Takip Uygulaması

## Öğrenci Bilgileri

| Bilgi | Açıklama |
|---|---|
| Ad Soyad | Melek Eren |
| Öğrenci Numarası | 251109005 |
| GitHub | melekerenn |
| Üniversite | Karamanoğlu Mehmetbey Üniversitesi |
| Bölüm | Yazılım Geliştirme |
| Ders | C# Nesne Yönelimli Programlama |
| Proje Türü | Bireysel |

## Projenin Amacı

TaskFlow, yazılım ekiplerinin projelerini, görevlerini
ve çalışanlarını yönetebilmesi için geliştirilmiş
bir görev ve proje takip uygulamasıdır.

Proje, nesne yönelimli programlama prensiplerini
uygulamak amacıyla hazırlanmıştır.

Konsol ve web arayüzleri aynı ortak sınıfları
ve iş kurallarını kullanmaktadır.

## Projenin Özellikleri

- Çalışan ekleme ve arama
- Görev, hata kaydı ve araştırma oluşturma
- Çalışanlara görev atama
- Görevleri tamamlama
- Web üzerinden görev düzenleme ve silme
- Görev silmeden önce kullanıcı onayı
- Görev düzenlerken otomatik teslim tarihi güncelleme
- Otomatik teslim tarihi hesaplama
- Geciken görevleri raporlama
- Çalışan başına en fazla 5 aktif görev kontrolü
- Web üzerinden proje ekleme, düzenleme ve silme
- Proje ilerleme yüzdesi hesaplama
- JSON ile kalıcı veri kaydetme ve yükleme
- Geçersiz işlemlerde hata yönetimi
- Modern ve responsive web arayüzü

## Kullanılan Teknolojiler

- C#
- .NET 10
- ASP.NET Core MVC
- HTML
- CSS
- JavaScript
- JSON
- Git ve GitHub

## Proje Yapısı

    TaskFlow/
    ├── Core/
    │   ├── Modeller/
    │   ├── Arayuzler/
    │   ├── Hatalar/
    │   ├── Servisler/
    │   └── Veri/
    ├── Konsol/
    │   └── Program.cs
    ├── Web/
    │   ├── Controllers/
    │   ├── Views/
    │   └── wwwroot/
    ├── .gitignore
    └── README.md

## Sınıfların Açıklamaları

| Sınıf | Görevi |
|---|---|
| IsKalemi | Soyut temel iş kalemi sınıfı |
| Gorev | Önceliğe göre teslim süresi belirler |
| HataKaydi | Kritik durumuna göre teslim süresi belirler |
| Arastirma | Araştırma işlerini temsil eder |
| Calisan | Çalışan bilgilerini ve atanmış işleri yönetir |
| Proje | Proje içindeki iş kurallarını yönetir |
| ProjeYonetimi | Projeleri ve ortak işlemleri yönetir |
| IsDurumu | İş durumlarını belirleyen enum |
| IAranabilir | Arama işlemleri için kullanılan arayüz |
| GecersizIslemException | İş kurallarına özel hata sınıfı |
| JsonVeriServisi | Verileri JSON dosyasına kaydeder ve yükler |

## Nesne Yönelimli Programlama

Projede kullanılan temel kavramlar:

- Sınıf ve nesne
- Constructor
- Kapsülleme
- Property
- Kalıtım
- Soyut sınıf
- Çok biçimlilik
- Interface
- Enum
- List koleksiyonları
- Exception ve try-catch

## Çalıştırma Adımları

Bilgisayarda .NET 10 SDK kurulu olmalıdır.

Terminalde indirilen projenin ana klasörüne girilir.

### Konsol Uygulaması

    dotnet run --project Konsol

### Web Uygulaması

    dotnet run --project Web --no-launch-profile --urls http://localhost:5050

Tarayıcı üzerinden aşağıdaki adres açılır:

http://localhost:5050

## Konsol Menüsü

1. Çalışan ekle
2. İş kalemi ekle
3. Tümünü listele
4. Ara
5. İş ata
6. İş tamamla
7. Gecikme raporu
0. Çıkış

## Kalıcı Veri Sistemi

Veriler JSON formatında saklanmaktadır.

Konsol ve web uygulamalarının kayıt dosyaları ayrıdır.
İlk çalıştırmada örnek veriler otomatik oluşturulur.

Uygulama kapatılıp yeniden açıldığında kaydedilmiş
veriler tekrar yüklenir.

Yerel test verileri ve derleme dosyaları
.gitignore ile Git deposunun dışında tutulmaktadır.

## Görev Dağılımı

Proje bireysel olarak hazırlanmıştır.

Melek Eren: Sınıf yapısı, konsol uygulaması,
iş kuralları, web arayüzü, JSON veri sistemi,
testler ve GitHub işlemlerinden sorumludur.

## Sonuç

TaskFlow, nesne yönelimli programlama kavramlarını
görev ve proje yönetimi senaryosu üzerinde uygulayan,
konsol ve web arayüzlerine sahip bir dönem projesidir.
