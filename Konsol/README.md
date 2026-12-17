# TaskFlow - Konsol Uygulaması

C# Nesne Yönelimli Programlama dönem ödevi
kapsamında geliştirilmiştir.

## Özellikler

- Çalışan ekleme ve arama
- Görev, hata kaydı ve araştırma oluşturma
- Çalışanlara iş atama
- İş tamamlama
- Otomatik teslim tarihi hesaplama
- Geciken işleri raporlama
- En fazla 5 aktif görev kontrolü
- Geçersiz işlemlerde hata yönetimi
- JSON ile kalıcı veri saklama

## Çalıştırma

.NET 10 SDK kurulu olmalıdır.

Ana proje klasöründen:

    dotnet run --project Konsol

## Veri Yönetimi

Veriler List koleksiyonları kullanılarak bellekte
tutulur ve JSON dosyasına kaydedilir.

İlk çalıştırmada örnek çalışanlar ve işler
otomatik oluşturulur.

## Ortak Sınıflar

Konsol uygulaması, Core projesindeki ortak
sınıfları ve iş kurallarını kullanır.

## Proje Bilgileri

Öğrenci bilgileri, sınıf açıklamaları ve diğer
proje detayları için [ana README](../README.md)
dosyasına bakınız.