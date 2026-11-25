# CinemaBooking — микросервис бронирования билетов в кинотеатр

Курсовой проект на C# (.NET 8): Domain-Driven Design, EF Core (Code First) + PostgreSQL, ASP.NET Core Web API.
Структура и стиль повторяют пример преподавателя (`AuctionTrading`, ветка `GD-236`).

## Структура решения

```
CinemaBooking/
├── CinemaBooking.sln
├── Domain/
│   ├── ERD.png, Use-caseDiagram.png
│   ├── CinemaBooking.ValueObjects/                     ← VO + валидаторы + исключения
│   ├── CinemaBooking.Domain/                           ← сущности, Entity<TId>, enum'ы, доменные исключения, диаграмма классов
│   └── CinemaBooking.Domain.Repositories.Abstractions/ ← IRepository<TEntity,TId> и интерфейсы репозиториев
├── Infrastructure/
│   └── CinemaBooking.Infrastructure.EntityFramework/   ← DbContext, Configurations, RepositoriesEF, Migrations, Seeding
├── Application/
│   ├── CinemaBooking.Application.Models/               ← модели (record class)
│   └── CinemaBooking.Application.Services/             ← сервисы по use case'ам, ApplicationProfile (AutoMapper)
├── Presentation/
│   └── CinemaBooking.WebHost/                          ← контроллеры, Requests/Responses, валидаторы, обработка ошибок
├── DomainApp/                                          ← консольное демо доменной логики
├── ER_diagram.dbml, init.sql, DOMAIN_TO_DATABASE.md
└── README.md
```

## Use case'ы и эндпоинты

Авторизации нет: кто действует, передаётся в запросе (`userId` / `administratorId`).

| Кто | Use case | Запрос | Доменный метод |
|---|---|---|---|
| Пользователь | Просмотреть фильмы | `GET /api/v1/Movies?userId=` | `User.ViewMovies` |
| Пользователь | Просмотреть расписание | `GET /api/v1/Sessions?userId=&movieId=` | `User.ViewSchedule` |
| Пользователь | Выбрать сеанс, просмотреть места | `GET /api/v1/Sessions/{id}/seats?userId=` | `User.ViewSeats` → `User.SelectSession` |
| Пользователь | Забронировать билет: начать бронь | `POST /api/v1/Bookings` | `User.StartBooking` |
| Пользователь | Выбрать место: добавить | `POST /api/v1/Bookings/{id}/seats` | `User.AddSeatToBooking` → `Booking.AddSeat` |
| Пользователь | Выбрать место: убрать | `DELETE /api/v1/Bookings/{id}/seats/{seatId}?userId=` | `User.RemoveSeatFromBooking` → `Booking.RemoveSeat` |
| Пользователь | Забронировать билет: завершить | `POST /api/v1/Bookings/{id}/complete` | `User.CompleteBooking` → `Booking.Complete` |
| Пользователь | Отменить бронирование | `POST /api/v1/Bookings/{id}/cancel` | `User.CancelBooking` → `Booking.Cancel` |
| Пользователь | Просмотреть свои бронирования | `GET /api/v1/Users/{id}/bookings` | `User.Bookings` |
| Администратор | Добавить фильм | `POST /api/v1/Movies` | `Administrator.AddMovie` |
| Администратор | Добавить сеанс | `POST /api/v1/Sessions` | `Administrator.AddSession` |
| Администратор | Обновить сеанс | `PUT /api/v1/Sessions/{id}` | `Administrator.UpdateSession` |
| Администратор | Удалить сеанс | `DELETE /api/v1/Sessions/{id}?administratorId=` | `Administrator.DeleteSession` |
| Администратор | Просмотреть бронирования | `GET /api/v1/Bookings?administratorId=&sessionId=` | `Administrator.ViewBookings` |
| Система (Could have) | Истечение брони через 10 минут | фоновая задача раз в минуту | `Booking.Expire` |

Служебные (только чтение, данные создаёт сидер): `GET /api/v1/Halls`, `/api/v1/Users`, `/api/v1/Administrators`,
а также `GET .../{id}` для фильмов, сеансов и броней.

## Бизнес-правила

- Бронь создаётся без мест в статусе `InProgress` и удерживается `Booking.HOLD_MINUTES = 10` минут. Потом — `Expired`.
- Пока бронь `InProgress` и не истекла, её места заняты для других пользователей.
- При завершении брони ещё раз проверяется, что никто не занял выбранные места. Бронь без мест подтвердить нельзя.
- Отменить бронь может только её владелец и только до начала сеанса.
- Сеансы одного зала не пересекаются по времени.
- Перенести или удалить сеанс можно, только пока он активен, не начался и на него нет активных броней
  (пользователи бронировали места на конкретное время). Удалённый сеанс получает статус `Cancelled`.

Ошибки: нарушение бизнес-правила → **409**, бронь чужого пользователя → **403**, неверные данные → **400**, не найдено → **404**.

## Запуск

Нужно: .NET 8 SDK, PostgreSQL 13+, Visual Studio 2022 (17.12+ для `.http`-файла).

1. Создать БД (один раз): `CREATE DATABASE "CinemaBookingDb";`
2. При необходимости поправить строку подключения в `Presentation/CinemaBooking.WebHost/appsettings.json`.
3. Запустить `CinemaBooking.WebHost` (профиль `http`). При старте приложение само применяет миграции
   и заполняет БД служебными данными (два зала с местами, пользователи «Алексей» и «Мария», администратор).
4. Swagger: http://localhost:5076/swagger

Фиксированные Id из сидера:

| Кто | Id |
|---|---|
| Администратор | `a0000000-0000-0000-0000-000000000001` |
| Пользователь «Алексей» | `c0000000-0000-0000-0000-000000000001` |
| Пользователь «Мария» | `c0000000-0000-0000-0000-000000000002` |
| Зал 1 (30 мест) | `b0000000-0000-0000-0000-000000000001` |
| Зал 2 VIP (20 мест) | `b0000000-0000-0000-0000-000000000002` |

Время во всех запросах — в UTC (`2027-01-15T18:00:00Z`).

## Миграции

Миграция `Initial` уже лежит в `Infrastructure/.../Migrations`. Если меняется модель, в Package Manager Console
(Default project — `CinemaBooking.Infrastructure.EntityFramework`, Startup project — `CinemaBooking.WebHost`):

```
Add-Migration <Имя>
Update-Database
```

Проверка, что миграция совпадает с моделью: `Add-Migration Check` должна создать пустые `Up`/`Down`
(после проверки — `Remove-Migration`).

Если БД создавалась старой миграцией (`AddAdminToMovieAndSession`), её нужно пересоздать:
`DROP DATABASE "CinemaBookingDb";`, затем `CREATE DATABASE "CinemaBookingDb";` и запуск приложения.

## Сценарий проверки

Файл `Presentation/CinemaBooking.WebHost/CinemaBooking.WebHost.http` — запросы по порядку:

1. Администратор добавляет фильм и сеанс (второй сеанс на то же время в тот же зал → 409).
2. Алексей смотрит фильмы, расписание и места, начинает бронь, добавляет 2 места, завершает (`Confirmed`).
3. Мария начинает бронь и пытается взять место Алексея → 409.
4. Мария пытается отменить бронь Алексея → 403; завершить пустую бронь → 409.
5. Администратор пытается удалить сеанс с бронями → 409.
6. Алексей отменяет бронь → места снова свободны → Мария берёт место и завершает бронь.
7. Алексей смотрит свои брони, администратор — брони сеанса и все брони.

## Демо домена без БД

```
dotnet run --project DomainApp
```
