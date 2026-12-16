using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GorevTakipKonsol.Veri
{
    public class JsonVeriServisi
    {
        private readonly string _dosyaYolu;

        private readonly JsonSerializerOptions _ayarlar;

        public string DosyaYolu
        {
            get { return _dosyaYolu; }
        }

        public JsonVeriServisi(string dosyaYolu)
        {
            _dosyaYolu = Path.GetFullPath(dosyaYolu);

            _ayarlar = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNameCaseInsensitive = true
            };

            _ayarlar.Converters.Add(
                new JsonStringEnumConverter());
        }

        public bool DosyaVarMi()
        {
            return File.Exists(_dosyaYolu);
        }

        public void Kaydet(UygulamaVerisi veri)
        {
            string? klasor =
                Path.GetDirectoryName(_dosyaYolu);

            if (!string.IsNullOrEmpty(klasor))
            {
                Directory.CreateDirectory(klasor);
            }

            string json = JsonSerializer.Serialize(
                veri, _ayarlar);

            string geciciDosya = _dosyaYolu + ".tmp";

            File.WriteAllText(geciciDosya, json);

            File.Move(
                geciciDosya,
                _dosyaYolu,
                true);
        }

        public UygulamaVerisi? Yukle()
        {
            if (!DosyaVarMi())
            {
                return null;
            }

            string json =
                File.ReadAllText(_dosyaYolu);

            UygulamaVerisi? veri =
                JsonSerializer.Deserialize<UygulamaVerisi>(
                    json, _ayarlar);

            if (veri == null)
            {
                throw new InvalidDataException(
                    "JSON veri dosyası okunamadı.");
            }

            return veri;
        }
    }
}