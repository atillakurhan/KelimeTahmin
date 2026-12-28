# Kelime Tahmin

Görsel Programlama dersi için C# Windows Forms ile geliştirilen bir kelime tahmin oyunu.

**Tarayıcıda oyna:** https://atillakurhan.com/oyunlar/kelime-tahmin

![Oyun ekranı](ekran/oyun.png)

## Oyun

1. Bir kategori seç: Hayvanlar, Şehirler, Meyveler, Ülkeler, Meslekler ya da Spor Dalları. Her kategoride 15 kelime var, toplam 90.
2. **Yeni Kelime**'ye bas. Kelimenin ilk harfi açık gelir, kaç harfli olduğu yazar.
3. 20 saniye içinde tahminini yaz ve **Tahmin Et**'e bas. 3 hakkın var.
4. Doğru bilirsen 10 puan, artı kalan her saniye için 1 puan kazanırsın.
5. **İpucu** bir harf daha açar ama 5 puan götürür.

Her kelimenin sonucu **Geçmiş** listesine yazılır. Aynı kelime oyun boyunca bir daha gelmez. **Yeniden Başlat** puanı ve geçmişi sıfırlar.

## Çalıştırma

1. Visual Studio'da `KelimeTahmin.sln` dosyasını aç. Proje .NET Framework 4.7.2 kullanıyor.
2. **F5** ile çalıştır.

Formun arka planı `Resources/arkaplan.jpg` dosyasından geliyor: gri zemin üzerinde KELİME harf taşları. İstersen kendi görselinle değiştirebilirsin.

## Kullanılanlar

C#, Windows Forms, `ArrayList`, `Random`, `Timer`, `RadioButton`, `ListBox`, `MessageBox`
