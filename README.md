# 🚀 ShopMicro - Microservices E-Commerce Platform

[English](#english) | [Türkçe](#türkçe)

---

## English

**ShopMicro** is a modern, scalable e-commerce application built on a **Microservices Architecture** using the **.NET** ecosystem. The project demonstrates the core principles of distributed systems, decentralized data management, and asynchronous event-driven communication.

### 🛠️ Tech Stack & Architecture
* **Backend:** C#, ASP.NET Core Web API, .NET 8/9
* **Frontend:** ASP.NET Core MVC (WebUI)
* **API Gateway:** YARP (Yet Another Reverse Proxy)
* **Message Broker:** RabbitMQ & MassTransit
* **ORM & Database:** Entity Framework Core, SQL Server (MS SQL)
* **Containerization:** Docker

### ✨ Key Features
* **API Gateway (YARP):** Act as a single entry point that dynamically routes client requests to corresponding backend microservices.
* **Database per Service:** Adheres to the microservices database pattern. Each service (Identity, Catalog, Cart, Order) manages its own isolated SQL Server database to ensure loose coupling.
* **Event-Driven Communication:** Asynchronous inter-service communication handled via **RabbitMQ** and **MassTransit** (e.g., publishing `OrderCreatedEvent` to trigger downstream order processing).
* **Identity API:** Manages secure user authentication, registration, and token-based authorization.
* **Catalog API:** Handles product management, category structures, and stock listings.
* **Cart & Order APIs:** Manages real-time shopping cart states and processes asynchronous order workflows.

### ⚙️ Getting Started & Prerequisites

To run this project locally, you need to set up the Message Broker (RabbitMQ) and configure the database connection strings.

#### 1. Run RabbitMQ via Docker
The microservices communicate asynchronously through RabbitMQ. Run the following command in your terminal to start RabbitMQ with the management dashboard enabled:

```bash
docker run -d --name rabbitmq -p 5672:5672 -p 15672:15672 rabbitmq:3-management
🌐 After running the container, you can access the RabbitMQ management dashboard at http://localhost:15672 (Default login: guest / guest).

2. SQL Server Connection Configuration
Each microservice has its own independent database. Open the appsettings.json file inside each API project and update the Server parameter with your own local SQL Server instance name:

JSON
"ConnectionStrings": {
  "DefaultConnection": "Server=YOUR_SERVER_NAME;Database=ShopMicro_Identity;Trusted_Connection=True;TrustServerCertificate=True"
}
3. Database Migrations
Open the Package Manager Console in Visual Studio, select each API project as the Default Project, and run the database update command to automatically generate the separate databases:

PowerShell
Update-Database
Türkçe
ShopMicro, .NET ekosistemi kullanılarak Mikroservis Mimarisi mimarisiyle geliştirilmiş modern ve ölçeklenebilir bir e-ticaret uygulamasıdır. Bu proje; dağıtık sistemler, merkeziyetsiz veri yönetimi ve asenkron olay tabanlı (event-driven) iletişim süreçlerinin temel prensiplerini uygulamalı olarak göstermektedir.

🛠️ Teknolojiler ve Mimari
Backend (Arka Plan): C#, ASP.NET Core Web API, .NET 8/9

Frontend (Arayüz): ASP.NET Core MVC (WebUI)

API Gateway: YARP (Yet Another Reverse Proxy)

Message Broker (Mesaj Kuyruğu): RabbitMQ & MassTransit

ORM & Veritabanı: Entity Framework Core, SQL Server (MS SQL)

Konteynerleştirme: Docker

✨ Öne Çıkan Özellikler
API Gateway (YARP): İstemciden gelen tüm istekleri tek bir merkezden karşılar ve dinamik olarak ilgili arka plan mikroservislerine yönlendirir.

Servis Başına Veritabanı (Database per Service): Gevşek bağlılığı (loose coupling) en üst düzeye çıkarmak amacıyla her servis (Identity, Catalog, Cart, Order) yalnızca kendine ait, bağımsız bir SQL Server veritabanını yönetir.

Olay Tabanlı İletişim (Event-Driven): Servisler arasındaki asenkron iletişim RabbitMQ ve MassTransit köprüsüyle sağlanır (Örn: Sipariş geçildiğinde yayınlanan OrderCreatedEvent ile tetiklenen sipariş süreçleri).

Identity API: Güvenli kullanıcı kaydı, girişi ve token tabanlı yetkilendirme süreçlerini yürütür.

Catalog API: Ürün yönetimi, kategori yapıları ve stok listelemelerini yönetir.

Cart & Order APIs: Anlık sepet durumlarını yönetir ve sipariş akışlarını asenkron olarak işler.

⚙️ Gereksinimler & Kurulum
Projeyi yerel bilgisayarınızda sorunsuz çalıştırmak için Mesaj Kuyruğu'nu (RabbitMQ) başlatmanız ve veritabanı bağlantı adreslerini düzenlemeniz gerekmektedir.

1. RabbitMQ'yu Docker Üzerinden Çalıştırma
Mikroservislerin birbiriyle asenkron haberleşebilmesi için RabbitMQ gereklidir. Terminal veya CMD ekranınızda şu komutu çalıştırarak yönetim paneli aktif bir RabbitMQ konteyneri ayağa kaldırın:

Bash
docker run -d --name rabbitmq -p 5672:5672 -p 15672:15672 rabbitmq:3-management
🌐 Konteyner çalıştıktan sonra http://localhost:15672 adresinden RabbitMQ yönetim paneline erişebilirsiniz (Varsayılan giriş bilgileri: guest / guest).

2. SQL Server Bağlantı Ayarları
Her mikroservisin kendine ait bağımsız bir veritabanı vardır. Her bir API projesinin içindeki appsettings.json dosyasını açarak Server kısmını kendi yerel SQL Server sunucu adınızla değiştirin:

JSON
"ConnectionStrings": {
  "DefaultConnection": "Server=KENDI_SERVER_ADINIZ;Database=ShopMicro_Identity;Trusted_Connection=True;TrustServerCertificate=True"
}
3. Veritabanı Tablolarının Oluşturulması
Visual Studio üzerinden Package Manager Console ekranını açın, her bir API projesini sırayla Default Project olarak seçip şu komutla veritabanlarını oluşturun:

PowerShell
Update-Database
