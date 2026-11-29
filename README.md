# GoalZone – Premier League Soccer API

GoalZone, İngiltere Premier League 2023/2024 sezonunun maç sonuçlarını, fikstürünü, puan durumunu ve maç detaylarını gösteren bir ASP.NET Core projesidir.

## Özellikler

- 20 Premier League takımı ve 380 sezon maçı
- Haftaya göre maç sonuçları ve fikstür
- Maç sonuçlarından dinamik olarak hesaplanan puan durumu
- Takımların son 5 maçlık form durumu
- Maç detaylarında skor, olaylar ve istatistikler
- Maç, maç olayı ve istatistik eklemek için yönetim ekranları
- Sportmonks verileriyle takım, fikstür ve seçili maç olaylarının aktarımı

## Kullanılan Teknolojiler

- ASP.NET Core Web API
- ASP.NET Core MVC
- Entity Framework Core
- SQL Server
- HTML, CSS ve JavaScript
- Sportmonks API

## Proje Yapısı

| Proje | Görevi |
| --- | --- |
| `Project5ApiSoccer.WebApi` | Veritabanı işlemleri, API uç noktaları ve veri aktarımı |
| `Project5ApiSoccer.WebUI` | Kullanıcı arayüzü ve yönetim ekranları |

## Kurulum

1. Depoyu bilgisayarınıza indirin ve `Project5ApiSoccer.sln` dosyasını Visual Studio ile açın.
2. SQL Server bağlantı ayarlarını kendi ortamınıza göre yapılandırın.
3. Entity Framework Core migration'larını veritabanına uygulayın.
4. Sportmonks ile veri aktarımı yapacaksanız API anahtarınızı **User Secrets** üzerinden tanımlayın.
5. Web API ve Web UI projelerini birlikte başlatın.

> Sportmonks API anahtarı ve kişisel bağlantı bilgileri depoda paylaşılmaz. Uygulama yerel SQL Server kurulumu gerektirir.

## Veri Kaynağı

Projede kullanılan Premier League 2023/2024 sezon verileri Sportmonks API aracılığıyla alınmıştır. Seçili maçların istatistikleri yönetim ekranından girilmiştir.

## Not

Bu proje eğitim ve portföy amacıyla geliştirilmiştir.
