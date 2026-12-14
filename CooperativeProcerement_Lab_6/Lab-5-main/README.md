# CooperativeProcurement

[![.NET Build, Test and Publish](https://github.com/Konstantin2307/CooperativeProcurement/actions/workflows/dotnet-build.yml/badge.svg)](https://github.com/Konstantin2307/CooperativeProcurement/actions/workflows/dotnet-build.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)
[![.NET](https://img.shields.io/badge/.NET-8.0-purple.svg)](https://dotnet.microsoft.com/)
[![Docker](https://img.shields.io/badge/Docker-ready-blue.svg)](https://www.docker.com/)

> Учебный проект кейсового задания в рамках изучения инструментальных средств разработки программного обеспечения.
> Информационная система для автоматизации процессов закупок потребительского кооператива.

---

## 📋 Содержание

- [О проекте](#-о-проекте)
- [Возможности](#-возможности)
- [Архитектура](#-архитектура)
- [Технологии](#-технологии)
- [Структура проекта](#-структура-проекта)
- [Быстрый старт](#-быстрый-старт)
- [API](#-api)
- [Тестирование](#-тестирование)
- [Качество кода](#-качество-кода)
- [CI/CD](#-cicd)
- [Скриншоты](#-скриншоты)
- [Автор](#-автор)
- [Лицензия](#-лицензия)

---

## 📖 О проекте

**CooperativeProcurement** — это веб-API для управления закупками потребительского кооператива. Проект демонстрирует применение современных инструментов разработки: многослойной архитектуры, систем контроля версий, синтаксического, семантического и статического анализа, CI/CD и контейнеризации.

**Цель проекта:** получить практические навыки разработки программного обеспечения с использованием профессиональных инструментов.

**Учебная дисциплина:** Инструментальные средства разработки программного обеспечения.

---

## ✨ Возможности

- [x] Создание заказов на закупку
- [x] Просмотр списка всех заказов
- [x] Получение заказа по идентификатору
- [x] Обновление статуса заказа (Draft, Submitted, Received)
- [x] Удаление заказов
- [x] Расчет общей суммы заказов
- [x] Хранение данных в JSON-файле (без БД)
- [x] Валидация входных данных
- [x] XML-документация для публичных методов
- [x] Модульные тесты (xUnit + Moq)
- [x] Статический анализ (StyleCop, SonarAnalyzer)
- [x] CI/CD (GitHub Actions)
- [x] Контейнеризация (Docker)

---

## 🏗 Архитектура

Проект построен по принципу **многослойной архитектуры** (Layered Architecture) с разделением ответственности:

- CooperativeProcurement.WebAPI (ASP.NET Core Web API) — контроллеры, DTO, маршрутизация
- CooperativeProcurement.Infrastructure (Class Library) — реализация доступа к данным (JSON)
- CooperativeProcurement.Core (Class Library) — доменные модели, интерфейсы, сервисы
- CooperativeProcurement.Analyzers (Class Library) — синтаксический, семантический анализ кода (Roslyn)
- CooperativeProcurement.Tests (xUnit Test Project) — модульные тесты

**Слои:**

| Слой | Назначение | Зависимости |
|------|-----------|-------------|
| **Core** | Доменные модели, интерфейсы, бизнес-логика | Нет |
| **Infrastructure** | Реализация репозиториев (JSON) | Core |
| **WebAPI** | REST API, контроллеры | Core, Infrastructure |
| **Analyzers** | Синтаксический, семантический анализ кода | Core, Infrastructure, WebAPI |
| **Tests** | Модульные тесты | Core, Infrastructure |

---

## 🛠 Технологии

| Технология | Версия | Назначение |
|-----------|--------|-----------|
| [.NET](https://dotnet.microsoft.com/) | 8.0 | Платформа разработки |
| [ASP.NET Core](https://learn.microsoft.com/aspnet/core/) | 8.0 | Веб-фреймворк |
| [xUnit](https://xunit.net/) | 2.5+ | Модульное тестирование |
| [Moq](https://github.com/moq/moq4) | 4.20+ | Mock-объекты |
| [FluentAssertions](https://fluentassertions.com/) | 8.11+ | Читаемые проверки |
| [StyleCop.Analyzers](https://github.com/DotNetAnalyzers/StyleCopAnalyzers) | 1.1.118 | Статический анализ стиля |
| [SonarAnalyzer.CSharp](https://github.com/SonarSource/sonar-dotnet) | 10.x | Анализ качества кода |
| [Roslyn](https://learn.microsoft.com/dotnet/csharp/roslyn-sdk/) | 4.13+ | Синтаксический анализ |
| [Docker](https://www.docker.com/) | 24+ | Контейнеризация |
| [GitHub Actions](https://github.com/features/actions) | — | CI/CD |

---

## 📁 Структура проекта
CooperativeProcurement/
├── .github/
│ └── workflows/
│ └── dotnet-build.yml # CI/CD workflow
├── CooperativeProcurement.Core/ # Доменный слой
│ ├── Models/
│ │ ├── OrderItem.cs
│ │ ├── OrderStatus.cs
│ │ └── PurchaseOrder.cs
│ ├── Interfaces/
│ │ └── IPurchaseOrderRepository.cs
│ └── Services/
│ └── PurchaseOrderService.cs
├── CooperativeProcurement.Infrastructure/ # Инфраструктурный слой
│ └── Repositories/
│ └── JsonPurchaseOrderRepository.cs
├── CooperativeProcurement.WebAPI/ # Слой представления
│ ├── Controllers/
│ │ └── PurchaseOrdersController.cs
│ └── Program.cs
├── CooperativeProcurement.Tests/ # Модульные тесты
│ ├── Models/
│ │ ├── OrderItemTests.cs
│ │ └── PurchaseOrderTests.cs
│ └── Services/
│ └── PurchaseOrderServiceTests.cs
├── CooperativeProcurement.Analyzers/ # Roslyn-анализаторы
│ ├── Analyzers/
│ │ ├── MethodCommentAnalyzer.cs
│ │ └── CustomAnalyzer.cs
│ ├── Data/
│ ├── Services/
│ └── Program.cs
├── .dockerignore
├── .editorconfig # Правила стиля кода
├── .gitignore
├── Dockerfile # Контейнеризация
├── CooperativeProcurement.sln
└── README.md


---

## 🚀 Быстрый старт

### Требования

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Git](https://git-scm.com/downloads)
- [Docker Desktop](https://www.docker.com/products/docker-desktop) (опционально, для контейнеризации)

### Клонирование репозитория

```bash
git clone https://github.com/Konstantin2307/CooperativeProcurement.git
cd CooperativeProcurement

# Восстановление зависимостей
dotnet restore

# Сборка
dotnet build -c Release

# Запуск тестов
dotnet test

# Запуск API
dotnet run --project CooperativeProcurement.WebAPI

После запуска API будет доступно по адресам:
API: http://localhost:5000/api/purchaseorders
Swagger UI: http://localhost:5000/swagger (в Development)

# Сборка образа
docker build -t cooperativeprocurement:latest .

# Запуск контейнера
docker run -d -p 8080:8080 -e ASPNETCORE_ENVIRONMENT=Development --name coop-api cooperativeprocurement:latest

# Проверка
docker logs coop-api

Создание заказа:

curl -X POST http://localhost:8080/api/purchaseorders \
  -H "Content-Type: application/json" \
  -d '{
    "supplierName": "ООО Ромашка",
    "items": [
      {"name": "Молоко", "quantity": 10, "unitPrice": 85.50},
      {"name": "Хлеб", "quantity": 20, "unitPrice": 45.00}
    ]
  }'

Получение всех заказов: curl http://localhost:8080/api/purchaseorders

Обновление статуса:

curl -X PUT http://localhost:8080/api/purchaseorders/{id}/status \
  -H "Content-Type: application/json" \
  -d '{"status": 1}'

Модели данных
PurchaseOrder:

{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "supplierName": "ООО Ромашка",
  "orderDate": "2024-01-15T12:34:56Z",
  "items": [],
  "totalAmount": 1755.00,
  "status": 0
}

🧪 Тестирование

Запуск тестов

dotnet test CooperativeProcurement.Tests/CooperativeProcurement.Tests.csproj

Запуск с покрытием

dotnet test --collect:"XPlat Code Coverage" --results-directory ./TestResults

Генерация HTML-отчета покрытия

# Установка ReportGenerator
dotnet tool install -g dotnet-reportgenerator-globaltool

# Генерация отчета
reportgenerator -reports:"./TestResults/**/coverage.cobertura.xml" -targetdir:"./TestResults/CoverageReport" -reporttypes:Html

