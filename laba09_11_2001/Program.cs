////1 евро = 48,74 Украинская гривна

//Console.Write("Введите номинал купюры (грн): ");
//int nominal = int.Parse(Console.ReadLine()!);

//Console.Write("Введите количество купюр: ");
//int count = int.Parse(Console.ReadLine()!);

//Money money = new Money(nominal, count);
//money.Print();

//Console.Write("\nВведите стоимость одного евро в гривне: ");
//double euroRate = double.Parse(Console.ReadLine()!);

//EuroMoney euroMoney = new EuroMoney(nominal, count, euroRate);
//euroMoney.Print();
//class Money
//{
//    private int nominal;
//    public int Nominal
//    {
//        get { return nominal; }
//        set { if (value > 0) nominal = value; }
//    }

//    private int count;
//    public int Count
//    {
//        get { return count; }
//        set { if (value >= 0) count = value; }
//    }

//    public Money(int _nominal, int _count)
//    {
//        Nominal = _nominal;
//        Count = _count;
//    }
//    public int TotalUah()
//    {
//        return nominal * count;
//    }

//    public virtual void Print()
//    {
//        Console.WriteLine($"Купюры номиналом {nominal} грн в количестве {count} шт. составляют сумму {TotalUah()} грн.");
//    }
//}

//class EuroMoney : Money
//{
//    private double euroRate;
//    public double EuroRate
//    {
//        get { return euroRate; }
//        set { if (value > 0) euroRate = value; }
//    }

//    public EuroMoney(int _nominal, int _count, double _euroRate) : base(_nominal, _count)
//    {
//        EuroRate = _euroRate;
//    }

//    private double TotalEuro()
//    {
//        return TotalUah() / euroRate;
//    }

//    public override void Print()
//    {
//        base.Print();
//        Console.WriteLine($"При курсе {euroRate} грн за 1 € стоимость купюр составляет: {TotalEuro():F2} €");
//    }
//}
