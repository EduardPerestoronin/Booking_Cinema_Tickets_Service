using CinemaBooking.Domain;
using CinemaBooking.Domain.Enums;
using CinemaBooking.ValueObjects;

namespace DomainApp;

internal static class Program
{
    private static readonly List<Movie> _movies = [];
    private static readonly List<Hall> _halls = [];
    private static readonly List<Session> _sessions = [];
    private static readonly List<Booking> _bookings = [];

    private static User _user = null!;
    private static Administrator _admin = null!;

    private static void Main()
    {
        Seed();

        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== КИНОТЕАТР ===");
            Console.WriteLine("1. Войти как ПОЛЬЗОВАТЕЛЬ");
            Console.WriteLine("2. Войти как АДМИНИСТРАТОР");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите роль: ");

            var role = Console.ReadLine();
            try
            {
                switch (role)
                {
                    case "1": UserMenu(); break;
                    case "2": AdminMenu(); break;
                    case "0": return;
                    default: Console.WriteLine("Неверный выбор"); Pause(); break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
                Pause();
            }
        }
    }

    private static void UserMenu()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== ПОЛЬЗОВАТЕЛЬ ===");
            Console.WriteLine($"Вы вошли как: {_user.Name}");
            Console.WriteLine();
            Console.WriteLine("1. Просмотреть фильмы");
            Console.WriteLine("2. Просмотреть расписание");
            Console.WriteLine("3. Начать бронирование");
            Console.WriteLine("4. Добавить место в бронь");
            Console.WriteLine("5. Убрать место из брони");
            Console.WriteLine("6. Завершить бронирование");
            Console.WriteLine("7. Просмотреть свои бронирования");
            Console.WriteLine("8. Отменить бронирование");
            Console.WriteLine("0. Назад");
            Console.Write("Действие: ");

            var action = Console.ReadLine();
            try
            {
                switch (action)
                {
                    case "1": ShowMovies(); break;
                    case "2": ShowSchedule(); break;
                    case "3": StartBooking(); break;
                    case "4": AddSeatToBooking(); break;
                    case "5": RemoveSeatFromBooking(); break;
                    case "6": CompleteBooking(); break;
                    case "7": ShowMyBookings(); break;
                    case "8": CancelBooking(); break;
                    case "0": return;
                    default: Console.WriteLine("Неверный выбор"); break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            Pause();
        }
    }

    private static void ShowMovies()
    {
        var movies = _user.ViewMovies(_movies);
        Console.WriteLine("\n--- Фильмы ---");
        int i = 1;
        foreach (var m in movies)
            Console.WriteLine($"{i++}. {m.Title} ({m.Duration.Value} мин.) — {m.Description}");
    }

    private static void ShowSchedule()
    {
        var movie = ChooseMovie();
        if (movie == null) return;

        var sessions = _user.ViewSchedule(movie, _sessions);
        Console.WriteLine($"\n--- Расписание для «{movie.Title}» ---");
        if (sessions.Count == 0) { Console.WriteLine("Нет сеансов"); return; }
        int i = 1;
        foreach (var s in sessions)
            Console.WriteLine($"{i++}. {s.StartTime.ToLocalTime():dd.MM HH:mm} — {s.Hall.Name}");
    }

    private static void StartBooking()
    {
        var session = ChooseSession();
        if (session == null) return;

        _user.SelectSession(session);

        var booking = _user.StartBooking(session);
        _bookings.Add(booking);

        Console.WriteLine($"\nБронирование начато. ID: {booking.Id.ToString()[..8]}");
        Console.WriteLine($"Сеанс: {session.Movie.Title}, {session.StartTime.ToLocalTime():dd.MM HH:mm}");
        Console.WriteLine($"Статус: {booking.Status}");
        Console.WriteLine($"Истекает: {booking.ExpiresAt.ToLocalTime():HH:mm}");
        Console.WriteLine("\nТеперь добавьте места через пункт меню 4.");
    }

    private static void AddSeatToBooking()
    {
        var booking = ChooseInProgressBooking();
        if (booking == null) return;

        var session = booking.Session;
        var available = _user.ViewSeats(session)
            .OrderBy(s => s.Row.Value)
            .ThenBy(s => s.Number.Value)
            .ToList();

        if (available.Count == 0) { Console.WriteLine("Свободных мест нет"); return; }

        Console.WriteLine("\n--- Свободные места ---");
        for (int i = 0; i < available.Count; i++)
        {
            var s = available[i];
            Console.Write($"[{i + 1,2}] ряд {s.Row.Value} место {s.Number.Value}   ");
            if ((i + 1) % 4 == 0) Console.WriteLine();
        }
        Console.WriteLine();

        Console.WriteLine($"\nУже в брони: {booking.Seats.Count} мест(а)");
        Console.Write("Номер места для добавления: ");
        if (!int.TryParse(Console.ReadLine(), out var idx) || idx < 1 || idx > available.Count)
        { Console.WriteLine("Неверный номер"); return; }

        var seat = available[idx - 1];
        _user.AddSeatToBooking(booking, seat);
        Console.WriteLine($"Место добавлено. Всего в брони: {booking.Seats.Count}");
    }

    private static void RemoveSeatFromBooking()
    {
        var booking = ChooseInProgressBooking();
        if (booking == null) return;

        if (booking.Seats.Count == 0) { Console.WriteLine("В брони нет мест"); return; }

        var seats = booking.Seats.ToList();
        Console.WriteLine("\n--- Места в брони ---");
        for (int i = 0; i < seats.Count; i++)
            Console.WriteLine($"{i + 1}. ряд {seats[i].Row.Value} место {seats[i].Number.Value}");

        Console.Write("Номер места для удаления: ");
        if (!int.TryParse(Console.ReadLine(), out var idx) || idx < 1 || idx > seats.Count)
        { Console.WriteLine("Неверный номер"); return; }

        _user.RemoveSeatFromBooking(booking, seats[idx - 1]);
        Console.WriteLine($"Место убрано. В брони: {booking.Seats.Count}");
    }

    private static void CompleteBooking()
    {
        var booking = ChooseInProgressBooking();
        if (booking == null) return;

        _user.CompleteBooking(booking);
        Console.WriteLine($"\nБронирование завершено. Статус: {booking.Status}");
        Console.WriteLine($"Мест забронировано: {booking.Seats.Count}");
    }

    private static void ShowMyBookings()
    {
        ExpireOverdueBookings();
        Console.WriteLine("\n--- Мои бронирования ---");
        if (_user.Bookings.Count == 0) { Console.WriteLine("Нет бронирований"); return; }
        int i = 1;
        foreach (var b in _user.Bookings)
        {
            var seats = b.Seats.Count > 0
                ? string.Join(", ", b.Seats.Select(s => $"{s.Row.Value}-{s.Number.Value}"))
                : "(нет мест)";
            Console.WriteLine($"{i++}. {b.Id.ToString()[..8]} | {b.Session.Movie.Title} | {b.Session.StartTime.ToLocalTime():dd.MM HH:mm} | места: {seats} | {b.Status}");
        }
    }

    private static void CancelBooking()
    {
        if (_user.Bookings.Count == 0) { Console.WriteLine("Нет бронирований"); return; }
        ShowMyBookings();
        Console.Write("Номер для отмены: ");
        if (!int.TryParse(Console.ReadLine(), out var idx) || idx < 1 || idx > _user.Bookings.Count)
        { Console.WriteLine("Неверный номер"); return; }

        var booking = _user.Bookings.ElementAt(idx - 1);
        _user.CancelBooking(booking);
        Console.WriteLine($"Бронь отменена. Статус: {booking.Status}");
    }

    private static void ExpireOverdueBookings()
    {
        foreach (var booking in _bookings)
            booking.Expire();
    }

    private static Booking? ChooseInProgressBooking()
    {
        ExpireOverdueBookings();
        var inProgress = _user.Bookings.Where(b => b.Status == BookingStatus.InProgress).ToList();
        if (inProgress.Count == 0)
        {
            Console.WriteLine("Нет активных бронирований в процессе. Сначала начните новое бронирование.");
            return null;
        }

        Console.WriteLine("\n--- Бронирования в процессе ---");
        for (int i = 0; i < inProgress.Count; i++)
        {
            var b = inProgress[i];
            Console.WriteLine($"{i + 1}. {b.Id.ToString()[..8]} | {b.Session.Movie.Title} | мест в брони: {b.Seats.Count} | истекает {b.ExpiresAt.ToLocalTime():HH:mm}");
        }
        Console.Write("Номер брони: ");
        if (!int.TryParse(Console.ReadLine(), out var idx) || idx < 1 || idx > inProgress.Count) return null;
        return inProgress[idx - 1];
    }

    private static void AdminMenu()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== АДМИНИСТРАТОР ===");
            Console.WriteLine($"Вы вошли как: {_admin.Name}");
            Console.WriteLine();
            Console.WriteLine("1. Добавить фильм");
            Console.WriteLine("2. Добавить сеанс");
            Console.WriteLine("3. Обновить сеанс (время начала)");
            Console.WriteLine("4. Удалить сеанс");
            Console.WriteLine("5. Просмотреть бронирования");
            Console.WriteLine("0. Назад");
            Console.Write("Действие: ");

            var action = Console.ReadLine();
            try
            {
                switch (action)
                {
                    case "1": AddMovie(); break;
                    case "2": AddSession(); break;
                    case "3": UpdateSession(); break;
                    case "4": DeleteSession(); break;
                    case "5": ShowAllBookings(); break;
                    case "0": return;
                    default: Console.WriteLine("Неверный выбор"); break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            Pause();
        }
    }

    private static void AddMovie()
    {
        Console.Write("Название: ");
        var title = Console.ReadLine() ?? "";
        Console.Write("Описание: ");
        var desc = Console.ReadLine() ?? "";
        Console.Write("Длительность (мин): ");
        if (!int.TryParse(Console.ReadLine(), out var dur)) { Console.WriteLine("Неверная длительность"); return; }

        var movie = _admin.AddMovie(new MovieTitle(title), new MovieDescription(desc), new Duration(dur));
        _movies.Add(movie);
        Console.WriteLine($"Фильм «{movie.Title}» добавлен");
    }

    private static void AddSession()
    {
        var movie = ChooseMovie();
        if (movie == null) return;
        var hall = ChooseHall();
        if (hall == null) return;

        Console.Write("Дата и время начала (yyyy-MM-dd HH:mm, локальное время): ");
        if (!DateTime.TryParse(Console.ReadLine(), out var start))
        { Console.WriteLine("Неверная дата"); return; }

        var startUtc = start.Kind == DateTimeKind.Utc ? start : start.ToUniversalTime();

        var session = _admin.AddSession(movie, hall, startUtc, _sessions);
        _sessions.Add(session);
        Console.WriteLine($"Сеанс «{movie.Title}» в {hall.Name} на {session.StartTime.ToLocalTime():dd.MM HH:mm} добавлен");
    }

    private static void UpdateSession()
    {
        var session = ChooseSession();
        if (session == null) return;

        Console.Write("Новое время (yyyy-MM-dd HH:mm, локальное время): ");
        if (!DateTime.TryParse(Console.ReadLine(), out var newTime))
        { Console.WriteLine("Неверная дата"); return; }

        var newTimeUtc = newTime.Kind == DateTimeKind.Utc ? newTime : newTime.ToUniversalTime();

        var changed = _admin.UpdateSession(session, newTimeUtc, _sessions);
        Console.WriteLine(changed ? $"Сеанс перенесён на {session.StartTime.ToLocalTime():dd.MM HH:mm}" : "Время не изменилось");
    }

    private static void DeleteSession()
    {
        var session = ChooseSession();
        if (session == null) return;

        _admin.DeleteSession(session);
        Console.WriteLine("Сеанс отменён");
    }

    private static void ShowAllBookings()
    {
        ExpireOverdueBookings();
        var bookings = _admin.ViewBookings(_bookings);
        Console.WriteLine("\n--- Все бронирования ---");
        if (bookings.Count == 0) { Console.WriteLine("Бронирований нет"); return; }
        int i = 1;
        foreach (var b in bookings)
        {
            var seats = b.Seats.Count > 0
                ? string.Join(", ", b.Seats.Select(s => $"{s.Row.Value}-{s.Number.Value}"))
                : "(нет мест)";
            Console.WriteLine($"{i++}. {b.Id.ToString()[..8]} | {b.User.Name} | {b.Session.Movie.Title} | {b.Session.StartTime.ToLocalTime():dd.MM HH:mm} | места: {seats} | {b.Status}");
        }
    }

    private static Movie? ChooseMovie()
    {
        if (_movies.Count == 0) { Console.WriteLine("Фильмов нет"); return null; }
        Console.WriteLine("\n--- Фильмы ---");
        for (int i = 0; i < _movies.Count; i++)
            Console.WriteLine($"{i + 1}. {_movies[i].Title}");
        Console.Write("Номер фильма: ");
        if (!int.TryParse(Console.ReadLine(), out var idx) || idx < 1 || idx > _movies.Count) return null;
        return _movies[idx - 1];
    }

    private static Hall? ChooseHall()
    {
        if (_halls.Count == 0) { Console.WriteLine("Залов нет"); return null; }
        Console.WriteLine("\n--- Залы ---");
        for (int i = 0; i < _halls.Count; i++)
            Console.WriteLine($"{i + 1}. {_halls[i].Name} ({_halls[i].TotalSeats.Value} мест)");
        Console.Write("Номер зала: ");
        if (!int.TryParse(Console.ReadLine(), out var idx) || idx < 1 || idx > _halls.Count) return null;
        return _halls[idx - 1];
    }

    private static Session? ChooseSession()
    {
        if (_sessions.Count == 0) { Console.WriteLine("Сеансов нет"); return null; }
        Console.WriteLine("\n--- Сеансы ---");
        for (int i = 0; i < _sessions.Count; i++)
        {
            var s = _sessions[i];
            Console.WriteLine($"{i + 1}. {s.Movie.Title} | {s.Hall.Name} | {s.StartTime.ToLocalTime():dd.MM HH:mm}");
        }
        Console.Write("Номер сеанса: ");
        if (!int.TryParse(Console.ReadLine(), out var idx) || idx < 1 || idx > _sessions.Count) return null;
        return _sessions[idx - 1];
    }

    private static void Pause()
    {
        Console.WriteLine("\nНажмите Enter для продолжения...");
        try
        {
            if (!Console.IsInputRedirected)
                Console.ReadKey();
            else
                Console.ReadLine();
        }
        catch (InvalidOperationException)
        {
            Console.ReadLine();
        }
    }

    private static void Seed()
    {
        _user = new User(new Username("Алексей"), new Email("alex@mail.ru"), DateTime.UtcNow);
        _admin = new Administrator(new Username("Админ"), new Email("admin@mail.ru"), DateTime.UtcNow);

        var movie1 = _admin.AddMovie(new MovieTitle("Аватар"), new MovieDescription("Фантастика"), new Duration(162));
        var movie2 = _admin.AddMovie(new MovieTitle("Дюна 2"), new MovieDescription("Фантастика, продолжение"), new Duration(166));
        _movies.Add(movie1);
        _movies.Add(movie2);

        var hall1 = new Hall(new HallName("Зал 1"), new SeatsCapacity(30), seatsPerRow: 10);
        var hall2 = new Hall(new HallName("Зал 2 VIP"), new SeatsCapacity(20), seatsPerRow: 5);
        _halls.Add(hall1);
        _halls.Add(hall2);

        _sessions.Add(_admin.AddSession(movie1, hall1, DateTime.UtcNow.AddHours(2), _sessions));
        _sessions.Add(_admin.AddSession(movie2, hall2, DateTime.UtcNow.AddHours(4), _sessions));
    }
}
