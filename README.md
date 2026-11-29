# YMH219-SpeechApp

Bu proje Speech-to-Text ve Text-to-Speech uygulamasıdır. Uygulama iki işi yapar: yazdığım metni sesli okur ve mikrofondan söylediğim cümleleri yazıya çevirir.

## Kullanılan Teknolojiler
- C# ve .NET (Windows Forms)
- `System.Speech` NuGet paketi (konuşma sentezi ve konuşma tanıma)
- Visual Studio
- Git ve GitHub

## Kurulum ve Çalıştırma
1. Repoyu bilgisayarına klonla: `git clone https://github.com/silaakdemiir/YMH219-SpeechApp.git`
2. `YMH219-SpeechApp.slnx` dosyasını Visual Studio ile aç. Paketler otomatik yüklenir.
3. F5 tuşuna basarak uygulamayı çalıştır.
4. Konuşma tanıma için Windows'ta İngilizce (ABD) dili ve konuşma tanıma paketi yüklü olmalıdır (Ayarlar > Zaman ve dil > Dil ve bölge).

## Temel Özellikler
**Metni Sese Çevir**
- **Başlat:** Kutudaki metni sesli okur. Kutu boşsa uyarı verir.
- **Duraklat / Devam Et:** Konuşmayı duraklatır, tekrar basınca devam ettirir.
- **Durdur:** Konuşmayı keser.
- **Temizle:** Konuşmayı durdurur ve kutuyu boşaltır.

**Sesi Metne Çevir**
- **Dinlemeyi Başlat:** Mikrofonu dinler, söylediklerimi alttaki kutuya satır satır yazar.
- **Dinlemeyi Durdur:** Dinlemeyi kapatır.

Alttaki durum yazısı o an hangi işlemin aktif olduğunu gösterir (Hazır, Konuşuluyor, Duraklatıldı, Dinleniyor). Mikrofon bulunamazsa ya da konuşma tanıma motoru yüklü değilse uygulama kapanmaz, kullanıcıya hata mesajı gösterir.

## Ekran Görüntüleri
Metni sese çevirme (duraklatılmış):

![Text-to-Speech](screenshots/ekran1.png)

Sesi metne çevirme (dinleniyor):

![Speech-to-Text](screenshots/ekran2.png)

## Bilinen Sınırlamalar ve Notlar
- Konuşma tanıma İngilizce (en-US) çalışıyor, çünkü `System.Speech` Türkçe tanıma motoru sunmuyor. Türkçe konuşunca tanımıyor.
- Tanıma doğruluğu sınırlı. Net ve yavaş konuşunca daha iyi sonuç veriyor, bazı kelimeleri yanlış yazabiliyor.
- Yüklü ses İngilizce olduğu için Türkçe metin tuhaf okunuyor, deneme için İngilizce metin kullandım.
- Konuşma tanımanın çalışması için Windows'ta İngilizce konuşma paketinin indirilmesi gerekti.
- Tanıma sonucu arka plandaki bir iş parçacığında geldiği için kutuya yazarken `Invoke` kullandım.

## Öğrenci
Sıla Akdemir - 260541319