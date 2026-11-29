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
## Ekran Görüntüleri

### Haftalık Maç Sonuçları
![Haftalık maç sonuçları]<img width="1907" height="975" alt="Ekran görüntüsü 2026-11-29 191303" src="https://github.com/user-attachments/assets/300dd2eb-1e22-450d-a036-88dbd3cf5e10" />


### Fikstür
![Fikstür]<img width="1907" height="972" alt="Ekran görüntüsü 2026-11-29 191439" src="https://github.com/user-attachments/assets/c1d1e915-c101-4e23-ae45-06d9c2ee0499" />



### Puan Durumu
![Puan durumu]<img width="1908" height="972" alt="Ekran görüntüsü 2026-11-29 191345" src="https://github.com/user-attachments/assets/a72ddbb2-1be1-49ff-b81f-9f77b03ddde3" />


### Maç Detayı
![Maç detayı]
<img width="1911" height="972" alt="Ekran görüntüsü 2026-11-29 191603" src="https://github.com/user-attachments/assets/046ef200-3203-462e-afc2-73b989995500" />
<img width="1908" height="968" alt="Ekran görüntüsü 2026-11-29 191639" src="https://github.com/user-attachments/assets/74d7c711-9b90-43da-8dbb-d7ab6d13d9e5" />


## Not

Bu proje eğitim ve portföy amacıyla geliştirilmiştir.
