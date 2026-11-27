using System;

namespace YMH219_NotepadApp;

public class Not
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Baslik { get; set; } = string.Empty;
    public string Icerik { get; set; } = string.Empty;
    public string Kategori { get; set; } = "Genel";
    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
    public DateTime DuzenlemeTarihi { get; set; } = DateTime.Now;

    public override string ToString()
    {
        return $"[{Kategori}] {Baslik} (Son Düzenleme: {DuzenlemeTarihi:dd.MM.yyyy HH:mm})";
    }
}
