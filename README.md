# 🚗 RentACar - Enterprise Level Full-Stack Platform (.NET API, MVC & MAUI)

Bu proje, kurumsal mimari standartlarına (**N-Tier Architecture, Clean Code, SOLID**) uygun olarak geliştirilmiş, kapsamlı bir Araç Kiralama (Rent A Car) sisteminin Backend API'si ile Web (MVC) ve Mobil (.NET MAUI) istemcilerini barındıran tam donanımlı bir yazılım çözümüdür.

Proje, sadece temel CRUD işlemlerini değil; **JWT + Refresh Token (Token Rotation)** tabanlı güvenliği, dinamik rol yönetimini (Role-Based Access Control), Findex puanı entegrasyonunu, araç bakım (Maintenance) modüllerini ve **AOP (Aspect Oriented Programming)** yaklaşımlarını barındıran kurumsal bir motor olarak tasarlanmıştır.

## 🚀 Proje Vizyonu ve Yol Haritası (Roadmap)

- [x] **Faz 1:** Kurumsal Backend API'nin N-Tier mimariyle inşası, güvenlik altyapısı (JWT, Refresh Token Rotation, Logout) ve testlerinin tamamlanması.
- [x] **Faz 2:** ASP.NET Core MVC kullanılarak projenin Web tarafının MVP (Minimum Viable Product) olarak ayağa kaldırılması.
  - *MVC Mimarisi:* Hazır UI teması `YAGNI` (İhtiyacın Olmayacak) ve `DRY` (Kendini Tekrar Etme) prensipleriyle optimize edildi.
  - *Güvenlik & Entegrasyon:* Kullanıcı tarafı için Auth (Login/Register) ve Araç Kiralama (Checkout) işlemleri tamamlandı. API ile haberleşmede JWT token'lar `DelegatingHandler` kullanılarak HttpClient isteklerine dinamik olarak eklendi.
  - *Admin Paneli:* İstatistik modülleri hariç tüm CRUD ve yönetim operasyonları MVC üzerinden Backend'e bağlandı.
- [ ] **Faz 3:** Cross-Platform Mobil Uygulama (.NET MAUI) geliştirme süreçleri. *(Aktif Geliştirme Aşamasında 📱)*
  - *Mimari:* MVVM tasarım deseni ve merkezi `INavigationService` altyapısı kuruldu.
  - *Sıradaki Hedefler:* Mobil tarafta Refresh Token (`SecureStorage` + sessiz token yenileme), "Şifremi Unuttum" (MailKit + OTP) akışı, Docker dağıtımı ve temel Unit Testler.

## 🛠️ Kullanılan Teknolojiler & Mimari Yaklaşımlar

Projede, modern yazılım endüstrisinin kabul gördüğü en güncel teknolojiler ve "Best Practice" yöntemleri kullanılmıştır:

- **Platform & Dil:** C#, .NET Core, ASP.NET Core Web API, ASP.NET Core MVC, .NET MAUI
- **Mimari:** N-Tier Architecture (Çok Katmanlı Mimari), Global `ExceptionMiddleware`, `ValidationFilter`
- **Veri Erişimi (ORM):** Entity Framework Core (Code-First)
- **Veritabanı:** PostgreSQL *(Altyapı MS SQL Server / MongoDB'ye kolayca entegre edilebilir şekilde soyutlanmıştır.)*
- **IoC Container:** Autofac (Dependency Injection ve Assembly Scanning yönetimi için)
- **Güvenlik:** Stateless JWT (JSON Web Token), Stateful Refresh Token (Token Rotation & Logout), HMACSHA512 + Salt (`FixedTimeEquals` ile Timing Attack koruması), SHA-256 Token Özetleme ve Dinamik Yetkilendirme (RBAC)
- **API Dokümantasyonu:** OpenAPI & Scalar
- **Nesne Eşleme:** AutoMapper (DTO - Entity dönüşümleri için)
- **Validasyon:** FluentValidation
- **AOP (Aspect Oriented Programming):** Castle.DynamicProxy (Transaction yönetimi vb. için Interceptor yapısı)
- **Tasarım Prensipleri:** SOLID Prensipleri, DRY, YAGNI, Clean Code

## 🏢 Katmanlı Mimari (N-Tier Architecture) Yapısı

Sistem birbirinden bağımsız, ancak birbiriyle sözleşmeler (Interface'ler) üzerinden konuşan 8 ana katmandan oluşur:

1. **Core Katmanı:** Projenin kalbidir. Hata yönetimi (Exceptions), Güvenlik (JWT, Refresh Token, Hashing), Interceptor'lar, Evrensel Kurallar ve Base sınıfları barındırır. Başka hiçbir katmana bağımlı değildir.
2. **Entities Katmanı:** Veritabanı tablolarımızın (Car, Brand, Rental vb.) C# nesnesi olarak (Entity) modellendiği katmandır.
3. **DTOs (Data Transfer Objects) Katmanı:** Veritabanı nesnelerini doğrudan dışarı açmamak için kullandığımız, sadece müşteriye veya UI tarafına gidecek verileri taşıyan "kargo kolisi" modellerimizdir.
4. **DataAccess Katmanı:** Veritabanı operasyonlarının (Entity Framework Core) yönetildiği depomuzdur.
5. **Business Katmanı:** İş kurallarının (Business Rules) işletildiği mutfaktır. Her kural `BusinessRules` motoru üzerinden modüler olarak kontrol edilir.
6. **WebAPI Katmanı:** Dış dünyanın sistemin backend'i ile haberleştiği, JSON dönen arka uç (Backend) gişesidir.
7. **MVC Katmanı:** Sistemimizin web tarafındaki vitrinidir (Client). WebAPI ile HTTP istekleri (`HttpClient` / `DelegatingHandler`) üzerinden haberleşerek son kullanıcıya ve yöneticilere (Admin) arayüz sunar.
8. **MAUI Katmanı (Client/Mobile):** Projenin cross-platform (Android, iOS, Windows) mobil vitrinidir. MVVM (Model-View-ViewModel) tasarım deseni ile inşa edilmiş olup, WebAPI katmanıyla HTTP üzerinden haberleşerek son kullanıcıya esnek ve hızlı bir mobil deneyim sunar.

## 🤝 Geliştirme Süreci & AI Pair Programming (Eşli Programlama)

Bu proje, modern yazılım endüstrisinin en büyük gücü olan **AI Destekli Pair Programming** vizyonuyla geliştirilmiştir. 

Projedeki kodların tamamı, kas hafızasını güçlendirmek ve mimari disiplini içselleştirmek amacıyla tarafımca **manuel olarak** yazılmıştır. Ancak;
* N-Tier mimarinin tasarlanması,
* SOLID ve Clean Code prensiplerinin projeye entegre edilmesi, 
* Spagetti kodların refactor (temizleme) süreçlerinde, 

**Google Gemini** bir "Senior Mentor ve Kodlama Arkadaşı" olarak aktif danışmanlık yapmış, projenin kurumsal standartlara ulaşmasında omuz omuza bir çalışma yürütülmüştür. 

## 🚀 Kurulum ve Çalıştırma (How to Run)

Projeyi kendi bilgisayarınızda (Local) ayağa kaldırmak için aşağıdaki adımları izleyebilirsiniz:

**1. Gereksinimler (Prerequisites):**
* .NET SDK 
* PostgreSQL (PgAdmin)

**2. Veritabanı Tesisatını Bağlama (Connection String):**
`RentACar.API` klasörünün içindeki `appsettings.json` dosyasını açın ve PostgreSQL bağlantı bilgilerinizi girin:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Port=5432;Database=RentACarDb;User Id=postgres;Password=sizin_sifreniz;"
}
```
(Not: E-posta ve Token gibi hassas veriler güvenlik amacıyla secrets.json (User Secrets) üzerinden yönetilmektedir.)

**3. Şantiyeyi İnşa Etme (Migrations):**
Visual Studio'da Package Manager Console penceresini açın. Üst kısımdaki Default project menüsünden `RentACar.DataAccess` katmanını seçerek tabloları oluşturun:

```powershell
Update-Database
```
**4. Veritabanı Tohumlama (Data Seeding) ve Varsayılan Admin Hesabı:**
Proje ilk kez ayağa kalktığında, Update-Database komutu çalıştığı an sistem otomatik olarak test süreçlerini kolaylaştırmak için veritabanına varsayılan bir Admin yetkilisi tohumlar (Seed Data). Ekstra bir SQL sorgusu yazmanıza gerek yoktur.

* Email: `admin@rentacar.com`
* Şifre: `Admin123`

> ⚠️ **GÜVENLİK UYARISI:** Bu kimlik bilgileri (Default Credentials) yalnızca geliştirme (Development) ve test ortamlarında sistemi hızlıca ayağa kaldırmak için seedlenmiştir (tohumlanmıştır). Projeyi canlı (Production) sunucuya taşırken veritabanı üzerinden bu şifrenin güçlü bir hash ile güncellenmesi veya bu test hesabının silinmesi mimari bir zorunluluktur.

**5. Projeyi Başlatma:**
`RentACar.API` projesini başlangıç projesi (Startup Project) olarak ayarlayın ve **F5** ile çalıştırın.

## 👨‍💻 Geliştirici
**Buğra Balım** - *Management Information Systems (MIS) Student & Backend Developer*

[GitHub Profilim](https://github.com/bugrabalim11)

---
*Not: Bu proje, sektör standartlarında kod kalitesi ve mimari disiplin elde etmek amacıyla sürekli olarak refactor edilmekte ve geliştirilmektedir.*
