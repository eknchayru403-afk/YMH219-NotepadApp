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

* ## Ekran Görüntüleri

### 1. Not Ekleme, Kategori Seçimi ve JSON Kayıt Görünümü
![Not Ekleme ve JSON Kayıt](ekran1.png)

### 2. Arama / Kategori Filtreleme ve Otomatik Geri Yükleme Görünümü
![Filtreleme ve Geri Yükleme](ekran2.png)

* ## Bilinen Sınırlamalar ve Geliştirme Notları

* Not verileri uygulamanın çalıştığı dizindeki yerel `notlar.json` dosyasında düz metin JSON olarak tutulmaktadır; bulut senkronizasyonu veya parola korumalı şifreleme desteği bulunmamaktadır.
* İlerleyen sürümlerde zengin metin biçimlendirmelerinin (RTF/HTML) JSON içerisinde stil korumalı saklanması ve çoklu etiket (tag) desteği eklenebilir.

## Kurulum ve Çalıştırma Adımları

1. **Depoyu Bilgisayarınıza İndirin (Clone):**
   - Terminal veya PowerShell üzerinde `git clone https://github.com/eknchayru403-afk/YMH219-NotepadApp.git` komutunu çalıştırın.
   - Alternatif olarak GitHub sayfasında sağ üstteki **Code** -> **Download ZIP** seçeneğiyle projeyi arşiv olarak indirip klasöre çıkartın.

2. **Visual Studio ile Açın:**
   - İndirdiğiniz klasörün içindeki `YMH219-NotepadApp.csproj` (veya `.slnx`) dosyasına çift tıklayarak projeyi **Visual Studio 2026** (.NET 10.0) ile açın.

3. **Projeyi Derleyin:**
   - Bu proje yalnızca .NET 10.0 ile yerleşik gelen `System.Text.Json` ve `System.IO` kütüphanelerini kullandığından harici bir NuGet paketi kurulumu gerekmez.
   - Üst menüden **Derle -> Çözümü Derle** (`Ctrl + Shift + B`) seçeneğiyle projenin hatasız derlendiğini doğrulayın.

4. **Uygulamayı Başlatın:**
   - Üst araç çubuğundaki yeşil **Başlat** butonuna tıklayın veya klavyeden **`F5`** tuşuna basın.
     
