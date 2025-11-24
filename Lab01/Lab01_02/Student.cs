using System;

class Student
{
    private string studentID;
    private string fullName;
    private float averageScore;
    private string faculty;

    public string StudentID { get => studentID; set => studentID = value; }
    public string FullName { get => fullName; set => fullName = value; }
    public float AverageScore { get => averageScore; set => averageScore = value; }
    public string Faculty { get => faculty; set => faculty = value; }

    public Student() { }

    public Student(string studentID, string fullName, float averageScore, string faculty)
    {
        this.studentID = studentID;
        this.fullName = fullName;
        this.averageScore = averageScore;
        this.faculty = faculty;
    }

    public void Input()
    {
        Console.Write("Nhập MSSV: ");
        StudentID = Console.ReadLine();

        Console.Write("Nhập họ tên sinh viên: ");
        FullName = Console.ReadLine();

        Console.Write("Nhập điểm trung bình: ");
        AverageScore = float.Parse(Console.ReadLine());

        Console.Write("Nhập khoa: ");
        Faculty = Console.ReadLine();
    }

    public void Show()
    {
        Console.WriteLine($"MSSV: {StudentID} | Họ tên: {FullName} | Khoa: {Faculty} | Điểm TB: {AverageScore}");
    }
}
