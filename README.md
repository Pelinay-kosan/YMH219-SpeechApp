# YMH219-SpeechApp

C# ve Windows Forms ile geliştirilmiş, `System.Speech` kullanarak metni sesli okutan ve mikrofondan alınan konuşmayı metne dönüştüren masaüstü uygulamasıdır.

## Kullanılan Teknoloji / NuGet Paketleri
- C# / .NET (Windows Forms)
- `System.Speech` NuGet paketi (`SpeechSynthesizer`, `SpeechRecognitionEngine`)

## Kurulum ve Çalıştırma Adımları
1. Depoyu bilgisayarınıza klonlayın veya indirin.
2. Çözüm dosyasını Visual Studio ile açın.
3. `System.Speech` NuGet paketinin yüklü olduğunu doğrulayın.
4. Projeyi derleyin ve çalıştırın (`F5`).

## Uygulamanın Temel Özellikleri
- Metin kutusundaki metni sesli okutma (**Okumayı Başlat**, **Durdur**, **Temizle**)
- Mikrofondan konuşma tanıma ile metin alanına aktarım (**Dinlemeyi Başlat**, **Dinlemeyi Durdur**)
- Aktif işlemin arayüzde açıkça gösterilmesi
- Mikrofon veya konuşma servisine erişilemediğinde kullanıcıya hata mesajı verilmesi

## Ekran Görüntüleri
![Metin Okunuyor](screenshots/metin-okunuyor.png)
![Okuma Tamamlandı](screenshots/okuma-tamamlandi.png)
![Metin Temizlendi](screenshots/metin-temizlendi.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- Konuşma tanıma performansı sistemde yüklü konuşma paketlerine ve mikrofon kalitesine bağlıdır.

## Öğrenci Bilgileri
- **Ad Soyad:** Pelinay Koşan
- **Öğrenci Numarası:** 250542002