using System;

class Date
{
    protected int Year;
    protected int Month;
    protected int Day;
    protected int Hours;
    protected int Minutes;

    public int YearProp { get => Year; set => Year = value; }
    public int MonthProp { get => Month; set => Month = value; }
    public int DayProp { get => Day; set => Day = value; }
    public int HoursProp { get => Hours; set => Hours = value; }
    public int MinutesProp { get => Minutes; set => Minutes = value; }

    public Date()
    {
        Year = 2000;
        Month = 1;
        Day = 1;
        Hours = 0;
        Minutes = 0;
    }

    public Date(int year, int month, int day, int hours, int minutes)
    {
        Year = year;
        Month = month;
        Day = day;
        Hours = hours;
        Minutes = minutes;
    }

    public Date(int year, int month, int day)
        : this(year, month, day, 0, 0)
    { }

    public Date(Date other)
    {
        Year = other.Year;
        Month = other.Month;
        Day = other.Day;
        Hours = other.Hours;
        Minutes = other.Minutes;
    }

    public override string ToString()
    {
        return $"{Day:D2}.{Month:D2}.{Year} {Hours:D2}:{Minutes:D2}";
    }

    public DateTime ToDateTime()
    {
        return new DateTime(Year, Month, Day, Hours, Minutes, 0);
    }
}

class Airplane
{
    protected string DepartureCity;
    protected string ArrivalCity;
    protected Date DepartureDate;
    protected Date ArrivalDate;

    public string DepartureCityProp { get => DepartureCity; set => DepartureCity = value; }
    public string ArrivalCityProp { get => ArrivalCity; set => ArrivalCity = value; }
    public Date DepartureDateProp { get => DepartureDate; set => DepartureDate = value; }
    public Date ArrivalDateProp { get => ArrivalDate; set => ArrivalDate = value; }

    public Airplane()
    {
        DepartureCity = "Unknown";
        ArrivalCity = "Unknown";
        DepartureDate = new Date();
        ArrivalDate = new Date();
    }

    public Airplane(string dep, string arr, Date depDate, Date arrDate)
    {
        DepartureCity = dep;
        ArrivalCity = arr;
        DepartureDate = new Date(depDate);
        ArrivalDate = new Date(arrDate);
    }

    public Airplane(string dep, string arr)
    {
        DepartureCity = dep;
        ArrivalCity = arr;
        DepartureDate = new Date();
        ArrivalDate = new Date();
    }

    public Airplane(Airplane other)
    {
        DepartureCity = other.DepartureCity;
        ArrivalCity = other.ArrivalCity;
        DepartureDate = new Date(other.DepartureDate);
        ArrivalDate = new Date(other.ArrivalDate);
    }

    public int GetTotalTime()
    {
        TimeSpan diff = ArrivalDate.ToDateTime() - DepartureDate.ToDateTime();
        return (int)diff.TotalMinutes;
    }

    public bool IsArrivingToday()
    {
        return DepartureDate.DayProp == ArrivalDate.DayProp &&
               DepartureDate.MonthProp == ArrivalDate.MonthProp &&
               DepartureDate.YearProp == ArrivalDate.YearProp;
    }

    public override string ToString()
    {
        return $"Рейс: {DepartureCity} → {ArrivalCity}\n" +
               $"Відправлення: {DepartureDate}\n" +
               $"Прибуття: {ArrivalDate}\n" +
               $"Час у дорозі: {GetTotalTime()} хв\n" +
               $"Прибуття в той самий день: {IsArrivingToday()}";
    }
}

class Program
{
    static void Main()
    {
        Airplane[] flights = null;
        int n = 0;

        while (true)
        {
            Console.WriteLine("\n=== МЕНЮ ===");
            Console.WriteLine("1. Ввести масив рейсів");
            Console.WriteLine("2. Вивести всі рейси");
            Console.WriteLine("3. Вивести один рейс");
            Console.WriteLine("4. Вихід");
            Console.Write("Виберіть пункт: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    flights = CreateArray();
                    n = flights.Length;
                    break;

                case "2":
                    if (flights == null) Console.WriteLine("Масив порожній.");
                    else PrintAll(flights);
                    break;

                case "3":
                    if (flights == null) Console.WriteLine("Масив порожній.");
                    else PrintOne(flights);
                    break;

                case "4":
                    return;

                default:
                    Console.WriteLine("Невірний вибір.");
                    break;
            }
        }
    }

    public static Airplane[] CreateArray()
    {
        Console.Write("Введіть кількість рейсів: ");
        int n = int.Parse(Console.ReadLine());
        Airplane[] arr = new Airplane[n];

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"\nРейс #{i + 1}");

            Console.Write("Місто відправлення: ");
            string dep = Console.ReadLine();

            Console.Write("Місто прибуття: ");
            string arrCity = Console.ReadLine();

            Console.Write("Дата відправлення (рік місяць день година хвилина): ");
            string[] d1 = Console.ReadLine().Split(' ');
            Date depDate = new Date(int.Parse(d1[0]), int.Parse(d1[1]), int.Parse(d1[2]),
                                    int.Parse(d1[3]), int.Parse(d1[4]));

            Console.Write("Дата прибуття (рік місяць день година хвилина): ");
            string[] d2 = Console.ReadLine().Split(' ');
            Date arrDate = new Date(int.Parse(d2[0]), int.Parse(d2[1]), int.Parse(d2[2]),
                                    int.Parse(d2[3]), int.Parse(d2[4]));

            arr[i] = new Airplane(dep, arrCity, depDate, arrDate);
        }

        return arr;
    }

    public static void PrintOne(Airplane[] arr)
    {
        Console.Write("Введіть номер рейсу (1..n): ");
        int index = int.Parse(Console.ReadLine()) - 1;

        if (index < 0 || index >= arr.Length)
        {
            Console.WriteLine("Невірний номер.");
            return;
        }

        Console.WriteLine(arr[index]);
    }

    public static void PrintAll(Airplane[] arr)
    {
        foreach (var a in arr)
        {
            Console.WriteLine("\n------------------------------");
            Console.WriteLine(a);
        }
    }
}
