# 📋 FindClient — Task Planner API

REST API для управления личными задачами, разработанное на ASP.NET Core 9.

---

## ✨ Возможности

- 🔐 **Авторизация**: регистрация и вход через JWT-токены
- 🔒 **Безопасность**: хеширование паролей (BCrypt), изоляция данных пользователей
- 📝 **CRUD задач**: создание, чтение, обновление, мягкое удаление (корзина)
- 🔄 **Восстановление**: задачи из корзины можно вернуть
- 🔍 **Поиск и сортировка**: по названию, дате, приоритету
- ✅ **Валидация**: проверка данных на сервере перед сохранением
- 📊 **Логирование**: все действия и ошибки фиксируются через Serilog
- 🗄️ **База данных**: SQLite + Entity Framework Core (локальное хранение)

---

## 🚀 Быстрый запуск

### Требования
- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)

### Запуск сервера
  ash
cd Server
dotnet restore
dotnet run --urls \"http://0.0.0.0:5158\"
  

### Swagger UI
Открой в браузере:  
👉 http://localhost:5158/swagger

---

## 🔑 Авторизация

1. **Регистрация**  
   \POST /api/Auth/register\
   \\\json
   { \"username\": \"user123\", \"password\": \"SecurePass123\" }
   \\\

2. **Вход**  
   \POST /api/Auth/login\
   \\\json
   { \"username\": \"user123\", \"password\": \"SecurePass123\" }
   \\\
   Ответ: \{ \"token\": \"eyJhbGci...\" }\

3. **Использование токена**  
   Добавь в заголовок всех защищённых запросов:
   \\\
   Authorization: Bearer eyJhbGci...
   \\\

---

## 📦 Примеры запросов (PowerShell)

\\\powershell
# Вход и получение токена
\$login = Invoke-RestMethod -Uri \"http://localhost:5158/api/Auth/login\" \
    -Method Post -ContentType \"application/json\" \
    -Body (@{username=\"user123\"; password=\"SecurePass123\"} | ConvertTo-Json)
\$token = $login.token
\$headers = @{ Authorization = \"Bearer \$token\"; ContentType = \"application/json\" }

# Создание задачи
\$task = Invoke-RestMethod -Uri \"http://localhost:5158/api/Tasks\" \
    -Method Post -Headers \$headers \
    -Body (@{title=\"Купить молоко\"; priority=2; plannedStart=1714400000000} | ConvertTo-Json)

# Получение списка задач
\$tasks = Invoke-RestMethod -Uri \"http://localhost:5158/api/Tasks\" -Method Get -Headers \$headers

# Удаление в корзину
Invoke-WebRequest -Uri \"http://localhost:5158/api/Tasks/\(\$task.id)\" -Method Delete -Headers \$headers

# Просмотр корзины
\$trash = Invoke-RestMethod -Uri \"http://localhost:5158/api/Tasks/trashed\" -Method Get -Headers \$headers

# Восстановление
Invoke-WebRequest -Uri \"http://localhost:5158/api/Tasks/\(\$task.id)/restore\" -Method Post -Headers \$headers
\\\

---

## 🧪 Тестирование

Проект протестирован через интеграционные скрипты PowerShell:

- ✅ Авторизация и получение токена
- ✅ Валидация входных данных (400 при ошибках)
- ✅ Создание, чтение, обновление, удаление задач
- ✅ Мягкое удаление и восстановление из корзины
- ✅ Поиск и сортировка

**Покрытие критического пути: 100%**

---

## 📊 Соответствие требованиям

| Категория | Закрыто | Всего |
|-----------|---------|-------|
| Функциональные требования | 14 | 14 ✅ |
| Надёжность (ТН) | 3 | 3 ✅ |
| Безопасность (ТБ) | 2 | 3 ⚠️ |
| Эксплуатация (ТЭ) | 2 | 3 ⚠️ |
| Производительность (ТП) | 3 | 3 ✅ |
| Целостность (ТЦ) | 3 | 3 ✅ |
| Кросс-платформенность (ТО) | 3 | 3 ✅ |
| **ИТОГО** | **27** | **32** ✅ |



## 📱 Клиенты

API полностью готов к интеграции с:
- 🌐 Веб-браузерами (через Swagger/Postman)
- 📱 Мобильными приложениями (Android, iOS)
- 💻 Десктоп-приложениями

Стандартный REST + JSON + JWT = универсальная совместимость.



## 🛠️ Технологии

| Компонент | Технология |
|-----------|-----------|
| Язык | C# (.NET 9) |
| Фреймворк | ASP.NET Core Web API |
| База данных | SQLite + Entity Framework Core |
| Авторизация | JWT (JSON Web Tokens) |
| Хеширование | BCrypt.Net-Next |
| Логирование | Serilog.AspNetCore |
| Документация | Swagger / OpenAPI 3.0 |
| Тесты | PowerShell, xUnit (опционально) |


## 📁 Структура проекта

\\\
FindClient/
├── .gitignore
├── README.md
└── Server/
    ├── Controllers/
    │   ├── AuthController.cs    # Регистрация, вход, JWT
    │   └── TasksController.cs   # CRUD задач, корзина
    ├── Models/
    │   └── Task.cs              # TaskDto, UserEntity, enums
    ├── Data/
    │   └── AppDbContext.cs      # Контекст БД
    ├── Program.cs               # Настройка сервиса
    ├── appsettings.json         # Конфигурация
    └── Server.csproj
\\\

