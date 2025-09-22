using System.Collections.Generic;

namespace Morozova_ISP_231_Lab5_HomeWork
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Задание 1
            // 1. Ответ: Ничего
            // 2. Ответ: void ShowWelcomeMessage()
            // 3. Ответ: Метод вызовет ошибку компиляции
            // 4. Ответ: void PrintNumber(int number)
            // 5. Ответ: PrintMessage('Hello, World!')

            //Задание 2
            Console.WriteLine("Задание 2");
            void GreetUser(string name)
            {
                Console.WriteLine($"Привет, {name}! Добро пожаловать в программу!");
            }
            Console.Write("Ввдите ваше имя: ");
            string name = Console.ReadLine();
            GreetUser(name);

            //Задание 3
            Console.WriteLine();
            Console.WriteLine("Задание 3");
            int AddNumber(int a, int b)
            {
                return a + b;
            }
            Console.Write("Введите число 1: ");
            int num1_3 = int.Parse(Console.ReadLine());
            Console.Write("Введите число 2: ");
            int num2_3 = int.Parse(Console.ReadLine());
            Console.WriteLine($"Сумма: {AddNumber(num1_3, num2_3)}");

            //Задание 4
            Console.WriteLine();
            Console.WriteLine("Задание 4");
            bool IsEven(int number)
            {
                return number % 2 == 0;
            }
            Console.Write("Введите число: ");
            int num_4 = int.Parse(Console.ReadLine());
            Console.WriteLine(IsEven(num_4));

            //Задание 5
            Console.WriteLine();
            Console.WriteLine("Задание 5");
            int FindMax(int[] numbers)
            {
                int max_n = numbers[0];
                foreach (int number in numbers)
                {
                    if (max_n < number) max_n = number;
                }
                return max_n;
            }
            int[] numbers_5 = [-5, 5, 9, 1, -2];
            Console.WriteLine($"Макс число: {FindMax(numbers_5)}");

            //Задание 6
            Console.WriteLine();
            Console.WriteLine("Задание 6");
            double ConvertCelsiusToFahrenheit(double C)
            {
                return C * 9 / 5 + 32;
            }
            Console.Write("Введите значение цельсия: ");
            double celsius = int.Parse(Console.ReadLine());
            Console.WriteLine($"Перевод в градусы  Фаренгейта: {ConvertCelsiusToFahrenheit(celsius)}");

            //Задание 7
            Console.WriteLine();
            Console.WriteLine("Задание 7");
            int CountVowels(string text)
            {
                int vowel_letters = 0;
                foreach (char symbol in text)
                {
                    switch (symbol)
                    {
                        case 'a':
                        case 'e':
                        case 'i':
                        case 'o':
                        case 'u':
                            vowel_letters += 1;
                            break;
                    }
                }
                return vowel_letters;
            }
            Console.Write("Введите строку: ");
            string text_7 = Console.ReadLine();
            Console.WriteLine($"Количество гласных букв: {CountVowels(text_7)}");

            //Задание 8
            Console.WriteLine();
            Console.WriteLine("Задание 8");
            string GeneratePassword(int length)
            {
                var choice = new Random();
                string password = "";
                for (int i = 0; i < length; i++)
                {
                    int variants = choice.Next(1, 3);
                    if (variants == 1)
                    {
                        string[] english = {"A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M",
                        "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z",
                        "a", "b", "c", "d", "e", "f", "g", "h", "i", "j", "k", "l", "m",
                        "n", "o", "p", "q", "r", "s", "t", "u", "v", "w", "x", "y", "z"};
                        password += english[choice.Next(1, 26 * 2 + 1)];
                    }
                    else
                    {
                        password += Convert.ToString(choice.Next(1, 10));
                    }
                }
                return password;
            }
            Console.Write("Задайте длину пароля: ");
            int passwordLenght = int.Parse(Console.ReadLine());
            Console.WriteLine($"Ваш пароль: {GeneratePassword(passwordLenght)}");

            //Задание 9
            Console.WriteLine();
            Console.WriteLine("Задание 9");
            bool IsPalindrome(string text)
            {
                string new_text = "";
                for (int i = text.Length - 1; i >= 0; i--)
                {
                    new_text += text[i];
                }
                return text == new_text;
            }
            Console.Write("Введите строку: ");
            string text_9 = Console.ReadLine();
            if (IsPalindrome(text_9) == true)
            {
                Console.WriteLine("Строка является палиндромом");
            }
            else
            {
                Console.WriteLine("Строка не является палиндромом");
            }

            //Задание 10
            Console.WriteLine();
            Console.WriteLine("Задание 10");
            string[] ReverseArray(string[] array)
            {
                string[] new_array = new string[array.Length];
                for (int i = array.Length - 1; i >= 0; i--)
                {
                    new_array[array.Length - i - 1] = array[i];
                }
                return new_array;
            }
            string[] array = ["a", "g", "55", "11"];
            foreach (string symbol_10 in ReverseArray(array))
            {
                Console.Write(symbol_10 + " ");
            }

            //Задание 11
            Console.WriteLine();
            Console.WriteLine("Задание 11");
            int Sum(int a, int b)
            {
                return a + b;
            }
            int Subtraction(int a, int b)
            {
                return a - b;
            }
            int Multiplication(int a, int b)
            {
                return a * b;
            }
            double Division(int a, int b)
            {
                return a / b;
            }
            Console.WriteLine("Выберите действие");
            Console.WriteLine("1 - сложение");
            Console.WriteLine("2 - вычитание");
            Console.WriteLine("3 - умножение");
            Console.WriteLine("4 - деление");
            int symbol_11 = int.Parse(Console.ReadLine());
            Console.Write("Введите число 1: ");
            int number1_11 = int.Parse(Console.ReadLine());
            Console.Write("Введите число 2: ");
            int number2_11 = int.Parse(Console.ReadLine());
            switch (symbol_11)
            {
                case 1:
                    Console.WriteLine($"{number1_11} + {number2_11} = {Sum(number1_11, number2_11)}");
                    break;
                case 2:
                    Console.WriteLine($"{number1_11} - {number2_11} = {Subtraction(number1_11, number2_11)}");
                    break;
                case 3:
                    Console.WriteLine($"{number1_11} * {number2_11} = {Multiplication(number1_11, number2_11)}");
                    break;
                case 4:
                    Console.WriteLine($"{number1_11} / {number2_11} = {Division(number1_11, number2_11)}");
                    break;
            }

            //Задание 12
            Console.WriteLine();
            Console.WriteLine("Задание 12");
            bool IsPrime(int num)
            {
                bool prime = true;
                for (int i = 2; i < num; i++)
                {
                    if (num % i == 0)
                    {
                        prime = false;
                        break;
                    }
                }
                return prime;
            }
            void PrintPrimesUpTo(int n)
            {
                for (int i = 1; i <= n; i++)
                {
                    if (IsPrime(i) == true) Console.WriteLine(i);
                }
            }
            Console.Write("Введите число n: ");
            int n = int.Parse(Console.ReadLine());
            PrintPrimesUpTo(n);
        }
    }
}
