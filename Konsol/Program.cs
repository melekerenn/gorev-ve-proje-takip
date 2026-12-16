using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using GorevTakipKonsol.Modeller;
using GorevTakipKonsol.Servisler;
using GorevTakipKonsol.Arayuzler;
using GorevTakipKonsol.Hatalar;

namespace GorevTakipKonsol
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Console.Title = "TaskFlow - Görev ve Proje Takip";

            string veriDosyasi = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Veriler", "konsol-verileri.json");
            ProjeYonetimi yonetim;
            try
            {
                yonetim = new ProjeYonetimi(veriDosyasi);
                if (yonetim.Projeler.Count != 1)
                    throw new InvalidDataException("Konsol verisinde tek proje bulunmalidir.");
            }
            catch (Exception ex)
            {
                MesajYaz("Veri yukleme hatasi: " + ex.Message, ConsoleColor.Red);
                return;
            }
            Proje proje = yonetim.Projeler[0];

            bool devam = true;

            while (devam)
            {
                Console.Clear();

                MenuGoster(proje);

                Console.Write("Seçiminiz: ");

                string? secim = Console.ReadLine();

                if (secim == null)
                {
                    break;
                }

                Console.WriteLine();

                try
                {
                    switch (secim.Trim())
                    {
                        case "1":
                            CalisanEkle(yonetim);
                            break;

                        case "2":
                            IsKalemiEkle(proje, yonetim);
                            break;

                        case "3":
                            TumunuListele(proje);
                            break;

                        case "4":
                            AramaYap(proje);
                            break;

                        case "5":
                            IsAta(proje, yonetim);
                            break;

                        case "6":
                            IsTamamla(proje, yonetim);
                            break;

                        case "7":
                            GecikmeRaporu(proje);
                            break;

                        case "0":
                            devam = false;

                            MesajYaz(
                                "Program kapatılıyor. Görüşmek üzere!",
                                ConsoleColor.Cyan);
                            break;

                        default:
                            MesajYaz(
                                "Geçersiz seçim yaptınız.",
                                ConsoleColor.Red);
                            break;
                    }
                }
                catch (GecersizIslemException ex)
                {
                    MesajYaz(
                        "Hata: " + ex.Message,
                        ConsoleColor.Red);
                }
                catch (FormatException)
                {
                    MesajYaz(
                        "Lütfen geçerli bir değer giriniz.",
                        ConsoleColor.Red);
                }
                catch (IOException ex)
                {
                    MesajYaz("Kayit hatasi: " + ex.Message, ConsoleColor.Red);
                }
                catch (UnauthorizedAccessException ex)
                {
                    MesajYaz("Dosya erisim hatasi: " + ex.Message, ConsoleColor.Red);
                }
                catch (OverflowException)
                {
                    MesajYaz(
                        "Girilen sayı çok büyük.",
                        ConsoleColor.Red);
                }

                if (devam)
                {
                    Console.WriteLine();
                    Console.WriteLine(
                        "Ana menüye dönmek için Enter'a basınız.");

                    if (Console.ReadLine() == null)
                    {
                        break;
                    }
                }
            }

            Console.ResetColor();
        }

        static void MenuGoster(Proje proje)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;

            Console.WriteLine(
                "==================================================");

            Console.WriteLine(
                "                 T A S K F L O W");

            Console.WriteLine(
                "          GÖREV VE PROJE TAKİP SİSTEMİ");

            Console.WriteLine(
                "==================================================");

            Console.ResetColor();

            Console.WriteLine($"Proje: {proje.Ad}");

            Console.WriteLine(
                $"Tarih: {DateTime.Today:dd.MM.yyyy}");

            Console.WriteLine();

            Console.WriteLine(
                $"Çalışan sayısı     : {proje.Calisanlar.Count}");

            Console.WriteLine(
                $"Toplam iş sayısı   : {proje.IsKalemleri.Count}");

            Console.WriteLine(
                $"Tamamlanan işler   : {proje.TamamlananIsSayisi()}");

            Console.WriteLine(
                $"Geciken işler      : {proje.GecikenleriGetir().Count}");

            Console.WriteLine(
                $"Proje ilerlemesi   : %{proje.IlerlemeYuzdesi()}");

            IlerlemeCubugu(proje.IlerlemeYuzdesi());

            Console.WriteLine(
                "--------------------------------------------------");

            Console.WriteLine("1 - Çalışan ekle");
            Console.WriteLine("2 - İş kalemi ekle");
            Console.WriteLine("3 - Tümünü listele");
            Console.WriteLine("4 - Ara");
            Console.WriteLine("5 - Çalışana iş ata");
            Console.WriteLine("6 - İşi tamamla");
            Console.WriteLine("7 - Geciken işler raporu");
            Console.WriteLine("0 - Çıkış");

            Console.WriteLine(
                "--------------------------------------------------");
        }

        static void IlerlemeCubugu(double yuzde)
        {
            int dolu = (int)(yuzde / 5);

            Console.Write("İlerleme: [");

            Console.ForegroundColor = ConsoleColor.Green;

            for (int i = 0; i < dolu; i++)
            {
                Console.Write("█");
            }

            Console.ForegroundColor = ConsoleColor.DarkGray;

            for (int i = dolu; i < 20; i++)
            {
                Console.Write("░");
            }

            Console.ResetColor();

            Console.WriteLine("]");
        }

        static void CalisanEkle(ProjeYonetimi yonetim)
        {
            BaslikYaz("YENİ ÇALIŞAN EKLE");

            string adSoyad = MetinOku("Ad Soyad: ");
            string unvan = MetinOku("Unvan: ");

            Calisan calisan =
                new Calisan(adSoyad, unvan);

            yonetim.CalisanEkle(calisan);

            MesajYaz(
                $"Çalışan başarıyla eklendi. ID: {calisan.Id}",
                ConsoleColor.Green);
        }

        static void IsKalemiEkle(Proje proje, ProjeYonetimi yonetim)
        {
            BaslikYaz("YENİ İŞ KALEMİ EKLE");

            Console.WriteLine("1 - Görev");
            Console.WriteLine("2 - Hata Kaydı");
            Console.WriteLine("3 - Araştırma");

            int tur = SayiOku("İş türünü seçiniz: ");

            if (tur < 1 || tur > 3)
            {
                throw new GecersizIslemException(
                    "Geçersiz iş türü.");
            }

            string baslik = MetinOku("Başlık: ");
            string aciklama = MetinOku("Açıklama: ");

            IsKalemi isKalemi;

            switch (tur)
            {
                case 1:
                    Console.WriteLine("1 - Düşük öncelik");
                    Console.WriteLine("2 - Orta öncelik");
                    Console.WriteLine("3 - Yüksek öncelik");

                    int oncelik =
                        SayiOku("Öncelik seçiniz: ");

                    isKalemi = new Gorev(
                        baslik, aciklama, oncelik);
                    break;

                case 2:
                    Console.WriteLine("1 - Kritik");
                    Console.WriteLine("2 - Kritik değil");

                    int kritik =
                        SayiOku("Kritik durum seçiniz: ");

                    if (kritik != 1 && kritik != 2)
                    {
                        throw new GecersizIslemException(
                            "Geçersiz kritik durum seçimi.");
                    }

                    isKalemi = new HataKaydi(
                        baslik, aciklama, kritik == 1);
                    break;

                case 3:
                    string konu =
                        MetinOku("Araştırma konusu: ");

                    isKalemi = new Arastirma(
                        baslik, aciklama, konu);
                    break;

                default:
                    throw new GecersizIslemException(
                        "Geçersiz iş türü.");
            }

            yonetim.IsEkle(proje.Id, isKalemi);

            MesajYaz(
                "İş kalemi başarıyla oluşturuldu.",
                ConsoleColor.Green);

            Console.WriteLine($"İş ID: {isKalemi.Id}");

            Console.WriteLine(
                $"Teslim süresi: {isKalemi.TeslimSuresiGun()} gün");

            Console.WriteLine(
                $"Son tarih: {isKalemi.SonTarih:dd.MM.yyyy}");
        }

        static void TumunuListele(Proje proje)
        {
            BaslikYaz("ÇALIŞANLAR");

            CalisanlariListele(proje);

            Console.WriteLine();

            BaslikYaz("TÜM İŞ KALEMLERİ");

            IsleriListele(proje);
        }

        static void CalisanlariListele(Proje proje)
        {
            if (proje.Calisanlar.Count == 0)
            {
                Console.WriteLine("Kayıtlı çalışan yok.");
                return;
            }

            foreach (Calisan calisan in proje.Calisanlar)
            {
                Console.WriteLine(calisan);
            }
        }

        static void IsleriListele(Proje proje)
        {
            if (proje.IsKalemleri.Count == 0)
            {
                Console.WriteLine("Kayıtlı iş bulunamadı.");
                return;
            }

            foreach (IsKalemi isKalemi in proje.IsKalemleri)
            {
                if (isKalemi.Durum == IsDurumu.Tamamlandi)
                {
                    Console.ForegroundColor =
                        ConsoleColor.Green;
                }
                else if (isKalemi.GeciktiMi())
                {
                    Console.ForegroundColor =
                        ConsoleColor.Red;
                }
                else
                {
                    Console.ForegroundColor =
                        ConsoleColor.Yellow;
                }

                Console.WriteLine(isKalemi);

                Console.ResetColor();

                Console.WriteLine(
                    "--------------------------------------------------");
            }
        }

        static void AramaYap(Proje proje)
        {
            BaslikYaz("ARAMA");

            string metin = MetinOku(
                "Aranacak ad, unvan veya iş başlığı: ");

            List<IAranabilir> sonuclar =
                proje.Ara(metin);

            if (sonuclar.Count == 0)
            {
                MesajYaz(
                    "Aramanıza uygun sonuç bulunamadı.",
                    ConsoleColor.Yellow);

                return;
            }

            Console.WriteLine(
                $"{sonuclar.Count} sonuç bulundu.");

            Console.WriteLine();

            foreach (IAranabilir sonuc in sonuclar)
            {
                Console.WriteLine(sonuc);

                Console.WriteLine(
                    "--------------------------------------------------");
            }
        }

        static void IsAta(Proje proje, ProjeYonetimi yonetim)
        {
            BaslikYaz("ÇALIŞANA İŞ ATA");

            IsleriListele(proje);

            Console.WriteLine();

            CalisanlariListele(proje);

            Console.WriteLine();

            int isId = SayiOku("İş ID: ");

            int calisanId = SayiOku("Çalışan ID: ");

            yonetim.Ata(isId, calisanId);

            MesajYaz(
                "İş atama işlemi başarılı.",
                ConsoleColor.Green);
        }

        static void IsTamamla(Proje proje, ProjeYonetimi yonetim)
        {
            BaslikYaz("İŞ TAMAMLAMA");

            IsleriListele(proje);

            int isId = SayiOku(
                "Tamamlanacak işin ID numarası: ");

            yonetim.Tamamla(isId);

            MesajYaz(
                "İş başarıyla tamamlandı.",
                ConsoleColor.Green);
        }

        static void GecikmeRaporu(Proje proje)
        {
            BaslikYaz("GECİKEN İŞLER RAPORU");

            List<IsKalemi> gecikenler =
                proje.GecikenleriGetir();

            if (gecikenler.Count == 0)
            {
                MesajYaz(
                    "Geciken iş bulunmuyor.",
                    ConsoleColor.Green);

                return;
            }

            foreach (IsKalemi isKalemi in gecikenler)
            {
                int gecikenGun =
                    (DateTime.Today -
                     isKalemi.SonTarih.Date).Days;

                Console.ForegroundColor = ConsoleColor.Red;

                Console.WriteLine(
                    $"İş ID: {isKalemi.Id}");

                Console.WriteLine(
                    $"Tür: {isKalemi.GetType().Name}");

                Console.WriteLine(
                    $"Başlık: {isKalemi.Baslik}");

                Console.WriteLine(
                    $"Son Tarih: {isKalemi.SonTarih:dd.MM.yyyy}");

                Console.WriteLine(
                    $"Çalışan: " +
                    $"{isKalemi.AtananCalisan?.AdSoyad ?? "Atanmamış"}");

                Console.WriteLine(
                    $"Gecikme: {gecikenGun} gün");

                Console.ResetColor();

                Console.WriteLine(
                    "--------------------------------------------------");
            }

            Console.WriteLine(
                $"Toplam geciken iş: {gecikenler.Count}");
        }

        static int SayiOku(string mesaj)
        {
            Console.Write(mesaj);

            string? giris = Console.ReadLine();

            if (!int.TryParse(giris, out int sayi))
            {
                throw new GecersizIslemException(
                    "Lütfen geçerli bir tam sayı giriniz.");
            }

            return sayi;
        }

        static string MetinOku(string mesaj)
        {
            Console.Write(mesaj);

            string? giris = Console.ReadLine();

            if (giris == null)
            {
                throw new GecersizIslemException(
                    "Giriş alınamadı.");
            }

            return giris.Trim();
        }

        static void BaslikYaz(string baslik)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;

            Console.WriteLine(
                "==================================================");

            Console.WriteLine(baslik);

            Console.WriteLine(
                "==================================================");

            Console.ResetColor();
        }

        static void MesajYaz(
            string mesaj, ConsoleColor renk)
        {
            Console.ForegroundColor = renk;

            Console.WriteLine(mesaj);

            Console.ResetColor();
        }
    }
}