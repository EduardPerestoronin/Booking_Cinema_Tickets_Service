# Соответствие Domain ↔ База данных

Этот документ показывает как сущности Domain-слоя маппятся на таблицы БД.
Используй его при создании Infrastructure-слоя с EF Core.

---

## 1. User → users

| Domain (User.cs)         | БД (users)        | Тип C#       | Тип БД        |
|--------------------------|-------------------|--------------|---------------|
| Id                       | id                | Guid         | uuid (PK)     |
| Name (Username VO)       | name              | string       | varchar(50)   |
| Email (Email VO)         | email             | string       | varchar(100)  |
| CreatedAt                | created_at        | DateTime     | timestamp     |
| Bookings (коллекция)     | —                 | nav property | FK через bookings.user_id |

**Маппинг VO:** EF Core конфигурируется через `.Property(u => u.Name).HasConversion(...)` — конвертирует `Username` в `string` для БД.

---

## 2. Administrator → administrators

| Domain (Administrator.cs) | БД (administrators) | Тип C#     | Тип БД        |
|---------------------------|---------------------|------------|---------------|
| Id                        | id                  | Guid       | uuid (PK)     |
| Name (Username VO)        | name                | string     | varchar(50)   |
| Email (Email VO)          | email               | string     | varchar(100)  |
| CreatedAt                 | created_at          | DateTime   | timestamp     |

Отдельная таблица, наследования нет (по требованию преподавателя).

---

## 3. Movie → movies

| Domain (Movie.cs)             | БД (movies)  | Тип C#     | Тип БД          |
|-------------------------------|--------------|------------|-----------------|
| Id                            | id           | Guid       | uuid (PK)       |
| Title (MovieTitle VO)         | title        | string     | varchar(200)    |
| Description (MovieDescription VO) | description | string  | text            |
| Duration (Duration VO)        | duration     | int        | int (мин)       |
| CreatedAt                     | created_at   | DateTime   | timestamp       |
| Creator (Administrator)       | created_by_admin_id | nav prop | uuid (FK), индекс `idx_movies_created_by` |

---

## 4. Hall → halls

| Domain (Hall.cs)              | БД (halls)    | Тип C#     | Тип БД        |
|-------------------------------|---------------|------------|---------------|
| Id                            | id            | Guid       | uuid (PK)     |
| Name (HallName VO)            | name          | string     | varchar(50)   |
| TotalSeats (SeatsCapacity VO) | total_seats   | int        | int           |
| Seats (коллекция)             | —             | nav prop   | FK через seats.hall_id |

---

## 5. Seat → seats

| Domain (Seat.cs)              | БД (seats)        | Тип C#     | Тип БД        |
|-------------------------------|-------------------|------------|---------------|
| Id                            | id                | Guid       | uuid (PK)     |
| Hall                          | hall_id           | nav prop   | uuid (FK)     |
| Row (RowNumber VO)            | row_number        | int        | int           |
| Number (SeatNumber VO)        | seat_number       | int        | int           |

**Уникальный индекс:** `(hall_id, row_number, seat_number)` — нельзя два места с одинаковой позицией в одном зале.

---

## 6. Session → sessions

| Domain (Session.cs)           | БД (sessions)     | Тип C#         | Тип БД        |
|-------------------------------|-------------------|----------------|---------------|
| Id                            | id                | Guid           | uuid (PK)     |
| Movie                         | movie_id          | nav prop       | uuid (FK)     |
| Hall                          | hall_id           | nav prop       | uuid (FK)     |
| StartTime                     | start_time        | DateTime       | timestamp     |
| Status                        | status            | SessionStatus  | varchar(20)   |
| Creator (Administrator)       | created_by_admin_id | nav prop     | uuid (FK), индекс `idx_sessions_created_by` |
| EndTime                       | —                 | computed       | НЕ хранится   |
| Bookings (коллекция)          | —                 | nav prop       | FK через bookings.session_id |

**EndTime** — вычисляемое свойство (`StartTime + Movie.Duration`), в БД не хранится.

**Status enum:** `Active`, `Cancelled` — хранится как строка.

---

## 7. Booking → bookings + booking_seats

| Domain (Booking.cs)           | БД (bookings)     | Тип C#         | Тип БД        |
|-------------------------------|-------------------|----------------|---------------|
| Id                            | id                | Guid           | uuid (PK)     |
| User                          | user_id           | nav prop       | uuid (FK)     |
| Session                       | session_id        | nav prop       | uuid (FK)     |
| CreatedAt                     | created_at        | DateTime       | timestamp     |
| ExpiresAt                     | expires_at        | DateTime       | timestamp     |
| Status                        | status            | BookingStatus  | varchar(20)   |
| Seats (коллекция)             | —                 | many-to-many   | через booking_seats |

**Status enum:** `InProgress`, `Confirmed`, `Cancelled`, `Expired`.

**Связь Seats:** many-to-many через таблицу `booking_seats`:

| BD (booking_seats) | Тип        |
|--------------------|------------|
| id                 | uuid (PK)  |
| booking_id         | uuid (FK)  |
| seat_id            | uuid (FK)  |

EF Core конфигурируется по полю `_seats` (см. `BookingConfiguration`):
```csharp
builder.HasMany<Seat>("_seats")
    .WithMany()
    .UsingEntity("booking_seats", ...);
```

---

## Связи (Foreign Keys)

| Откуда                    | Куда       | On Delete |
|---------------------------|------------|-----------|
| seats.hall_id             | halls.id   | CASCADE   |
| sessions.movie_id         | movies.id  | RESTRICT  |
| sessions.hall_id          | halls.id   | RESTRICT  |
| sessions.created_by_admin_id | administrators.id | RESTRICT |
| movies.created_by_admin_id   | administrators.id | RESTRICT |
| bookings.user_id          | users.id   | RESTRICT  |
| bookings.session_id       | sessions.id| RESTRICT  |
| booking_seats.booking_id  | bookings.id| CASCADE   |
| booking_seats.seat_id     | seats.id   | RESTRICT  |

---

## Что важно при создании Infrastructure

1. **Value Objects** маппятся через `HasConversion()` или `OwnsOne()` в EF Core.
2. **Приватные коллекции** (`_seats`, `_bookings`) маппятся через `Metadata.FindNavigation().SetPropertyAccessMode(PropertyAccessMode.Field)`.
3. **`protected` конструкторы** EF Core находит автоматически — он создаёт объекты через рефлексию.
   Id всех сущностей генерируется в домене (`Guid.NewGuid()`), поэтому в конфигурациях стоит `ValueGeneratedNever()`.
   Иначе EF примет новую сущность с заполненным Id за существующую и сделает UPDATE вместо INSERT.
4. **Enum'ы** (`BookingStatus`, `SessionStatus`) — храним как `string` через `HasConversion<string>()`.
5. **PostgreSQL** — используем NuGet пакет `Npgsql.EntityFrameworkCore.PostgreSQL`.
6. **Include'ы.** Проверка занятости мест работает по коллекции `Session._bookings`, поэтому репозитории
   подгружают брони сеанса вместе с местами: `Include("_bookings._seats")`, `Include("Session._bookings._seats")`.
7. **Залы, пользователи, администратор** создаются сидером `ApplicationDbContextSeed` после миграции
   (use case'ов для их создания нет).
