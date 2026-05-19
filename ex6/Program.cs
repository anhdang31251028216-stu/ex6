using System;
using System.Collections.Generic;
using System.Linq;

namespace CSharpAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("========== PART 1: ARRAY OPERATIONS ==========");
            RunPart1();

            Console.WriteLine("\n========== PART 2: SORTING AND SEARCHING ==========");
            RunPart2();

            Console.ReadLine();
        }

        // =======================================================
        // PART 1: THỰC THI CÁC YÊU CẦU VỚI MẢNG SỐ NGUYÊN NGẪU NHIÊN
        // =======================================================
        static void RunPart1()
        {
            // Tạo mảng số nguyên ngẫu nhiên gồm 10 phần tử (từ 1 đến 20)
            Random rand = new Random();
            int[] arr = new int[10];
            for (int i = 0; i < arr.Length; i++)
            {
                arr[i] = rand.Next(1, 21);
            }

            Console.WriteLine("Mảng gốc ngẫu nhiên: " + string.Join(", ", arr));

            // 1. Tính giá trị trung bình
            Console.WriteLine("1. Average: " + CalculateAverage(arr));

            // 2. Kiểm tra mảng có chứa một giá trị cụ thể không (Ví dụ: số 10)
            int searchValue = 10;
            Console.WriteLine($"2. Contains {searchValue}: " + ContainsValue(arr, searchValue));

            // 3. Tìm vị trí (index) của một phần tử (Ví dụ: phần tử đầu tiên của mảng)
            int targetVal = arr[0];
            Console.WriteLine($"3. Index of {targetVal}: " + FindIndex(arr, targetVal));

            // 4. Xóa một phần tử cụ thể khỏi mảng (Ví dụ: xóa phần tử ở vị trí thứ 2)
            int valToRemove = arr[1];
            int[] removedArr = RemoveElement(arr, valToRemove);
            Console.WriteLine($"4. Array after removing {valToRemove}: " + string.Join(", ", removedArr));

            // 5. Tìm Max và Min
            FindMinMax(arr, out int min, out int max);
            Console.WriteLine($"5. Min: {min}, Max: {max}");

            // 6. Đảo ngược mảng
            int[] reversedArr = ReverseArray(arr);
            Console.WriteLine("6. Reversed array: " + string.Join(", ", reversedArr));

            // Để test câu 7 & 8 rõ hơn, ta gán thêm giá trị trùng lặp vào mảng copy
            int[] arrayWithDupes = { 5, 2, 8, 5, 2, 10, 15, 8 };
            Console.WriteLine("\n[Tạo mảng mới để test câu 7, 8]: " + string.Join(", ", arrayWithDupes));

            // 7. Tìm các giá trị bị trùng lặp
            int[] duplicates = FindDuplicates(arrayWithDupes);
            Console.WriteLine("7. Duplicate values: " + (duplicates.Length > 0 ? string.Join(", ", duplicates) : "None"));

            // 8. Xóa các giá trị trùng lặp (chỉ giữ lại 1 bản)
            int[] uniqueArr = RemoveDuplicates(arrayWithDupes);
            Console.WriteLine("8. Array without duplicates: " + string.Join(", ", uniqueArr));
        }

        // --- CÁC HÀM XỬ LÝ CHO PART 1 ---
        static double CalculateAverage(int[] arr) => arr.Average();

        static bool ContainsValue(int[] arr, int value) => arr.Contains(value);

        static int FindIndex(int[] arr, int value) => Array.IndexOf(arr, value);

        static int[] RemoveElement(int[] arr, int value)
        {
            // Sử dụng LINQ để lọc ra các phần tử khác với giá trị cần xóa
            return arr.Where(x => x != value).ToArray();
        }

        static void FindMinMax(int[] arr, out int min, out int max)
        {
            min = arr.Min();
            max = arr.Max();
        }

        static int[] ReverseArray(int[] arr)
        {
            int[] copy = (int[])arr.Clone();
            Array.Reverse(copy);
            return copy;
        }

        static int[] FindDuplicates(int[] arr)
        {
            return arr.GroupBy(x => x)
                      .Where(g => g.Count() > 1)
                      .Select(g => g.Key)
                      .ToArray();
        }

        static int[] RemoveDuplicates(int[] arr) => arr.Distinct().ToArray();


        // =======================================================
        // PART 2: BUBBLE SORT VÀ LINEAR SEARCH
        // =======================================================
        static void RunPart2()
        {
            // --- YÊU CẦU 1: Nhập 10 số nguyên và sắp xếp bằng Bubble Sort ---
            int[] userNumbers = new int[10];
            Console.WriteLine("Vui lòng nhập 10 số nguyên:");
            for (int i = 0; i < 10; i++)
            {
                Console.Write($"Số thứ {i + 1}: ");
                while (!int.TryParse(Console.ReadLine(), out userNumbers[i]))
                {
                    Console.Write("Lỗi! Vui lòng nhập một SỐ NGUYÊN hợp lệ: ");
                }
            }

            BubbleSort(userNumbers);
            Console.WriteLine("=> Mảng sau khi sắp xếp (Bubble Sort): " + string.Join(", ", userNumbers));

            // --- YÊU CẦU 2: Nhập câu, nhập từ và tìm kiếm bằng Linear Search ---
            Console.WriteLine("\nNhập vào một câu (phrase/sentence):");
            string sentence = Console.ReadLine();

            Console.WriteLine("Nhập từ cần tìm kiếm (word):");
            string wordToSearch = Console.ReadLine();

            bool isFound = LinearSearch(sentence, wordToSearch);
            if (isFound)
            {
                Console.WriteLine($"=> Từ '{wordToSearch}' CÓ XUẤT HIỆN trong câu.");
            }
            else
            {
                Console.WriteLine($"=> Từ '{wordToSearch}' KHÔNG TỒN TẠI trong câu.");
            }
        }

        // --- Thuật toán Bubble Sort ---
        static void BubbleSort(int[] arr)
        {
            int n = arr.Length;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (arr[j] > arr[j + 1])
                    {
                        // Hoán đổi vị trí (Swap)
                        int temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;
                    }
                }
            }
        }

        // --- Thuật toán Linear Search (Tìm kiếm tuyến tính cho chuỗi) ---
        static bool LinearSearch(string sentence, string targetWord)
        {
            if (string.IsNullOrWhiteSpace(sentence) || string.IsNullOrWhiteSpace(targetWord))
                return false;

            // Tách câu thành các từ, loại bỏ các dấu câu cơ bản để tìm kiếm chính xác hơn
            string[] words = sentence.Split(new char[] { ' ', '.', ',', '!', '?', ';' }, StringSplitOptions.RemoveEmptyEntries);

            // Duyệt tuần tự (Linear Search) qua từng từ
            for (int i = 0; i < words.Length; i++)
            {
                // So sánh không phân biệt hoa thường
                if (words[i].Equals(targetWord, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }
    }
}