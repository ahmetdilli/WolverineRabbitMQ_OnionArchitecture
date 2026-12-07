
# WolverineRabbitMQ

Bu proje, ASP.NET Core Web API üzerinde çalışan, Wolverine ile RabbitMQ mesajlaşma altyapısını kullanan ve FluentEmail ile e-posta gönderimi yapan örnek bir uygulamadır. Kullanıcı oluşturma işlemi sırasında bir domain event yayınlanır ve RabbitMQ kuyruk üzerinden işlenir.

## Proje Hakkında

- ASP.NET Core Web API
- .NET 8 / ASP.NET Core
- Wolverine + RabbitMQ
- FluentEmail + SMTP4Dev
- Entity Framework Core InMemory Database
- Clean Architecture / Layered structure

## Çözüm Yapısı

- `WolverineRabbitMQ.API` : API katmanı
- `WolverineRabbitMQ.Application` : Application katmanı, komutlar ve DTO'lar
- `WolverineRabbitMQ.Domain` : Domain modelleri ve event/handler tanımları
- `WolverineRabbitMQ.Infrastructure` : Repository, UnitOfWork ve DI kayıtları
- `WolverineRabbitMQ.AppHost` : RabbitMQ servisini çalışan uygulamaya bağlayan Aspire host

## Ana Akış

1. API üzerinden kullanıcı eklenir.
2. `UserCreateCommand` ile kullanıcı kaydı oluşturulur.
3. Kullanıcı başarılı şekilde kaydedildikten sonra `UserRegistered` event'i yayınlanır.
4. Wolverine RabbitMQ consumer bunu dinler.
5. `UserRegisteredHandler` çalışır ve e-posta gönderir.

## Gereksinimler

- .NET SDK 8+
- Docker Desktop
- RabbitMQ (opsiyonel olarak Docker ile çalıştırılabilir)

## Çalıştırma Adımları

### 1) Çözümü çalıştır

```bash
dotnet restore
dotnet build
```

### 2) RabbitMQ çalıştırma

Docker ile RabbitMQ çalıştırmak için: Veya AppHost u çalıştırırsan Aspirine otomatik container da ayağa kaldırır

```bash
docker run -d --name rabbitmq \
  -e RABBITMQ_DEFAULT_USER=admin \
  -e RABBITMQ_DEFAULT_PASS=1234 \
  -p 5672:5672 \
  -p 15672:15672 \
  rabbitmq:3-management
```

Ardından RabbitMQ yönetim arayüzüne şu adresten erişebilirsiniz:

- http://localhost:15672
- Kullanıcı: `admin`
- Şifre: `1234`

### 3) SMTP4Dev ile e-posta test etme

FluentEmail SMTP gönderimini yerelde test etmek için Docker üzerinde SMTP4Dev kullanılır:

```bash
docker run --name smtp4dev -d -p 3000:80 -p 25:25 rnwood/smtp4dev:latest
```

Sonrasında e-posta arayüzü için:

- http://localhost:3000

Bu ekran üzerinden gönderilen mailleri görebilirsiniz.
 
### 3.1) SMTP4DEV 2. alternatif 
  
  Github Reposu https://github.com/rnwood/smtp4dev buradan kodu local e indirebilirsin daha sonra local de çalıştır
  PowerShell i aç:
  Kurulum Kodu:
    dotnet tool install -g Rnwood.Smtp4dev
  Çalıştırma Kodu:
    smtp4dev
 http://localhost:5000 de ayağa kalkar


### 4) API'yi başlatma

```bash
dotnet run --project WolverineRabbitMQ.API/WolverineRabbitMQ.API.csproj
```

veya .sln üzerinden çözüm çalıştırılabilir.

## API Endpoint'leri

### Kullanıcı listesi

```http
GET /api/User/all
```

### Kullanıcı ekleme

```http
POST /api/User/add
Content-Type: application/json

{
  "name": "Ahmet",
  "email": "ahmetdilli@gmail.com"
}
```

## Notlar

- AppHost projeleri ile RabbitMQ servis bağlantısı otomatik kurulabilir.
- Uygulama şu an in-memory veritabanı kullanmaktadır; production ortamında veritabanı değiştirilebilir.
- E-posta gönderimi yerel ortamda SMTP4Dev ile test edilmektedir.

## Geliştirme İpuçları

- RabbitMQ kuyruk adını veya message configuration'ını değiştirmek istiyorsanız `Program.cs` içindeki Wolverine ayarlarını kontrol edin.
- E-posta ayarları için `AddFluentEmail` ve SMTP host bilgilerini düzenleyin.
- Yeni eventler ve handler'lar ekleyerek sistem genişletilebilir.

---

Bu örnek proje, .NET'te event-driven messaging ile FluentEmail entegrasyonunu öğrenmek için basit ve anlaşılır bir örnek sunar.


