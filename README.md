# Forum — ASP.NET Core Web API + React (Vite)

Тестовое задание: форум с темами и древовидными комментариями, авторизацией и ролевой моделью (Admin/User).

## Стек
- Backend: ASP.NET Core Web API (.NET 6+)
- ORM: Entity Framework Core
- DB: PostgreSQL
- Auth: Cookie Authentication
- Frontend: React (Vite), JavaScript

## Архитектура (слои)
Backend (один проект, разделение по слоям папками):
- `Entities/` — доменные модели (User, Topic, Comment)
- `Data/` — DbContext и конфигурация EF (ForumDbContext), сидер Admin
- `Services/` — бизнес-логика (AuthService, TopicService, CommentService)
- `DTO/` — запросы/ответы
- `Controllers/` — API-контроллеры
- `Middlewares/` — обработка ошибок (ExceptionMiddleware)

Frontend:
- `frontend/forum-ui/src/pages/` — страницы (Topics, Topic, Login, Register)
- `frontend/forum-ui/src/ui/` — компоненты (дерево комментариев)
- `frontend/forum-ui/src/api.js` — клиент для API

## Реализовано по ТЗ
### Регистрация/логин
- Регистрация (email/пароль/имя)
- Логин по email/паролю
- Пароль хранится как bcrypt-хэш
- Cookie-сессия сохраняется между перезагрузками

### Роли
- Admin: может редактировать/удалять любые комментарии
- User: читает любые, редактирует/удаляет только свои

### Темы
- Пагинация списка тем
- Создание темы (только авторизованный пользователь)
- Запрет дублей по Title (проверка + unique index)

### Комментарии
- Дерево комментариев (неограниченная вложенность)
- Reply на комментарий
- Сворачивание/разворачивание веток
- Счётчик прямых ответов
- Редактирование с отметкой “edited”
- Отображение автора темы/комментариев по имени

## Запуск проекта локально

### Требования
- .NET SDK 8/9 (или 6+)
- PostgreSQL
- Node.js 18+

---

## Backend

### 1) Создать БД
Создайте БД в PostgreSQL, например `forum_db`.

### 2) Настроить строку подключения
Файл: `appsettings.json`

Пример:
```json
{
  "ConnectionStrings": {
    "Default": "Host=localhost;Port=5432;Database=forum_db;Username=postgres;Password=YOUR_PASSWORD"
  }
}
```



 ### 3) Применить миграции
В Visual Studio - Package Manager Console:
Update-Database -Context ForumDbContext
Или CLI (в папке с .csproj):
dotnet ef database update --context ForumDbContext
### 4) Запустить backend
Visual Studio: F5
или CLI:
dotnet run
Swagger:
https://localhost:7185/swagger
## Frontend
### 1) Установить зависимости
cd frontend/forum-ui
npm install
### 2) Настроить API URL
Создайте .env (локально) по примеру:
frontend/forum-ui/.env.example
VITE_API_BASE=https://localhost:7185
### 3) Запуск
npm run dev
## Frontend:
http://localhost:3000
Примеры запросов (curl)
Register
curl -X POST "https://localhost:7185/api/auth/register" \
  -H "Content-Type: application/json" \
  -d "{\"Email\":\"user@mail.com\",\"Password\":\"user123\",\"Name\":\"User\"}"
Login (с cookie)
curl -X POST "https://localhost:7185/api/auth/login" \
  -H "Content-Type: application/json" \
  -c cookies.txt \
  -d "{\"Email\":\"admin@mail.com\",\"Password\":\"admin123\"}"
Me
curl "https://localhost:7185/api/auth/me" -b cookies.txt
Topics (paged)
curl "https://localhost:7185/api/topics?page=1&pageSize=10"
Create topic (auth)
curl -X POST "https://localhost:7185/api/topics" \
  -H "Content-Type: application/json" \
  -b cookies.txt \
  -d "{\"title\":\"My topic\",\"description\":\"Hello\"}"
Comments tree
curl "https://localhost:7185/api/topics/<TOPIC_ID>/comments"
Add comment
curl -X POST "https://localhost:7185/api/topics/<TOPIC_ID>/comments" \
  -H "Content-Type: application/json" \
  -b cookies.txt \
  -d "{\"content\":\"Root comment\",\"parentCommentId\":null}"
Edit comment
curl -X PUT "https://localhost:7185/api/comments/<COMMENT_ID>" \
  -H "Content-Type: application/json" \
  -b cookies.txt \
  -d "{\"content\":\"Updated\"}"
Delete comment
curl -X DELETE "https://localhost:7185/api/comments/<COMMENT_ID>" -b cookies.txt

## Примечания
.env не коммитится, вместо него есть .env.example
