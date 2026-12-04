# Практическая работа: слоистая архитектура интернет-магазина

## Что изменено
Проект исходной практической работы сохранён: ASP.NET Core MVC + Web API, SQL Server, сущности User, Category, Product, CartItem, Order, OrderItem. API переведён на слои:
- `Repositories` — `IRepository<T>` и `Repository<T>`, единственное место обычного CRUD-доступа к `AppDbContext`;
- `Services` — generic CRUD-сервис и `OrderService` с бизнес-правилами;
- `Controllers/Api` — тонкие API-контроллеры, переводящие `ServiceResult` в HTTP;
- `Mapping/MappingProfile.cs` — AutoMapper-конфигурация; старые ручные ProductMapper и подобные удалены;
- `Dto` — отдельные DTO для чтения/создания/полного и частичного обновления.

Все шесть существующих сущностей подключены к CRUD API: products, categories, users, cartitems, orders, orderitems. Для списков возвращается `X-Total-Count`; GET возвращает 200/404, POST — 201, PUT/PATCH — 204/404, DELETE — 204/404.

## Связи и бизнес-операция
В предметной области есть связи Category 1:N Product, User 1:N Order, Order 1:N OrderItem.
Добавлено поле `Product.Stock` и сущность `OrderOperation` (пользователь, заказ, время создания, время закрытия, признак активности).

- `POST /api/orders/checkout/{userId}` — проверяет корзину и остатки, уменьшает Stock, создаёт Order, OrderItems и OrderOperation, очищает корзину.
- `POST /api/orders/{orderId}/cancel` — находит активную операцию, возвращает Stock, переводит заказ в отменённый статус и закрывает запись события. Если активной записи нет, возвращается 404.

В обеих операциях изменения выполняются в одном scoped `AppDbContext` и сохраняются ровно одним вызовом `SaveChangesAsync`. Отдельного UnitOfWork и явных транзакций нет. EF Core оборачивает один SaveChanges в транзакцию при необходимости.

## Обновление существующей базы данных
Строка подключения сохранена из исходного проекта (`appsettings.json`). Важно: `EnsureCreated()` не меняет схему уже существующей БД. Перед запуском один раз выполните `Database/Upgrade_ShopDb_Pr8.sql` в SQL Server Management Studio на той же базе, которая указана в `DefaultConnection`. Скрипт добавляет Stock и OrderOperations безопасно при повторном запуске.

После этого откройте solution в Visual Studio и выполните восстановление NuGet-пакетов, затем запустите проект. Swagger доступен в Development.

## DI и время жизни
`AppDbContext`, репозитории и сервисы зарегистрированы как Scoped. Это соответствует времени жизни EF Core DbContext: один HTTP-запрос получает общий контекст, изменения отслеживаются вместе и могут быть сохранены одним вызовом SaveChangesAsync. AutoMapper зарегистрирован через DI.

## Примечания
Остальные MVC-страницы и административная часть оставлены в проекте, чтобы не ломать исходное приложение. Для практической работы новые API-контроллеры не обращаются к DbContext напрямую.
