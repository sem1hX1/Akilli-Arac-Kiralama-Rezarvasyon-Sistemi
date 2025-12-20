# 🚗 Akıllı Araç Kiralama Rezervasyon Sistemi

Bu proje, bir araç kiralama firmasının rezervasyon süreçlerini dijitalleştirmek amacıyla **C# Windows Forms** ortamında geliştirilmiştir. Yazılım, nesne yönelimli programlama prensipleri ve dinamik fonksiyon kullanımı üzerine kurgulanmıştır.

## 🖼️ Ekran Görüntüleri
*(Resimlerin görünmesi için GitHub'da 'Screenshots' klasörü oluşturup içine resimleri atmanız gerekir)*

### 1. Giriş Paneli
![Giriş Ekranı](Screenshots/giris.png)

### 2. Rezervasyon ve Araç Yönetimi
![Ana Sayfa](Screenshots/anasayfa.png)

### 3. Raporlama ve İstatistikler
![Raporlama](Screenshots/rapor.png)

## 🚀 Öne Çıkan Özellikler
* **Güvenlik:** Dinamik güvenlik kodu doğrulamalı giriş sistemi.
* **Akıllı Çakışma Kontrolü:** Aynı aracın aynı tarihlerde mükerrer kiralanmasını engelleyen algoritma.
* **Dinamik Fiyatlandırma:** Kiralama süresi ve kasko tercihine göre otomatik maliyet hesaplama.
* **Görsel Arayüz:** Seçilen araç modeline göre anlık resim önizleme.

## 🛠️ Teknik Fonksiyonlar (Ödev Gereksinimi)
Proje içerisinde dökümanda istenen **minimum 10 fonksiyon** kuralı kapsamında aşağıdaki temel metotlar kullanılmıştır:

1. `AracMusaitMi`: Tarih çakışmalarını kontrol eder.
2. `RezervasyonUcretiHesapla`: Toplam maliyeti döndürür.
3. `GunSayisiHesapla`: İki tarih arasındaki farkı analiz eder.
4. `ToplamGelirGetir`: Sisteme kayıtlı tüm ciroyu raporlar.
5. `EnCokKiralananAracGetir`: İstatistiksel popülerlik tespiti yapar.
6. `GuvenlikKoduOlustur`: Giriş paneli için random kod üretir.
7. `AlanlariTemizle`: Formu sıfırlar.
8. `AracResminiGetir`: Resources üzerinden görsel yükler.
9. `GirisBilgileriDogruMu`: Auth kontrolü sağlar.
10. `EkraniBuyut`: Dinamik form boyutlandırması yapar.

## 💻 Çalıştırma
1. Repository'yi indirin.
2. Visual Studio ile `.sln` dosyasını açın.
3. `F5` tuşu ile projeyi başlatın.

---
*Bu proje C# Programlama dersi bitirme ödevi kapsamında hazırlanmıştır.*
