// 1 вариант средний
Date defaultDate = new Date();
Console.WriteLine("Объект по умолчанию:");
defaultDate.Print();
Date constDate = new Date(28, 2, 2024);
Console.WriteLine("\nОбъект с константами:");
constDate.Print();

Console.Write("\nВведите день: ");
int d = int.Parse(Console.ReadLine()!);

Console.Write("Введите месяц: ");
int m = int.Parse(Console.ReadLine()!);

Console.Write("Введите год: ");
int y = int.Parse(Console.ReadLine()!);

Date userDate = new Date(d, m, y);
userDate.Print();

// --- Добавленная демонстрация класса-потомка ---
Console.WriteLine("\n--- Демонстрация класса-потомка (Список друзей) ---");
Console.Write("Введите ФИО друга: ");
string fio = Console.ReadLine()!;

Console.Write("Введите телефон друга: ");
string phone = Console.ReadLine()!;

Console.Write("Введите день рождения: ");
int bDay = int.Parse(Console.ReadLine()!);

Console.Write("Введите месяц рождения: ");
int bMonth = int.Parse(Console.ReadLine()!);

Console.Write("Введите год рождения: ");
int bYear = int.Parse(Console.ReadLine()!);

Friend friend = new Friend(fio, phone, bDay, bMonth, bYear);
Console.WriteLine("\n" + friend.GetFriendInfo());
// --------------------------------------------------

class Date
{
    private int day;
    public int Day
    {
        get { return day; }
        private set { if (value >= 1 && value <= 31) day = value; }
    }

    private int month;
    public int Month
    {
        get { return month; }
        private set { if (value >= 1 && value <= 12) month = value; }
    }

    private int year;
    public int Year
    {
        get { return year; }
        private set { if (value > 0) year = value; }
    }

    public Date()
    {
        day = 1;
        month = 1;
        year = 2000;
    }

    public Date(int day, int month, int year)
    {
        Year = year;
        Month = month;
        Day = day;
    }

    private bool IsLeapYear()
    {
        return year % 4 == 0;
    }

    private int GetDaysInMonth()
    {
        if (month == 2)
        {
            if (IsLeapYear())
            {
                return 29;
            }
            else
            {
                return 28;
            }
        }

        if (month == 4 || month == 6 || month == 9 || month == 11)
        {
            return 30;
        }

        return 31;
    }

    private void AddFiveDays()
    {
        day += 5;
        while (day > GetDaysInMonth())
        {
            day -= GetDaysInMonth();
            month++;
            if (month > 12)
            {
                month = 1;
                year++;
            }
        }
    }

    private string GetInfo()
    {
        string status;
        if (IsLeapYear())
        {
            status = "високосный";
        }
        else
        {
            status = "не високосный";
        }

        return $"{day}.{month}.{year} (год {status})";
    }

    public void Print()
    {
        Console.WriteLine($"Исходная дата: {GetInfo()}");
        AddFiveDays();
        Console.WriteLine($"После увеличения на 5 дней: {GetInfo()}");
    }
}

// --- Класс-потомок (добавлен в конец файла) ---
class Friend : Date
{
    public string FullName { get; set; }
    public string Phone { get; set; }

    // Конструктор
    public Friend(string fullName, string phone, int day, int month, int year)
        : base(day, month, year)
    {
        FullName = fullName;
        Phone = phone;
    }

    // Функция обработки данных: количество дней до очередного дня рождения
    public int DaysUntilBirthday()
    {
        DateTime today = DateTime.Today;
        int targetYear = today.Year;

        // Корректировка, если человек родился 29 февраля, а год не високосный
        int targetDay = (Month == 2 && Day == 29 && !DateTime.IsLeapYear(targetYear)) ? 28 : Day;
        DateTime nextBirthday = new DateTime(targetYear, Month, targetDay);

        // Если день рождения в этом году уже прошел, берем следующий год
        if (nextBirthday < today)
        {
            targetYear++;
            targetDay = (Month == 2 && Day == 29 && !DateTime.IsLeapYear(targetYear)) ? 28 : Day;
            nextBirthday = new DateTime(targetYear, Month, targetDay);
        }

        return (nextBirthday - today).Days;
    }

    // Функция формирования строки информации об объекте
    public string GetFriendInfo()
    {
        int daysLeft = DaysUntilBirthday();
        return $"ФИО: {FullName}\n" +
               $"Телефон: {Phone}\n" +
               $"Дата рождения: {Day}.{Month}.{Year}\n" +
               $"Дней до очередного дня рождения: {daysLeft}";
    }
}
