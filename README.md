# 🚗 Car Gallery & Rental Automation (Galeri Otomasyonu)

![C#](https://img.shields.io/badge/Language-C%23-239120?style=for-the-badge&logo=c-sharp)
![.NET](https://img.shields.io/badge/Framework-.NET%20Windows%20Forms-512BD4?style=for-the-badge&logo=dotnet)
![PostgreSQL](https://img.shields.io/badge/Database-PostgreSQL-4169E1?style=for-the-badge&logo=postgresql)

## 📝 Proje Hakkında (About)
Bu proje, bir araç galerisinin günlük operasyonlarını (araç kiralama, satış, stok yönetimi, müşteri takibi) dijitalleştiren kapsamlı bir **Masaüstü Otomasyon Uygulamasıdır**. 

C# Windows Forms ve PostgreSQL veritabanı kullanılarak geliştirilmiştir. Proje, sadece veri saklamakla kalmaz; satış ve kiralama işlemlerinde **Transaction (ACID)** yapısını kullanarak finansal veri bütünlüğünü garanti altına alır. Araç türleri (Araba, Kamyonet, Motosiklet) arasındaki hiyerarşik yapı veritabanında özelleştirilmiş tablolarla yönetilir.

## 🚀 Teknik Özellikler (Technical Highlights)

Bu projeyi sıradan bir otomasyondan ayıran teknik detaylar:

* **PostgreSQL & Npgsql Entegrasyonu:** Veritabanı bağlantısı için ADO.NET mantığı ile `Npgsql` kütüphanesi kullanılarak saf SQL sorguları ile yüksek performanslı işlemler yapılır.
* **ACID Transactions:** Satış ve Kiralama işlemleri kritik süreçlerdir. Ödeme alınırken veya araç stoktan düşülürken hata oluşursa, `BeginTransaction`, `Commit` ve `Rollback` blokları sayesinde işlem tamamen iptal edilir; yarım kalmış (tutarsız) veri oluşmaz.
* **Database Logging (Loglama):** Sistem üzerindeki kritik işlemler (Satış, Kiralama, Teslim Alma vb.) veritabanındaki özel bir `logkayit` tablosuna tarih ve işlem detayıyla birlikte otomatik olarak kaydedilir.
* **İlişkisel Veritabanı Tasarımı:** * Araçlar, "Super Type / Sub Type" mantığıyla tasarlanmıştır. Ortak özellikler `arac` tablosunda, türe özgü özellikler ise `araba` (kasa tipi), `kamyonet` (dingil sayısı) ve `motosiklet` (motor hacmi) tablolarında tutulur.
* **Dinamik UI Yönetimi:** Araç ekleme/düzenleme formlarında seçilen araç türüne göre (Araba, Kamyonet vb.) arayüzdeki input alanları dinamik olarak değişir.

## 📦 Modüller ve Özellikler

### 1. Araç Yönetimi (Vehicle Management)
* Araç ekleme, silme, güncelleme ve listeleme.
* Araçların durum takibi: `Müsait`, `Kirada`, `Satıldı`, `Pasif`.
* Özelleştirilmiş filtreleme (Sadece Arabaları veya Motosikletleri listeleme).

### 2. Kiralama Sistemi (Rental System)
* Müşteri ve araç seçimi ile kiralama sözleşmesi oluşturma.
* Tarih aralığına göre otomatik **Toplam Ücret Hesaplama**.
* Araç teslim alma süreci:
    * Teslim alındığında araç durumu otomatik `Müsait`'e döner.
    * Kiralama durumu `Teslim Edildi` olarak güncellenir.

### 3. Satış Sistemi (Sales System)
* Araç satışı yapıldığında stoktan düşme (`Satıldı` durumuna çekme).
* Satış işlemlerinin tarihçesini görüntüleme.

### 4. Finans ve Ödeme (Accounting)
* **Parçalı Ödeme Takibi:** Bir kiralama veya satış işlemi için "Kalan Borç" takibi yapılır.
* Ödeme türleri (Nakit, Kredi Kartı, Havale) ile tahsilat kaydı.

### 5. Personel ve Şube (HR & Branch)
* Çalışanların şubelere atanması.
* Şube bazlı çalışan listeleme ve yönetimi.



## 🛠 Kurulum ve Çalıştırma (Setup)

1. **Veritabanı Kurulumu:**
   * PostgreSQL üzerinde `vtys_proje` adında bir veritabanı oluşturun.
   * Proje klasöründeki (varsa) `database_script.sql` dosyasını çalıştırın veya tabloları manuel oluşturun.

2. **Bağlantı Ayarı:**
   * `Database.cs` dosyasını açın ve `ConnectionString` değişkenini kendi yerel ayarlarınıza göre güncelleyin:
     ```csharp
     public static string ConnectionString = "Host=localhost;Port=5432;Username=postgres;Password=YOUR_PASSWORD;Database=vtys_proje;";
     ```

3. **Derleme:**
   * Projeyi Visual Studio ile açın (`.sln` dosyası).
   * `F5` tuşuna basarak veya "Start" diyerek çalıştırın.

## 📂 Sınıf Yapısı (Key Classes)

* `Database.cs`: Singleton benzeri yapıyla merkezi veritabanı bağlantısı ve Loglama metodunu yönetir.
* `Form1.cs`: Ana kontrol paneli ve menü yönlendirmeleri.
* `KiralamaForm.cs`: Kiralama iş mantığı ve ücret hesaplamaları.
* `FormAracEkle.cs`: Dinamik panel yönetimi ile çok tipli araç kaydı.

---
*Developed by Ali Selman Erkan - Computer Engineering Student at Sakarya University*
