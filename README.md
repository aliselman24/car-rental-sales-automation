# 🚗 Araç Kiralama ve Satış Otomasyonu

![C#](https://img.shields.io/badge/Dil-C%23-239120?style=flat-square&logo=csharp&logoColor=white)
![.NET 10](https://img.shields.io/badge/Framework-.NET%2010%20WinForms-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![PostgreSQL](https://img.shields.io/badge/Veritabanı-PostgreSQL-4169E1?style=flat-square&logo=postgresql&logoColor=white)
![Lisans](https://img.shields.io/badge/Lisans-MIT-0F766E?style=flat-square)

## 📝 Proje Hakkında

Bu proje, bir araç galerisinin günlük operasyonlarını (araç kiralama, satış, stok takibi, müşteri yönetimi, finans ve personel işlemleri) dijitalleştiren kapsamlı bir **Windows Forms Masaüstü Otomasyon Uygulamasıdır**.

**.NET 10 (C# WinForms)** ve **PostgreSQL (`Npgsql 10`)** kullanılarak geliştirilmiştir. Kritik satış ve kiralama süreçlerinde **ACID Transaction** yapısını kullanarak finansal ve stoksal veri bütünlüğünü garanti altına alır.

## 🚀 Teknik Özellikler

- **PostgreSQL & Npgsql Entegrasyonu:** ADO.NET yaklaşımıyla parametreli SQL sorguları ve yüksek performanslı veritabanı işlemleri yürütülür.
- **ACID Transaction Yönetimi:** Satış ve kiralama adımlarında ödeme kaydı ile araç durum güncellemesi `BeginTransaction`, `Commit` ve `Rollback` blokları içinde atomik olarak işlenir.
- **Veritabanı Loglama (`logkayit`):** Satış, kiralama, araç ekleme/düzenleme ve teslim alma gibi kritik aksiyonlar tarih ve detay bilgisiyle kayıt altına alınır.
- **Supertype / Subtype Veritabanı Tasarımı:** Ortak araç bilgileri `arac` tablosunda; türe özgü alanlar `araba`, `kamyonet` ve `motosiklet` alt tablolarında tutulur.
- **Dinamik Form Arayüzü:** Araç ekleme/düzenleme ekranlarında seçilen araç türüne göre form alanları dinamik olarak güncellenir.

## 📦 Modüller

- **Araç Yönetimi:** Araba, kamyonet ve motosiklet ekleme, güncelleme, filtreleme ve durum takibi (`Müsait`, `Kirada`, `Satıldı`, `Pasif`).
- **Kiralama Sistemi:** Müşteri–araç eşleştirme, tarih aralığına göre toplam ücret hesabı ve araç teslim alındığında durumun otomatik `Müsait` durumuna döndürülmesi.
- **Satış Sistemi:** Araç satışı, stok durumunun güncellenmesi ve satış geçmişinin listelenmesi.
- **Finans ve Ödeme:** Kiralama ve satış işlemleri için kalan borç takibi ve ödeme türü (Nakit, Kredi Kartı, Havale) kayıtları.
- **Personel ve Şube Yönetimi:** Çalışanların şubelere atanması ve şube bazlı listeleme.

## 📁 Proje Yapısı

```text
car-rental-sales-automation/
├── .github/workflows/
│   └── dotnet-desktop.yml     # GitHub Actions .NET 10 Windows derleme iş akışı
├── Database.cs                # Merkezi PostgreSQL bağlantı yönetimi
├── Program.cs                 # Uygulama giriş noktası
├── *Form*.cs / *.Designer.cs  # WinForms ekranları (Araç, Kiralama, Satış, Müşteri, Şube, Log)
├── database_script.sql        # PostgreSQL şema ve başlangıç script'i
├── vtys_proje.csproj          # .NET 10 WinForms proje dosyası (Npgsql 10.0.0)
├── vtys_proje.slnx            # Visual Studio çözüm dosyası
├── .gitignore
├── LICENSE
└── README.md
```

## 🛠️ Kurulum ve Çalıştırma

### 1. Depoyu Klonlayın

```bash
git clone https://github.com/aliselman24/car-rental-sales-automation.git
cd car-rental-sales-automation
```

### 2. Veritabanını Hazırlayın

1. PostgreSQL üzerinde `vtys_proje` adında bir veritabanı oluşturun.
2. Kök dizindeki `database_script.sql` dosyasını veritabanında çalıştırarak tabloları oluşturun.
3. `Database.cs` içerisindeki `ConnectionString` değerini yerel PostgreSQL şifrenize göre güncelleyin:

```csharp
public static string ConnectionString =
    "Host=localhost;Port=5432;Username=postgres;Password=YOUR_PASSWORD;Database=vtys_proje;";
```

### 3. Derleyin ve Çalıştırın

```powershell
dotnet restore vtys_proje.slnx
dotnet run --project vtys_proje.csproj
```

Alternatif olarak `vtys_proje.slnx` dosyasını Visual Studio ile açıp `F5` ile başlatabilirsiniz.

## 📄 Lisans

Bu proje [MIT Lisansı](LICENSE) ile lisanslanmıştır.
