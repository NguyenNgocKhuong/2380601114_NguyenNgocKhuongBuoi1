using System;

class Person
{
    public string ID { get; set; }
    public string FullName { get; set; }

    public Person() { }

    public Person(string id, string fullName)
    {
        ID = id;
        FullName = fullName;
    }

    public virtual void Input()
    {
        Console.Write("Nhập mã số: ");
        ID = Console.ReadLine();

        Console.Write("Nhập họ tên: ");
        FullName = Console.ReadLine();
    }

    public virtual void Show()
    {
        Console.WriteLine($"Mã số: {ID} | Họ tên: {FullName}");
    }
}
