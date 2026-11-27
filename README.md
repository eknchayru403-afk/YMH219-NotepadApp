# YMH 219 - Not Defteri Uygulaması (File I/O & JSON Serileştirme)

* **Öğrenci Adı Soyadı:** Hayrunnisa Ekinci
* **Öğrenci Numarası:** 240541043
* **Ders:** YMH 219 - Görsel Programlama / Nesne Yönelimli Programlama

## Proje Hakkında

Bu proje, C# Windows Forms (.NET 10.0) kullanılarak geliştirilmiş; kullanıcıların oluşturduğu notları `System.Text.Json` ile JSON biçiminde serileştirerek kalıcı olarak saklayan, uygulama yeniden açıldığında otomatik geri yükleyen, kategori/arama filtrelemesi ve `.txt` dışa aktarma desteği sunan nesne yönelimli bir masaüstü uygulamasıdır.

## Kullanılan Teknoloji ve Kütüphaneler

* **Programlama Dili:** C#
* **Arayüz Çatısı:** Windows Forms (.NET 10.0)
* **Serileştirme & Dosya İşlemleri:** `System.Text.Json` ve `System.IO` (`File`, `StreamWriter`) — harici NuGet paketi gerektirmez.

## Uygulamanın Temel Özellikleri

* **Nesne Tabanlı Mimari (`Not` ve `NotDeposuServisi` Sınıfları):** Her not; benzersiz kimlik (`Guid`), başlık, kategori, içerik, oluşturma tarihi ve son güncelleme tarihi alanlarıyla `Not` sınıfında kapsüllenmiş ve `List<Not>` koleksiyonu ile yönetilmiştir.
* **Otomatik JSON Serileştirme & Kalıcılık:** Her ekleme, güncelleme ve silme işleminden sonra tüm not listesi otomatik olarak `notlar.json` dosyasına serileştirilir; uygulama açıldığında mevcut kayıtlar otomatik geri yüklenir.
* **Hata Yönetimi ve Yedekleme:** Kayıt dosyasının bulunamadığı veya JSON yapısının bozulduğu durumlarda uygulama çökmeden kullanıcıyı bilgilendirir; bozuk dosyayı tarih damgalı yedek (`.bak`) olarak saklayıp temiz bir liste başlatır.
* **Arama, Kategori Filtreleme & Zengin Metin Biçimlendirme:** Başlık ve içerikte anlık kelime araması, kategori bazlı filtreleme ve `RichTextBox` üzerinde seçili metni **Kalın**, *İtalik* ve <u>Altı Çizili</u> yapma desteği sunar.
* **Düz Metin (`.txt`) Dışa Aktarma:** Seçili veya aktif not, `StreamWriter` ve `SaveFileDialog` kullanılarak başlık, kategori ve tarih bilgileriyle birlikte `.txt` dosyası olarak dışa aktarılabilir.

* ## Bilinen Sınırlamalar ve Geliştirme Notları

* Not verileri uygulamanın çalıştığı dizindeki yerel `notlar.json` dosyasında düz metin JSON olarak tutulmaktadır; bulut senkronizasyonu veya parola korumalı şifreleme desteği bulunmamaktadır.
* İlerleyen sürümlerde zengin metin biçimlendirmelerinin (RTF/HTML) JSON içerisinde stil korumalı saklanması ve çoklu etiket (tag) desteği eklenebilir.

## Kurulum ve Çalıştırma

1. Depoyu bilgisayarınıza klonlayın:
   ```bash
   git clone [https://github.com/eknchayru403-afk/YMH219-NotepadApp.git](https://github.com/eknchayru403-afk/YMH219-NotepadApp.git)
