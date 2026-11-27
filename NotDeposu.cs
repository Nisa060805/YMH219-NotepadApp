using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace YMH219_NotepadApp;

public class NotDeposu
{
    private readonly string _jsonDosyaYolu;
    private List<Not> _notlar;

    public NotDeposu(string jsonDosyaYolu = "notlar.json")
    {
        _jsonDosyaYolu = jsonDosyaYolu;
        _notlar = Yukle();
    }

    public IReadOnlyList<Not> TumNotlar => _notlar.AsReadOnly();

    public void Ekle(string baslik, string icerik, string kategori = "Genel")
    {
        var yeniNot = new Not
        {
            Baslik = baslik.Trim(),
            Icerik = icerik.Trim(),
            Kategori = string.IsNullOrWhiteSpace(kategori) ? "Genel" : kategori.Trim(),
            OlusturmaTarihi = DateTime.Now,
            DuzenlemeTarihi = DateTime.Now
        };
        _notlar.Add(yeniNot);
        Kaydet();
    }

    public bool Duzenle(int index, string yeniBaslik, string yeniIcerik, string yeniKategori)
    {
        if (index < 0 || index >= _notlar.Count) return false;

        var secili = _notlar[index];
        if (!string.IsNullOrWhiteSpace(yeniBaslik)) secili.Baslik = yeniBaslik.Trim();
        if (!string.IsNullOrWhiteSpace(yeniIcerik)) secili.Icerik = yeniIcerik.Trim();
        if (!string.IsNullOrWhiteSpace(yeniKategori)) secili.Kategori = yeniKategori.Trim();
        secili.DuzenlemeTarihi = DateTime.Now;

        Kaydet();
        return true;
    }

    public bool Sil(int index)
    {
        if (index < 0 || index >= _notlar.Count) return false;
        _notlar.RemoveAt(index);
        Kaydet();
        return true;
    }

    public List<Not> Ara(string anahtarKelime)
    {
        return _notlar
            .Where(n => n.Baslik.Contains(anahtarKelime, StringComparison.OrdinalIgnoreCase) ||
                        n.Icerik.Contains(anahtarKelime, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public string DisaAktarTxt(int index)
    {
        if (index < 0 || index >= _notlar.Count)
            throw new ArgumentOutOfRangeException(nameof(index), "Geçersiz not numarası.");

        var not = _notlar[index];
        string guvenliDosyaAdi = string.Join("_", not.Baslik.Split(Path.GetInvalidFileNameChars())) + ".txt";

        using var writer = new StreamWriter(guvenliDosyaAdi);
        writer.WriteLine($"BAŞLIK: {not.Baslik}");
        writer.WriteLine($"KATEGORİ: {not.Kategori}");
        writer.WriteLine($"OLUŞTURMA: {not.OlusturmaTarihi:dd.MM.yyyy HH:mm}");
        writer.WriteLine($"DÜZENLEME: {not.DuzenlemeTarihi:dd.MM.yyyy HH:mm}");
        writer.WriteLine(new string('-', 45));
        writer.WriteLine(not.Icerik);

        return guvenliDosyaAdi;
    }

    public void Kaydet()
    {
        try
        {
            var ayarlar = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(_notlar, ayarlar);
            File.WriteAllText(_jsonDosyaYolu, json);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[HATA] Notlar kaydedilirken sorun oluştu: {ex.Message}");
        }
    }

    private List<Not> Yukle()
    {
        try
        {
            if (!File.Exists(_jsonDosyaYolu))
                return new List<Not>();

            string json = File.ReadAllText(_jsonDosyaYolu);
            return JsonSerializer.Deserialize<List<Not>>(json) ?? new List<Not>();
        }
        catch (JsonException)
        {
            Console.WriteLine("[UYARI] Kayıtlı JSON dosyası bozuk olduğu için sıfırdan başlatıldı.");
            return new List<Not>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[HATA] Dosya okuma hatası: {ex.Message}");
            return new List<Not>();
        }
    }
}
