using System;

class Student : Person
{
    public float AverageScore { get; set; }
    public string Faculty { get; set; }

    public Student() { }

    public override void Input()
    {
        base.Input();

        Console.Write("Nhập điểm trung bình: ");
        AverageScore = float.Parse(Console.ReadLine());

        Console.Write("Nhập khoa: ");
        Faculty = Console.ReadLine();
    }

    public override void Show()
    {
        Console.WriteLine(
            $"MSSV: {ID} | Họ tên: {FullName} | Khoa: {Faculty} | Điểm TB: {AverageScore}");
    }
}
