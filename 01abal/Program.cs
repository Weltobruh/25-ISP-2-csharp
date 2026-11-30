Person person = new Person("Tom Pearl");
Console.WriteLine(person.Name);
person.Print();
class Person
{
    private string _name = "";
    public string Name
    {
        get { return _name; }
        set { _name = value; }
    }
    public Person(string _n)
    {
        _name = _n;
    }
    public void Print()
    {
        Console.WriteLine(Name);
    }
}

class Employee : Person
{

    public string Company { get; set; }
    public Employee(string _n, string _c) : base(_n)
    {
        Company = _c;
    }

}