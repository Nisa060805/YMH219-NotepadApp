using System;

namespace YMH219_NotepadApp;

class Program
{
    static void Main()
    {
        var depo = new NotDeposu("notlar.json");

        while (true)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n=================================================");
            Console.WriteLine("   NOT DEFTERİ UYGULAMASI (JSON & FILE I/O OOP)");
            Console.WriteLine("=================================================");
            Console.ResetColor();
            Console.WriteLine($"Kayıtlı Not Sayısı: {depo.TumNotlar.Count}");
            Console.WriteLine("1 - Yeni Not Ekle");
            Console.WriteLine("2 - Notları Listele ve Oku");
            Console.WriteLine("3 - Not Düzenle");
            Console.WriteLine("4 - Not Sil");
            Console.WriteLine("5 - Notu Düz Metin (.txt) Olarak Dışa Aktar");
            Console.WriteLine("6 - Başlık/İçerikte Ara");
            Console.WriteLine("0 - Çıkış");
            Console.Write("Seçiminiz: ");

            string? secim = Console.ReadLine();
            Console.WriteLine();

            switch (secim)
            {
                case "1":
                    Console.Write("Başlık: ");
                    string baslik = Console.ReadLine() ?? "";
                    Console.Write("Kategori (Boş bırakılırsa 'Genel'): ");
                    string kategori = Console.ReadLine() ?? "Genel";
                    Console.Write("İçerik: ");
                    string icerik = Console.ReadLine() ?? "";

                    if (string.IsNullOrWhiteSpace(baslik))
                    {
                        Console.WriteLine("[UYARI] Başlık boş bırakılamaz!");
                        break;
                    }
                    depo.Ekle(baslik, icerik, kategori);
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("[BAŞARILI] Not eklendi ve 'notlar.json' dosyasına serileştirildi.");
                    Console.ResetColor();
                    break;

                case "2":
                    NotlariListele(depo);
                    break;

                case "3":
                    NotlariListele(depo);
                    if (depo.TumNotlar.Count == 0) break;
                    Console.Write("Düzenlenecek not numarası: ");
                    if (int.TryParse(Console.ReadLine(), out int dIndex))
                    {
                        Console.Write("Yeni Başlık (Değiştirmemek için Enter): ");
                        string yBaslik = Console.ReadLine() ?? "";
                        Console.Write("Yeni Kategori (Değiştirmemek için Enter): ");
                        string yKat = Console.ReadLine() ?? "";
                        Console.Write("Yeni İçerik (Değiştirmemek için Enter): ");
                        string yIcerik = Console.ReadLine() ?? "";

                        if (depo.Duzenle(dIndex - 1, yBaslik, yIcerik, yKat))
                            Console.WriteLine("[BAŞARILI] Not güncellendi.");
                        else
                            Console.WriteLine("[HATA] Geçersiz not numarası.");
                    }
                    break;

                case "4":
                    NotlariListele(depo);
                    if (depo.TumNotlar.Count == 0) break;
                    Console.Write("Silinecek not numarası: ");
                    if (int.TryParse(Console.ReadLine(), out int sIndex) && depo.Sil(sIndex - 1))
                        Console.WriteLine("[BAŞARILI] Not silindi.");
                    else
                        Console.WriteLine("[HATA] Geçersiz not numarası.");
                    break;

                case "5":
                    NotlariListele(depo);
                    if (depo.TumNotlar.Count == 0) break;
                    Console.Write("Dışa aktarılacak not numarası: ");
                    if (int.TryParse(Console.ReadLine(), out int eIndex))
                    {
                        try
                        {
                            string dosya = depo.DisaAktarTxt(eIndex - 1);
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine($"[BAŞARILI] Not '{dosya}' olarak dışa aktarıldı.");
                            Console.ResetColor();
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"[HATA] {ex.Message}");
                        }
                    }
                    break;

                case "6":
                    Console.Write("Aranacak kelime: ");
                    string kelime = Console.ReadLine() ?? "";
                    var bulunanlar = depo.Ara(kelime);
                    Console.WriteLine($"\n--- Arama Sonuçları ({bulunanlar.Count}) ---");
                    foreach (var n in bulunanlar)
                        Console.WriteLine($"* {n}\n  İçerik: {n.Icerik}");
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("[UYARI] Geçersiz seçim.");
                    break;
            }
        }
    }

    static void NotlariListele(NotDeposu depo)
    {
        if (depo.TumNotlar.Count == 0)
        {
            Console.WriteLine("[BİLGİ] Henüz kayıtlı not bulunmuyor.");
            return;
        }

        Console.WriteLine("--- KAYITLI NOTLAR ---");
        for (int i = 0; i < depo.TumNotlar.Count; i++)
        {
            var n = depo.TumNotlar[i];
            Console.WriteLine($"{i + 1}. {n}");
            Console.WriteLine($"   Oluşturma: {n.OlusturmaTarihi:dd.MM.yyyy HH:mm} | İçerik: {n.Icerik}");
        }
    }
}
