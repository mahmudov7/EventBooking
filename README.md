# EventBooking Platform API
.NET 11, EF Core, PostgreSQL. Проекты: Domain, Application, Infrastructure, WebAPI.

## Запуск
1. Укажите пароль PostgreSQL в WebAPI/appsettings.json (не коммитьте его).
2. `dotnet tool install --global dotnet-ef`
3. `dotnet build`
4. Создайте миграции (ниже).
5. `dotnet run --project WebAPI`, Swagger: http://localhost:5075/swagger

## Три миграции
Временно добавьте в конец `OnModelCreating` (ApplicationDbContext):

```csharp
// A
modelBuilder.Ignore<Domain.Entities.Review>();
modelBuilder.Ignore<Domain.Entities.AttendeeProfile>();
// B
foreach (var entity in modelBuilder.Model.GetEntityTypes())
{
    foreach (var index in entity.GetDeclaredIndexes().Where(i => i.IsUnique || i.Properties.Count > 1).ToList())
        entity.RemoveIndex(index.Properties);
    foreach (var check in entity.GetCheckConstraints().ToList())
        entity.RemoveCheckConstraint(check.ModelName);
}
```

1. С блоками A и B: `dotnet ef migrations add InitialCreate -p Infrastructure -s WebAPI`
2. Удалите A: `dotnet ef migrations add AddReviewsAndProfiles -p Infrastructure -s WebAPI`
3. Удалите B: `dotnet ef migrations add AddIndexesAndConstraints -p Infrastructure -s WebAPI`
4. `dotnet ef database update -p Infrastructure -s WebAPI`

## Принятые решения
- Отмена события отменяет Pending и Paid заказы целиком и возвращает билеты в продажу.
- Заказы выполняются в Serializable-транзакции; при конфликте возвращается 409.
- Даты хранятся в UTC.
