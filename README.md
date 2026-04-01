# 🎬 Movie API

Простой ASP.NET Core Web API для работы с фильмами и актёрами.

---

## 🚀 Запуск

```bash
dotnet restore MovieApi.csproj
dotnet build MovieApi.csproj
dotnet ef migrations add Init --project MovieApi.csproj
dotnet ef database update --project MovieApi.csproj
dotnet run --project MovieApi.csproj
```

---

## 📌 API

### Получить фильмы

GET

```
/api/movies
```

### Получить актёров

GET

```
/api/actors
```

### Создать актёра

POST

```
/api/actors
```

```json
{
  "name": "Leonardo DiCaprio",
  "birthYear": 1974
}
```

---

### Создать фильм

POST

```
/api/movies
```

```json
{
  "title": "Inception",
  "year": 2010,
  "genre": "Sci-Fi",
  "description": "Описание",
  "actors": [
    { "actorId": 1, "role": "Главная роль" }
  ]
}
```

## 🛠 Технологии

* ASP.NET Core
* Entity Framework Core
* SQLite
