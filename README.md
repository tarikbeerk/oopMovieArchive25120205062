# Film Arşiv Sistemi

ASP.NET Core 8 MVC + Entity Framework Core + SQLite ile geliştirilmiş bir film arşiv (CRUD) uygulaması.

## Özellikler

- ✅ **MVC mimarisi** (Controllers / Models / Views ayrımı)
- ✅ **SQLite** veritabanı entegrasyonu (Entity Framework Core)
- ✅ **Tam CRUD**: film ekleme, listeleme, güncelleme, silme
- ✅ **Veri doğrulama** (Data Annotations + client-side jQuery validation)
- ✅ **Afiş resmi yükleme** (opsiyonel, en fazla 5 MB)
- ✅ **Arama** (film adı veya yönetmene göre)
- ✅ **Tür filtreleme**
- ✅ **Bootstrap 5** ile responsive arayüz
- ✅ **Seed data** (uygulama ilk açıldığında 5 örnek film yüklenir)

## Gereksinimler

- [.NET SDK 8.0](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)
- Visual Studio 2022 **veya** VS Code (C# Dev Kit eklentisi)

## Çalıştırma

### Yöntem 1: Komut satırı

```bash
cd MovieArchive
dotnet restore
dotnet run
```

Tarayıcıdan açın:
```
https://localhost:7050/Movies
```
veya
```
http://localhost:5050/Movies
```

### Yöntem 2: Visual Studio 2022

1. `MovieArchive.sln` veya `MovieArchive.csproj` dosyasını açın
2. F5 tuşuna basın (Debug Run)
3. Tarayıcı otomatik açılacak

## Veritabanı

- Veritabanı dosyası: `movies.db` (proje çalıştığında otomatik oluşur)
- `Program.cs` içindeki `db.Database.EnsureCreated()` ile şema oluşturulur
- İlk çalıştırmada `DbSeeder.Seed()` örnek filmleri ekler

### EF Core Migrations (opsiyonel)

Migrations kullanmak isterseniz:

```bash
dotnet tool install --global dotnet-ef
dotnet ef migrations add InitialCreate
dotnet ef database update
```

Bu durumda `Program.cs` içindeki `EnsureCreated()` satırını silip yerine `db.Database.Migrate()` yazın.

## Proje Yapısı

```
MovieArchive/
├── Controllers/
│   └── MoviesController.cs       # CRUD işlemleri + arama/filtre
├── Models/
│   └── Movie.cs                  # Film entity'si + validation
├── Data/
│   ├── ApplicationDbContext.cs   # EF Core DbContext
│   └── DbSeeder.cs               # Örnek veri
├── Views/
│   ├── Movies/
│   │   ├── Index.cshtml          # Liste + arama + filtre
│   │   ├── Create.cshtml         # Yeni film formu
│   │   ├── Edit.cshtml           # Düzenleme formu
│   │   ├── Details.cshtml        # Detay sayfası
│   │   └── Delete.cshtml         # Silme onayı
│   ├── Shared/
│   │   ├── _Layout.cshtml        # Genel sayfa şablonu
│   │   └── _ValidationScriptsPartial.cshtml
│   ├── _ViewImports.cshtml
│   └── _ViewStart.cshtml
├── wwwroot/
│   └── uploads/posters/          # Yüklenen afişler buraya kaydedilir
├── Program.cs                    # Uygulama girişi + DI + EF kurulumu
├── appsettings.json              # Connection string
└── MovieArchive.csproj
```

## Test Senaryoları

`https://localhost:xxxx/Movies` adresinden:

1. **Listeleme** – Açılış sayfasında seed verisindeki 5 film görünür
2. **Ekleme** – Sağ üstteki "Yeni Film" → form doldur → Kaydet
3. **Güncelleme** – Bir filmin kalem ikonuna tıkla → bilgileri değiştir → Güncelle
4. **Silme** – Çöp ikonuna tıkla → onayla
5. **Arama** – Üstteki arama kutusunda film adı veya yönetmen yaz
6. **Tür filtresi** – Dropdown'dan tür seç → Ara

## Veri Doğrulama

Movie modelindeki kurallar:

| Alan          | Kural                                   |
|---------------|-----------------------------------------|
| Film Adı      | Zorunlu, en fazla 150 karakter          |
| Tür           | Zorunlu, en fazla 50 karakter           |
| Yönetmen      | Zorunlu, en fazla 100 karakter          |
| Yayın Yılı    | Zorunlu, 1888 ile 2100 arası            |
| Puan          | Zorunlu, 0 ile 10 arası (ondalık)       |
| Afiş Resmi    | Opsiyonel, maks. 5 MB, jpg/png/webp/gif |
