using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab01_03
{
    class Program
    {
        static List<Student> students = new List<Student>();
        static List<Teacher> teachers = new List<Teacher>();

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            int choice;
            do
            {
                Console.WriteLine("\n===== MENU QUẢN LÝ =====");
                Console.WriteLine("1. Thêm sinh viên");
                Console.WriteLine("2. Thêm giáo viên");
                Console.WriteLine("3. Xuất danh sách sinh viên");
                Console.WriteLine("4. Xuất danh sách giáo viên");
                Console.WriteLine("5. Số lượng từng danh sách");
                Console.WriteLine("6. Danh sách sinh viên CNTT");
                Console.WriteLine("7. Danh sách giáo viên có địa chỉ Quận 9");
                Console.WriteLine("8. Sinh viên CNTT điểm cao nhất");
                Console.WriteLine("9. Thống kê xếp loại sinh viên (thang điểm 10)");
                Console.WriteLine("0. Thoát");
                Console.Write("Nhập lựa chọn: ");
                int.TryParse(Console.ReadLine(), out choice);
                Console.WriteLine();

                switch (choice)
                {
                    case 1: AddStudent(); break;
                    case 2: AddTeacher(); break;
                    case 3: DisplayStudentTable(students); break;
                    case 4: DisplayTeacherTable(teachers); break;
                    case 5: ShowCounts(); break;
                    case 6: ShowStudentsCNTT(); break;
                    case 7: ShowTeachersDistrict9(); break;
                    case 8: ShowBestStudentCNTT(); break;
                    case 9: ShowRanking(); break;
                    case 0: Console.WriteLine("Thoát chương trình."); break;
                    default: Console.WriteLine("Lựa chọn không hợp lệ."); break;
                }
            } while (choice != 0);
        }

        // ================= LỚP PERSON ===================
        class Person
        {
            public string ID { get; set; }
            public string Name { get; set; }

            public virtual void Input()
            {
                Console.Write("Nhập họ tên: ");
                Name = Console.ReadLine();
            }
        }

        // ================= LỚP STUDENT ===================
        class Student : Person
        {
            public string Faculty { get; set; }
            public float AverageScore { get; set; }

            public override void Input()
            {
                Console.Write("Nhập MSSV: ");
                ID = Console.ReadLine();
                base.Input();
                Console.Write("Nhập khoa: ");
                Faculty = Console.ReadLine();
                Console.Write("Nhập điểm trung bình: ");
                float.TryParse(Console.ReadLine(), out float score);
                AverageScore = score;
            }

            public void Show()
            {
                Console.WriteLine("| {0,-10} | {1,-20} | {2,-10} | {3,5:0.0} |",
                    ID, Name, Faculty, AverageScore);
            }
        }

        // ================= LỚP TEACHER ===================
        class Teacher : Person
        {
            public string Address { get; set; }

            public override void Input()
            {
                Console.Write("Nhập mã giảng viên: ");
                ID = Console.ReadLine();
                base.Input();
                Console.Write("Nhập địa chỉ: ");
                Address = Console.ReadLine();
            }

            public void Show()
            {
                Console.WriteLine("| {0,-10} | {1,-20} | {2,-20} |",
                    ID, Name, Address);
            }
        }

        // ================= NHẬP DỮ LIỆU ===================
        static void AddStudent()
        {
            Console.WriteLine("=== Nhập sinh viên ===");
            Student s = new Student();
            s.Input();
            students.Add(s);
            Console.WriteLine("✔ Thêm sinh viên thành công!");
        }

        static void AddTeacher()
        {
            Console.WriteLine("=== Nhập giáo viên ===");
            Teacher t = new Teacher();
            t.Input();
            teachers.Add(t);
            Console.WriteLine("✔ Thêm giáo viên thành công!");
        }

        // ================= HIỂN THỊ BẢNG ===================
        static void DisplayStudentTable(List<Student> list)
        {
            Console.WriteLine("=== Danh sách sinh viên ===");
            if (!list.Any()) { Console.WriteLine("Danh sách rỗng!"); return; }

            int widthID = 12, widthName = 22, widthFaculty = 12, widthScore = 7;
            string line = new string('-', widthID + widthName + widthFaculty + widthScore + 13);
            Console.WriteLine(line);
            Console.WriteLine("| {0,-10} | {1,-20} | {2,-10} | {3,5} |",
                "MSSV", "Họ tên", "Khoa", "ĐTB");
            Console.WriteLine(line);
            foreach (var s in list) s.Show();
            Console.WriteLine(line);
        }

        static void DisplayTeacherTable(List<Teacher> list)
        {
            Console.WriteLine("=== Danh sách giáo viên ===");
            if (!list.Any()) { Console.WriteLine("Danh sách rỗng!"); return; }

            int widthID = 12, widthName = 22, widthAddr = 25;
            string line = new string('-', widthID + widthName + widthAddr + 10);
            Console.WriteLine(line);
            Console.WriteLine("| {0,-10} | {1,-20} | {2,-20} |",
                "MGV", "Họ tên", "Địa chỉ");
            Console.WriteLine(line);
            foreach (var t in list) t.Show();
            Console.WriteLine(line);
        }

        // ================= SỐ LƯỢNG ===================
        static void ShowCounts()
        {
            Console.WriteLine($"Tổng số sinh viên: {students.Count}");
            Console.WriteLine($"Tổng số giáo viên: {teachers.Count}");
        }

        // ================= DANH SÁCH CNTT & QUẬN 9 ===================
        static void ShowStudentsCNTT()
        {
            var list = students.Where(s => s.Faculty.Equals("CNTT", StringComparison.OrdinalIgnoreCase)).ToList();
            Console.WriteLine("=== Danh sách sinh viên CNTT ===");
            DisplayStudentTable(list);
        }

        static void ShowTeachersDistrict9()
        {
            var list = teachers.Where(t => !string.IsNullOrEmpty(t.Address)
                && t.Address.IndexOf("Quận 9", StringComparison.OrdinalIgnoreCase) >= 0).ToList();
            Console.WriteLine("=== Danh sách giáo viên có địa chỉ Quận 9 ===");
            DisplayTeacherTable(list);
        }

        // ================= SINH VIÊN ĐIỂM CAO NHẤT CNTT ===================
        static void ShowBestStudentCNTT()
        {
            var list = students.Where(s => s.Faculty.Equals("CNTT", StringComparison.OrdinalIgnoreCase));
            if (!list.Any()) { Console.WriteLine("Không có sinh viên CNTT."); return; }

            float maxScore = list.Max(s => s.AverageScore);
            var best = list.Where(s => s.AverageScore == maxScore).ToList();

            Console.WriteLine("=== Sinh viên CNTT điểm cao nhất ===");
            DisplayStudentTable(best);
        }

        // ================= THỐNG KÊ XẾP LOẠI ===================
        static void ShowRanking()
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
