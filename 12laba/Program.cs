//Console.Write("Введите фио полководца:");
//string fio = Console.ReadLine()!;
//Console.Write("Введите число битв:");
//int cb = int.Parse(Console.ReadLine()!);
//Console.Write("Введите число побед:");
//int cv = int.Parse(Console.ReadLine()!);
//MilitaryCommander militaryCommander = new MilitaryCommander(fio, cb, cv);
//Console.WriteLine(militaryCommander);
//Console.Write("Введите фио полководца:");
//fio = Console.ReadLine()!;
//Console.Write("Введите число битв:");
//cb = int.Parse(Console.ReadLine()!);
//Console.Write("Введите число побед:");
//cv = int.Parse(Console.ReadLine()!);
//Console.Write("Введите число побед с меньшими силами:");
//int cvl = int.Parse(Console.ReadLine()!);
//SuperMillitary superMillitary = new SuperMillitary(fio, cb, cv, cvl);
//Console.WriteLine(superMillitary);
//class MilitaryCommander
//{
//    public string? FIO { get; set; }
//    private int numberOfBattles;
//    public int NumberOfBattles
//    {
//        get { return numberOfBattles; }
//        set
//        {
//            if (value >= 0) numberOfBattles = value;
//        }
//    }
//    private int numberOfVictories;
//    public int NumberOfVictories
//    {
//        get { return numberOfVictories; }
//        set
//        {
//            if (value >= 0) numberOfVictories = value;
//        }
//    }
//    public MilitaryCommander(string fio, int _numberOfBattles,
//        int _numberOfVictories)
//    {
//        FIO = fio;
//        NumberOfBattles = _numberOfBattles;
//        NumberOfVictories = _numberOfVictories;
//    }
//    protected virtual double Effect()
//    {
//        return (NumberOfVictories * NumberOfVictories) / NumberOfBattles;
//    }
//    public override string? ToString()
//    {
//        return $"Фамилия:{FIO}, количество битв:{NumberOfBattles}," +
//            $" количество побед: {NumberOfVictories}, эффективность {Effect()}";
//    }
//}
//class SuperMillitary : MilitaryCommander
//{
//    private int numberOfVictoriesLess;
//    public int NumberOfVictoriesLess
//    {
//        get { return numberOfVictoriesLess; }
//        set
//        {
//            if (value >= 0) numberOfVictoriesLess = value;
//        }
//    }
//    public SuperMillitary(string fio, int _numberOfBattles,
//        int _numberOfVictories, int _numberOfVictoriesLess) :
//        base(fio, _numberOfBattles, _numberOfVictories)
//    {
//        NumberOfVictoriesLess = _numberOfVictoriesLess;
//    }
//    public override string? ToString()
//    {
//        return $"Фамилия:{FIO}, количество битв:{NumberOfBattles}," +
//            $" количество побед: {NumberOfVictories}, эффективность {Effect()}";
//    }
//    protected override double Effect()
//    {
//        return (NumberOfVictoriesLess * NumberOfVictoriesLess) / NumberOfVictories + base.Effect();
//    }
//}

//1 вариант базовый уровень
Console.Write("Введите название процессора: ");
string cpuName = Console.ReadLine()!;
Console.Write("Введите частоту процессора (МГц): ");
double frequency = double.Parse(Console.ReadLine()!);
Console.Write("Введите объем оперативной памяти (Мб): ");
double ram = double.Parse(Console.ReadLine()!);
Computer computer = new Computer(cpuName, frequency, ram);
Console.WriteLine(computer);
Console.Write("Введите название процессора: ");
cpuName = Console.ReadLine()!;
Console.Write("Введите частоту процессора (МГц): ");
frequency = double.Parse(Console.ReadLine()!);
Console.Write("Введите объем оперативной памяти (Мб): ");
ram = double.Parse(Console.ReadLine()!);
Console.Write("Введите объем винчестера (Гб): ");
double hdd = double.Parse(Console.ReadLine()!);

SuperComputer superComputer = new SuperComputer(cpuName, frequency, ram, hdd);
Console.WriteLine(superComputer);

class Computer
{
    public string? CpuName { get; set; }
    private double frequency;
    public double Frequency
    {
        get { return frequency; }
        set
        {
            if (value >= 0) frequency = value;
        }
    }

    private double ram;
    public double Ram
    {
        get { return ram; }
        set
        {
            if (value >= 0) ram = value;
        }
    }
    public Computer(string cpuName, double _frequency, double _ram)
    {
        CpuName = cpuName;
        Frequency = _frequency;
        Ram = _ram;
    }

    protected virtual double Q()
    {
        return (0.1 * Frequency) + Ram;
    }

    public override string? ToString()
    {
        return $"Процессор: {CpuName}, частота: {Frequency} МГц, " +
               $"ОЗУ: {Ram} Мб, качество Q: {Q()}";
    }
}

class SuperComputer : Computer
{
    private double hdd;
    public double Hdd
    {
        get { return hdd; }
        set
        {
            if (value >= 0) hdd = value;
        }
    }

    public SuperComputer(string cpuName, double _frequency, double _ram, double _hdd)
        : base(cpuName, _frequency, _ram)
    {
        Hdd = _hdd;
    }

    protected override double Q()
    {
        return base.Q() + 0.5 * Hdd;
    }

    public override string? ToString()
    {
        return $"Процессор: {CpuName}, частота: {Frequency} МГц, " +
               $"ОЗУ: {Ram} Мб, винчестер: {Hdd} Гб, качество Qp: {Q()}";
    }
}
