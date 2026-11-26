using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace YMH219_NotepadApp
{
    public class NotDeposuServisi
    {
        private readonly string _jsonDosyaYolu;
        private readonly JsonSerializerOptions _jsonAyarlari;

        public string JsonDosyaYolu => _jsonDosyaYolu;

        public NotDeposuServisi(string dosyaAdi = "notlar.json")
        {
            _jsonDosyaYolu = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, dosyaAdi);
            _jsonAyarlari = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
        }

        public List<Not> NotlariYukle(out string durumMesaji)
        {
            try
            {
                if (!File.Exists(_jsonDosyaYolu))
                {
                    durumMesaji = "Kayıtlı veri dosyası bulunamadı, yeni not defteri başlatıldı.";
                    return new List<Not>();
                }

                string json = File.ReadAllText(_jsonDosyaYolu, Encoding.UTF8);
                if (string.IsNullOrWhiteSpace(json))
                {
                    durumMesaji = "Veri dosyası boş, yeni liste oluşturuldu.";
                    return new List<Not>();
                }

                var liste = JsonSerializer.Deserialize<List<Not>>(json, _jsonAyarlari);
                if (liste == null)
                {
                    durumMesaji = "Veri dosyası okunamadı, boş liste başlatıldı.";
                    return new List<Not>();
                }

                durumMesaji = $"{liste.Count} adet kayıtlı not başarıyla yüklendi.";
                return liste;
            }
            catch (JsonException)
            {
                // Bozuk JSON dosyasını yedekleyip uygulamanın çökmesini önle
                string yedekYol = _jsonDosyaYolu + $".bozuk_{DateTime.Now:yyyyMMdd_HHmmss}.bak";
                try { File.Copy(_jsonDosyaYolu, yedekYol, true); } catch { }
                durumMesaji = "Uyarı: Kayıt dosyası bozuk olduğu için yedeklendi ve temiz liste açıldı.";
                return new List<Not>();
            }
            catch (Exception ex)
            {
                durumMesaji = $"Dosya yükleme hatası: {ex.Message}";
                return new List<Not>();
            }
        }

        public void NotlariKaydet(List<Not> notlar)
        {
            string json = JsonSerializer.Serialize(notlar, _jsonAyarlari);
            File.WriteAllText(_jsonDosyaYolu, json, Encoding.UTF8);
        }

        public void TxtOlarakDisaAktar(Not not, string hedefDosyaYolu)
        {
            using StreamWriter sw = new StreamWriter(hedefDosyaYolu, false, Encoding.UTF8);
            sw.WriteLine($"Başlık    : {not.Baslik}");
            sw.WriteLine($"Kategori  : {not.Kategori}");
            sw.WriteLine($"Oluşturma : {not.OlusturmaTarihi:dd.MM.yyyy HH:mm:ss}");
            sw.WriteLine($"Güncelleme: {not.GuncellemeTarihi:dd.MM.yyyy HH:mm:ss}");
            sw.WriteLine(new string('-', 50));
            sw.WriteLine(not.Icerik);
        }
    }
}