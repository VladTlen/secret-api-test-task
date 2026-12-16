# Тестовое задание

- `Task1_SecretsApi` - ASP.NET Core Web API (.NET 10) для одноразовых секретов
- `task2.sql`, `task3.sql` - SQL-запросы (Microsoft SQL Server, T-SQL)

Запуск задания 1:

```powershell
cd Task1_SecretsApi
dotnet run --project SecretsApi
dotnet test
```

Swagger: http://localhost:5277/swagger

Требования: .NET 10 SDK. Для первой сборки нужен NuGet (Swashbuckle); тестовый проект можно отключить, но зависимость API от Swashbuckle останется
