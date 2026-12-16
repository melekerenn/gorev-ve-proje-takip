# TaskFlow - Görev ve Proje Takip Uygulaması

## Proje Hakkında

C# Nesne Yönelimli Programlama dönem ödevi kapsamında
geliştirilen görev ve proje takip uygulamasıdır.

## Özellikler

- Çalışan ekleme
- Görev oluşturma
- Hata kaydı oluşturma
- Araştırma kaydı oluşturma
- Çalışanlara iş atama
- İş tamamlama
- Çalışan ve iş arama
- Geciken işler raporu
- Otomatik teslim tarihi hesaplama
- Proje ilerleme yüzdesi
- Hatalı girişlerin kontrolü

## Kullanılan Teknolojiler

- C#
- .NET 10
- Nesne yönelimli programlama
- Git ve GitHub

## Sınıflar

- IsKalemi: Soyut temel sınıf.
- Gorev: Önceliğe bağlı teslim süresi olan iş.
- HataKaydi: Kritik durumuna göre teslim süresi belirlenen iş.
- Arastirma: Araştırma işlerini temsil eden sınıf.
- Calisan: Çalışan bilgilerini ve atanan işleri saklar.
- Proje: Çalışanları, iş kalemlerini ve iş kurallarını yönetir.
- IsDurumu: İş durumlarını belirleyen enum.
- IAranabilir: Arama işlemlerinde kullanılan interface.
- GecersizIslemException: Özel hata sınıfı.
- Program: Konsol menüsü ve kullanıcı girişleri.

## Çalıştırma

.NET 10 SDK kurulu olmalıdır.

Terminalde proje klasörüne girerek şu komutu çalıştırın:

    dotnet run

## Veri Yönetimi

Veriler List koleksiyonları kullanılarak bellekte tutulur.
Program açıldığında örnek çalışanlar ve işler oluşturulur.

## Proje Ekibi

Ad Soyad:
Öğrenci Numarası:
GitHub Kullanıcı Adı:
Görev Dağılımı: