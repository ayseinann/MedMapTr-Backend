# MedMapTr Backend (Turkce)

## Genel Bakis
- Hastane, sehir/ilce, bolum ve doluluk bilgilerinin yonetimi icin .NET 9 Web API.
- Google Distance Matrix (opsiyonel) ve basit mesafe tahmini ile yol suresi + doluluk skoru uzerinden hastane onerisi.
- EF Core + SQL Server; ilk calistirmada Istanbul icin ornek veri, bolumler ve doluluklar seed edilir.
- Swagger dokumantasyonu gelistirme ortaminda aciktir.

## Proje Yapisi
- Entities: Domain modelleri (City, District, Hospital, Department, SubDepartment, OccupancyRecord) ve DTO'lar.
- Repositories: EF Core DbContext (`MedMapDbContext`) ve veri erisim katmani.
- Services: Is mantigi ve seyahat/doluluk hesaplari (RecommendationService, HospitalService, CatalogService, Travel estimators).
- WebApi: ASP.NET Core API giris noktasi, controller'lar ve swagger tanimlari.

## Gereksinimler
- .NET SDK 9.0
- SQL Server (localdb, Docker veya uzak sunucu) ve uygun baglanti stringi
- Google Maps Distance Matrix API anahtari (daha dogru yol suresi icin, istege bagli ama tavsiye edilir)

## Kurulum
1) Bagimliliklari yukle:
   ```bash
   dotnet restore MedMapTr.Layered.sln
   ```
2) Ayarlar (`WebApi/appsettings.json` veya `appsettings.Development.json`):
   - `ConnectionStrings:Default`: SQL Server baglantiniz.
   - `GoogleMaps:ApiKey`: Distance Matrix anahtari (yoksayilirsa basit tahminci kullanilir).
   - `Frontend:AllowedOrigins`: Uretimde CORS izinleri. Gelistirmede tum origin'ler acik.
   - Alternatif: `dotnet user-secrets set "GoogleMaps:ApiKey" "<key>" --project WebApi`.
3) Veritabaniyi guncelle:
   ```bash
   dotnet ef database update --project WebApi --startup-project WebApi
   ```
   Ilk calistirmada `FakeDataSeeder` Istanbul icin ornek sehir/ilce, hastane, bolum ve doluluklari ekler.
4) API'yi calistir:
   ```bash
   dotnet run --project WebApi
   ```
   Varsayilan profil `http://localhost:5066` uzerinde acilir ve `/swagger` endpoint'i devrede olur.

## API Uclari Ozeti
- `GET /api/cities`, `POST /api/cities`, `PUT /api/cities/{id}`, `DELETE /api/cities/{id}`
- `GET /api/districts?cityId=`; CRUD islemleri icin `POST/PUT/DELETE /api/districts`
- `GET /api/departments` ve `GET /api/subdepartments?departmentId=`
- Hastaneler: `GET /api/hospitals?page=&pageSize=`, `GET /api/hospitals/filtered` (CityId, DistrictId, SubDepartmentId, Type, MaxOccupancy), `POST/PUT/DELETE /api/hospitals`
- Doluluk: `GET /api/occupancies`, `PUT /api/occupancies/{hospitalId}/{subDepartmentId}` (body: `occupancyRate` veya `totalBeds`/`occupiedBeds`)
- Oneri: `POST /api/recommendations` (body ornegi asagida) yol suresi + doluluk skoruna gore en iyi hastaneleri listeler.

Ornek istek:
```json
{
  "originLat": 41.015,
  "originLon": 29.005,
  "subDepartmentId": 1,
  "maxResults": 3
}
```

## Gelistirme Notlari
- Yeni migration eklemek icin: `dotnet ef migrations add <MigrationName> --project WebApi --startup-project WebApi`.
- CORS uretimde `Frontend:AllowedOrigins` ile sinirlanir; gelistirmede tum origin, header ve metodlara izin verilir.
- Uretim ortaminda `appsettings.json` icindeki varsayilan sifreleri degistirmeyi unutmayin.
