# Delivery Orders

Простое веб-приложение для приемки заказов на доставку.

## Возможности приложения
В приложении реализована функциональность:
* **Создания заказов**
* **Просмотр списка заказов**
* **Просмотр списка карточки заказа**

## Технологии

* ASP.NET 9 Web API
* React + TypeScript
* Entity Framework Core
* PostgreSQL
* Docker / Docker Compose

## Как запустить проект

### 1. Установка Docker

Для запуска необходимы Docker и Docker Compose.

### 2. Склонируйте репозиторий

```bash
git clone <URL_репозитория>
cd DeliveryOrders
```

### 3. Запустите приложение

Из корня проекта выполните:

```bash
docker compose up --build
```

Команда соберет и запустит все контейнеры:

* PostgreSQL
* backend API
* frontend

### 4. Откройте приложение

После запуска открыть прилоежние на [http://localhost:3000](http://localhost:3000)

## Остановка проекта

Чтобы остановить контейнеры, выполните:

```bash
docker compose down
```

Если нужно удалить еще и данные базы данных:

```bash
docker compose down -v
```

Ниже текст, который можно добавить в `README.md` после раздела запуска.

## Структура проекта

```text
DeliveryOrders
│
├── src/
│   ├── Delivery.Core             # Доменная модель и контракты
│   ├── Delivery.Application      # Бизнес-логика приложения
│   ├── Delivery.Infrastructure   # Работа с PostgreSQL и Entity Framework Core
│   └── Delivery.Web              # ASP.NET Web API
│
├── frontend/                     # React + TypeScript + Vite
│
├── docker-compose.yml            # Запуск всех сервисов
├── DeliveryOrders.sln            # Решение Visual Studio
└── README.md
```

### Backend

Серверная часть реализована на **ASP.NET 9 Web API** и разделена на четыре проекта:

* **Delivery.Core** — доменная модель приложения, сущности и интерфейсы репозиториев.
* **Delivery.Application** — сервисы приложения и бизнес-логика.
* **Delivery.Infrastructure** — реализация репозиториев, `DbContext`, конфигурации Entity Framework Core и миграции базы данных.
* **Delivery.Web** — HTTP API, контроллеры, DTO, маппинг моделей и настройка приложения.

### Frontend

Клиентская часть разработана с использованием **React**, **TypeScript** и **Vite**.

Реализованы три страницы:

* **Создание заказа** — форма оформления нового заказа.
* **Список заказов** — просмотр всех созданных заказов.
* **Карточка заказа** — просмотр подробной информации о выбранном заказе.

Взаимодействие с сервером осуществляется через REST API с использованием библиотеки **Axios**.

## Интерфейс приложения

Ниже приведены основные окна приложения.

### Создание заказа

![alt text](.imgs/image.png)

### Список заказов

![alt text](.imgs/image-2.png)

### Просмотр информации о заказе

![alt text](.imgs/image-1.png)





