ReserveWebApi, etkinlik rezervasyonlarını yönetmek için geliştirilmiş bir Web API projesidir. Projenin amacı, kullanıcıların çeşitli etkinlikler için rezervasyon yapabilmesini sağlamak, etkinlik kapasitesini takip etmek ve rezervasyonların güvenli bir şekilde yönetilmesini sağlamaktır.

Bu proje aşağıdaki problemleri çözmektedir:

-Etkinlik kapasitesinin aşılmasını engellemek
-Rezervasyon sırasında kalan kapasitenin doğru şekilde güncellenmesini sağlamak
-Kullanıcıların rollerine göre erişim kontrolü yapmak (Admin/User)
-Rezervasyon süreçlerini güvenli ve verimli şekilde yönetmek

Projede kullanılan teknolojiler:

-ASP.NET Core 8 Web API – API katmanı ve iş mantığı
-Entity Framework Core 8 – Veritabanı işlemleri ve ORM
-PostgreSQL – Veritabanı yönetimi
-Hangfire – Arka plan görevleri (örneğin rezervasyon hatırlatma veya hold işlemleri)
-JWT – Kullanıcı doğrulama ve rol bazlı yetkilendirme


Projenin mimarisi n-layer (çok katmanlı) olarak tasarlanmıştır:

DAL (Data Access Layer) – Veritabanı erişim işlemleri ve transaction yönetimi
BLL (Business Logic Layer) – İş kuralları
API (Presentation Layer) – HTTP endpoint’leri ve kullanıcıya sunum
