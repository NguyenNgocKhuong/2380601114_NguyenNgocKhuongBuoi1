using System;

class Teacher : Person
{
    public string Address { get; set; }

    public Teacher() { }

    public override void Input()
    {
        base.Input();

        Console.Write("Nhập địa chỉ: ");
        Address = Console.ReadLine();
    }

    public override void Show()
    {
        Console.WriteLine(
            $"MSGV: {ID} | Họ tên: {FullName} | Địa chỉ: {Address}");
    }
}
