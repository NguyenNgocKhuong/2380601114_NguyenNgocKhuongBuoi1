using System;
using System.Linq;
using System.Text;

namespace Lab01_01
{
    class Program
    {
        const int MAX_GUESSES = 7;

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("=== Trò chơi đoán số (3 chữ số: 100 - 999) ===");
            Console.WriteLine($"Bạn có tối đa {MAX_GUESSES} lần đoán. Hệ thống sẽ trả về '+' cho chữ số đúng và đúng vị trí, '?' cho chữ số đúng nhưng sai vị trí.");
            Console.WriteLine();

            var random = new Random();
            int target = random.Next(100, 1000); // 100..999
            string targetStr = target.ToString();

            // (Tùy chọn) nếu bạn muốn debug, bỏ comment dòng dưới để in số cần đoán
            // Console.WriteLine($"[DEBUG] target = {target}");

            int attempt = 0;
            bool won = false;

            while (attempt < MAX_GUESSES && !won)
            {
                attempt++;
                Console.Write($"Lần {attempt}/{MAX_GUESSES} - Nhập số đoán (3 chữ số): ");
                string guess = Console.ReadLine()?.Trim() ?? "";

                if (!IsValidGuess(guess))
                {
                    Console.WriteLine("Giá trị nhập không hợp lệ. Vui lòng nhập một số có 3 chữ số (100 - 999).");
                    attempt--; // không tính lượt nếu nhập sai định dạng
                    continue;
                }

                string feedback = GetFeedback(targetStr, guess);
                Console.WriteLine("Phản hồi: " + feedback);

                if (feedback == "+++")
                {
                    won = true;
                    Console.WriteLine($"Chúc mừng! Bạn đoán đúng số {target} sau {attempt} lần.");
                    break;
                }

                if (attempt >= MAX_GUESSES)
                {
                    Console.WriteLine($"Hết lượt! Số đúng là: {target}. Chúc bạn lần sau may mắn hơn.");
                    break;
                }
            }

            Console.WriteLine("Kết thúc trò chơi. Nhấn phím bất kỳ để thoát...");
            Console.ReadKey();
        }

        static bool IsValidGuess(string guess)
        {
            if (guess.Length != 3) return false;
            if (!guess.All(char.IsDigit)) return false;
            if (guess[0] == '0') return false; // không cho 0xx
            int g = int.Parse(guess);
            return g >= 100 && g <= 999;
        }

        // Trả về chuỗi chỉ gồm '+' và '?' (không sắp xếp lại): mỗi ký tự phản hồi tương ứng vị trí tương ứng của chữ số đoán
        static string GetFeedback(string target, string guess)
        {
            var feedback = new char[3] { ' ', ' ', ' ' };

            // Đầu tiên, xử lý dấu '+' (đúng vị trí)
            bool[] targetUsed = new bool[3]; // đánh dấu chữ số của target đã được dùng để match
            for (int i = 0; i < 3; i++)
            {
                if (guess[i] == target[i])
                {
                    feedback[i] = '+';
                    targetUsed[i] = true;
                }
            }

            // Sau đó xử lý '?' cho các chữ số đúng nhưng ở vị trí khác
            for (int i = 0; i < 3; i++)
            {
                if (feedback[i] == '+') continue; // đã xử lý
                char gch = guess[i];

                // tìm xem có chữ số gch ở vị trí khác trong target mà chưa dùng không
                bool found = false;
                for (int j = 0; j < 3; j++)
                {
                    if (!targetUsed[j] && target[j] == gch)
                    {
                        found = true;
                        targetUsed[j] = true; // đánh dấu đã dùng
                        break;
                    }
                }

                if (found) feedback[i] = '?';
                else feedback[i] = ' '; // không có phản hồi cho vị trí này
            }

            // build kết quả: hợp nhất các ký tự (loại bỏ khoảng trắng ở hai đầu nếu muốn)
            var sb = new StringBuilder();
            for (int i = 0; i < 3; i++)
            {
                if (feedback[i] == ' ') continue;
                sb.Append(feedback[i]);
            }
            return sb.Length == 0 ? "(không có phản hồi)" : sb.ToString();
        }
    }
}
