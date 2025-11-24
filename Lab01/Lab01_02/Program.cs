using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab01_02
{
    class Program
    {
        static void Main(string[] args)
        {
            // FIX LỖI TIẾNG VIỆT
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            List<Student> studentList = new List<Student>();
            int choice;

            do
            {
                Console.WriteLine("===== MENU QUẢN LÝ SINH VIÊN =====");
                Console.WriteLine("1. Thêm sinh viên");
                Console.WriteLine("2. Xuất danh sách sinh viên");
                Console.WriteLine("3. Xuất thông tin sinh viên CNTT");
                Console.WriteLine("4. Xuất sinh viên có điểm TB >= 5");
                Console.WriteLine("5. Xuất danh sách sinh viên theo điểm TB tăng dần");
                Console.WriteLine("6. Xuất sinh viên CNTT có điểm TB >= 5");
                Console.WriteLine("7. Xuất sinh viên CNTT có điểm TB cao nhất");
                Console.WriteLine("8. Thống kê xếp loại sinh viên (thang điểm 10)");
                Console.WriteLine("0. Thoát");
                Console.Write("Nhập lựa chọn: ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("⚠ Lỗi: Vui lòng nhập số!");
                    continue;
                }

                Console.WriteLine();

                switch (choice)
                {
                    case 1:
                        AddStudent(studentList);
                        break;
                    case 2:
                        DisplayStudentTable(studentList);
                        break;
                    case 3:
                        DisplayStudentsByFaculty(studentList, "CNTT");
                        break;
                    case 4:
                        DisplayStudentsByMinScore(studentList, 5);
                        break;
                    case 5:
                        DisplayStudentsSortedByScore(studentList);
                        break;
                    case 6:
                        DisplayStudentsByFacultyAndMinScore(studentList, "CNTT", 5);
                        break;
                    case 7:
                        DisplayBestStudentsByFaculty(studentList, "CNTT");
                        break;
                    case 8:
                        ShowRanking(studentList);
                        break;
                    case 0:
                        Console.WriteLine("Đã thoát chương trình.");
                        break;
                    default:
                        Console.WriteLine("⚠ Lựa chọn không hợp lệ!");
                        break;
                }

                Console.WriteLine();
            } while (choice != 0);
        }

        // ================= LỚP PERSON ===================
        class Person
        {
            public string Name { get; set; }
            public string Faculty { get; set; }

            public Person() { }

            public Person(string name, string faculty)
            {
                Name = name;
                Faculty = faculty;
            }

            public virtual void Input()
            {
                Console.Write("Nhập họ tên: ");
                Name = Console.ReadLine();
                Console.Write("Nhập khoa: ");
                Faculty = Console.ReadLine();
            }
        }

        // ================= LỚP STUDENT ===================
        class Student : Person
        {
            public string StudentID { get; set; }
            public float AverageScore { get; set; }

            public Student() : base() { }

            public Student(string id, string name, string faculty, float avgScore) : base(name, faculty)
            {
                StudentID = id;
                AverageScore = avgScore;
            }

            public override void Input()
            {
                Console.Write("Nhập MSSV: ");
                StudentID = Console.ReadLine();
                base.Input();
                Console.Write("Nhập điểm trung bình: ");
                float.TryParse(Console.ReadLine(), out float score);
                AverageScore = score;
            }

            public void Show()
            {
                Console.WriteLine("| {0,-8} | {1,-18} | {2,-8} | {3,5:0.0} |",
                    StudentID, Name, Faculty, AverageScore);
            }
        }

        // ================= NHẬP DỮ LIỆU ===================
        static void AddStudent(List<Student> studentList)
        {
            Console.WriteLine("=== Nhập thông tin sinh viên ===");
            Student s = new Student();
            try
            {
                s.Input();
                studentList.Add(s);
                Console.WriteLine("✔ Thêm sinh viên thành công!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ Lỗi nhập dữ liệu: " + ex.Message);
            }
        }

        // ================= HIỂN THỊ BẢNG CÓ CỘT ===================
        static void DisplayStudentTable(List<Student> students)
        {
            if (students.Count == 0)
            {
                Console.WriteLine("⚠ Danh sách sinh viên rỗng!");
                return;
            }

            int widthID = 10, widthName = 20, widthFaculty = 10, widthScore = 7;

            Console.WriteLine(new string('-', widthID + widthName + widthFaculty + widthScore + 13));
            Console.WriteLine("| {0,-8} | {1,-18} | {2,-8} | {3,-5} |",
                "MSSV", "Họ tên", "Khoa", "ĐTB");
            Console.WriteLine(new string('-', widthID + widthName + widthFaculty + widthScore + 13));

            foreach (var s in students)
                s.Show();

            Console.WriteLine(new string('-', widthID + widthName + widthFaculty + widthScore + 13));
        }

        // ================= LỌC SINH VIÊN ===================
        static void DisplayStudentsByFaculty(List<Student> students, string faculty)
        {
            var result = students.Where(s => s.Faculty.Equals(faculty, StringComparison.OrdinalIgnoreCase)).ToList();
            Console.WriteLine("=== Sinh viên khoa {0} ===", faculty);
            DisplayStudentTable(result);
        }

        static void DisplayStudentsByMinScore(List<Student> students, float minScore)
        {
            var result = students.Where(s => s.AverageScore >= minScore).ToList();
            Console.WriteLine("=== Sinh viên có điểm TB >= {0} ===", minScore);
            DisplayStudentTable(result);
        }

        static void DisplayStudentsSortedByScore(List<Student> students)
        {
            var result = students.OrderBy(s => s.AverageScore).ToList();
            Console.WriteLine("=== Danh sách sinh viên theo điểm TB tăng dần ===");
            DisplayStudentTable(result);
        }

        static void DisplayStudentsByFacultyAndMinScore(List<Student> students, string faculty, float minScore)
        {
            var result = students
                .Where(s => s.Faculty.Equals(faculty, StringComparison.OrdinalIgnoreCase) && s.AverageScore >= minScore)
                .ToList();
            Console.WriteLine("=== Sinh viên khoa {0} có điểm TB >= {1} ===", faculty, minScore);
            DisplayStudentTable(result);
        }

        static void DisplayBestStudentsByFaculty(List<Student> students, string faculty)
        {
            var list = students.Where(s => s.Faculty.Equals(faculty, StringComparison.OrdinalIgnoreCase));
            if (!list.Any())
            {
                Console.WriteLine("Không có sinh viên khoa {0}.", faculty);
                return;
            }

            float maxScore = list.Max(s => s.AverageScore);
            var best = list.Where(s => s.AverageScore == maxScore).ToList();

            Console.WriteLine("=== Sinh viên khoa {0} điểm TB cao nhất ===", faculty);
            DisplayStudentTable(best);
        }

        static void ShowRanking(List<Student> students)
        {
            Console.WriteLine("=== Thống kê xếp loại sinh viên ===");

            var ranking = students
                .GroupBy(s =>
                {
                    if (s.AverageScore >= 9) return "Xuất sắc";
                    if (s.AverageScore >= 8) return "Giỏi";
                    if (s.AverageScore >= 7) return "Khá";
                    if (s.AverageScore >= 5) return "Trung bình";
                    if (s.AverageScore >= 4) return "Yếu";
                    return "Kém";
                })
                .Select(g => new { Classification = g.Key, Count = g.Count() })
                .ToList();

            foreach (var item in ranking)
            {
                Console.WriteLine("{0,-10}: {1} sinh viên", item.Classification, item.Count);
            }
        }
    }
}
