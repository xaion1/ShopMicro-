# 🛒 ShopMicro

[English](#english) | [Türkçe](#türkçe)

---

# English

## About

**ShopMicro** is a simple e-commerce application built with **Microservices Architecture** using the **.NET** ecosystem.

### Technologies

- ASP.NET Core Web API
- ASP.NET Core MVC
- .NET 8 / .NET 9
- Entity Framework Core
- SQL Server
- RabbitMQ
- MassTransit
- YARP
- Docker

### Features

- User Authentication (Identity)
- Product Management (Catalog)
- Shopping Cart
- Order Management
- API Gateway
- Event-Driven Communication

## Getting Started

### 1. Run RabbitMQ

```bash
docker run -d --name rabbitmq -p 5672:5672 -p 15672:15672 rabbitmq:3-management
```

RabbitMQ Management:

```
http://localhost:15672
```

Default Login:

```
Username: guest
Password: guest
```

### 2. Configure SQL Server

Update the connection string in each project's `appsettings.json`.

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=YOUR_SERVER_NAME;Database=ShopMicro_Identity;Trusted_Connection=True;TrustServerCertificate=True"
}
```

### 3. Create Databases

Run the following command for each API project:

```powershell
Update-Database
```

---

# Türkçe

## Hakkında

**ShopMicro**, **.NET** teknolojileri kullanılarak **Mikroservis Mimarisi** ile geliştirilmiş basit bir e-ticaret uygulamasıdır.

### Kullanılan Teknolojiler

- ASP.NET Core Web API
- ASP.NET Core MVC
- .NET 8 / .NET 9
- Entity Framework Core
- SQL Server
- RabbitMQ
- MassTransit
- YARP
- Docker

### Özellikler

- Kullanıcı Yönetimi (Identity)
- Ürün Yönetimi (Catalog)
- Sepet İşlemleri
- Sipariş Yönetimi
- API Gateway
- Event-Driven İletişim

## Kurulum

### 1. RabbitMQ'yu Çalıştırın

```bash
docker run -d --name rabbitmq -p 5672:5672 -p 15672:15672 rabbitmq:3-management
```

Yönetim Paneli:

```
http://localhost:15672
```

Varsayılan Giriş:

```
Kullanıcı Adı: guest
Şifre: guest
```

### 2. SQL Server Bağlantısını Düzenleyin

Her API projesindeki `appsettings.json` dosyasında bulunan bağlantı cümlesini kendi SQL Server sunucunuza göre düzenleyin.

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=SUNUCU_ADINIZ;Database=ShopMicro_Identity;Trusted_Connection=True;TrustServerCertificate=True"
}
```

### 3. Veritabanını Oluşturun

Her API projesi için aşağıdaki komutu çalıştırın:

```powershell
Update-Database
```
