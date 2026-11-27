# YMH219 - Not Defteri Uygulaması (Dosya İşlemleri & Serileştirme)

## Öğrenci Bilgileri
- **Ad Soyad:** Nisa Kırtepe
- **Öğrenci Numarası:** (Buraya öğrenci numaranızı yazın)

## Proje Amacı ve Kısa Açıklama
Nesne Tabanlı Programlama (YMH 219) dersi ek uygulaması kapsamında geliştirilen; kullanıcıların not ekleyebildiği, düzenleyebildiği, silebildiği, arama yapabildiği ve notlarını JSON formatında kalıcı olarak saklayıp `.txt` olarak dışa aktarabildiği Not Defteri uygulamasıdır.

## Kullanılan Teknoloji ve Kütüphaneler
- **Dil & Platform:** C# / .NET
- **Serileştirme:** `System.Text.Json` (JSON formatında kalıcı veri saklama ve otomatik geri yükleme)
- **Dosya İşlemleri (File I/O):** `System.IO` (`File`, `StreamWriter`)

## Kurulum ve Çalıştırma Adımları
1. Projeyi klonlayın: `git clone https://github.com/Nisa060805/YMH219-NotepadApp.git`
2. Proje dizinine geçin: `cd YMH219-NotepadApp`
3. Uygulamayı başlatın: `dotnet run`

## Uygulamanın Temel Özellikleri
- **CRUD İşlemleri:** Başlık, kategori ve içerik bilgisiyle not ekleme, listeleme, düzenleme ve silme.
- **Kalıcı Depolama (JSON Serileştirme):** Her işlem sonrasında not listesi `notlar.json` dosyasına otomatik kaydedilir ve uygulama tekrar açıldığında geri yüklenir.
- **Dışa Aktarma (.txt):** Seçilen herhangi bir not `StreamWriter` kullanılarak düz metin (`.txt`) dosyasına aktarılır.
- **Zaman Damgası ve Arama:** Her not için oluşturma/son düzenleme tarihi tutulur ve başlık/içerik bazlı arama yapılabilir.
- **Hata Yönetimi:** Eksik veya bozuk JSON dosyası durumlarında uygulama çökmeden kullanıcıyı bilgilendirir.

## Bilinen Sınırlamalar / Geliştirme Notları
- Uygulama çapraz platform (macOS/Linux/Windows) uyumluluğu için konsol tabanlı arayüz ile geliştirilmiştir; ilerleyen sürümlerde zengin metin biçimlendirme desteği eklenebilir.

## Ekran Görüntüleri
![Not Ekleme ve Listeleme](screenshot1.png)
![Dışa Aktarma İşlemi](screenshot2.png)
