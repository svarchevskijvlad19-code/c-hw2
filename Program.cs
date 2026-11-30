// Завдання 1


//using System;

//class Program
//{
//    static void Main()
//    {
//        int[] A = new int[5];
//        float[,] B = new float[3, 4];

//        Random random = new Random();

//        float max = float.MinValue;
//        float min = float.MaxValue;
//        float sum = 0;
//        float product = 1;
//        int evenSum = 0;
//        float oddColumnsSum = 0;

//        Console.WriteLine("Введіть 5 елементів масиву A:");

//        for (int i = 0; i < 5; i++)
//        {
//            A[i] = Convert.ToInt32(Console.ReadLine());

//            if (A[i] > max) max = A[i];
//            if (A[i] < min) min = A[i];

//            sum += A[i];
//            product *= A[i];

//            if (A[i] % 2 == 0)
//                evenSum += A[i];
//        }

//        for (int i = 0; i < 3; i++)
//        {
//            for (int j = 0; j < 4; j++)
//            {
//                B[i, j] = random.Next(1, 20);

//                if (B[i, j] > max) max = B[i, j];
//                if (B[i, j] < min) min = B[i, j];

//                sum += B[i, j];
//                product *= B[i, j];

//                if (j % 2 == 0)
//                    oddColumnsSum += B[i, j];
//            }
//        }

//        Console.WriteLine("Масив A:");

//        for (int i = 0; i < 5; i++)
//            Console.Write(A[i] + " ");

//        Console.WriteLine();
//        Console.WriteLine("Масив B:");

//        for (int i = 0; i < 3; i++)
//        {
//            for (int j = 0; j < 4; j++)
//                Console.Write(B[i, j] + "\t");

//            Console.WriteLine();
//        }

//        Console.WriteLine("Максимум: " + max);
//        Console.WriteLine("Мінімум: " + min);
//        Console.WriteLine("Сума: " + sum);
//        Console.WriteLine("Добуток: " + product);
//        Console.WriteLine("Сума парних A: " + evenSum);
//        Console.WriteLine("Сума непарних стовпців B: " + oddColumnsSum);
//    }
//}


// Завдання 2

//using System;

//class Program
//{
//    static void Main()
//    {
//        int[,] A = new int[5, 5];
//        Random random = new Random();

//        int min = 100;
//        int max = -100;
//        int minIndex = 0;
//        int maxIndex = 0;
//        int sum = 0;

//        for (int i = 0; i < 5; i++)
//        {
//            for (int j = 0; j < 5; j++)
//            {
//                A[i, j] = random.Next(-100, 101);

//                Console.Write(A[i, j] + "\t");

//                if (A[i, j] < min)
//                {
//                    min = A[i, j];
//                    minIndex = i * 5 + j;
//                }

//                if (A[i, j] > max)
//                {
//                    max = A[i, j];
//                    maxIndex = i * 5 + j;
//                }
//            }

//            Console.WriteLine();
//        }

//        int start = Math.Min(minIndex, maxIndex);
//        int end = Math.Max(minIndex, maxIndex);

//        for (int i = start + 1; i < end; i++)
//        {
//            sum += A[i / 5, i % 5];
//        }

//        Console.WriteLine("Мінімум: " + min);
//        Console.WriteLine("Максимум: " + max);
//        Console.WriteLine("Сума між ними: " + sum);
//    }
//}


// Завдання 3


//using System;

//class Program
//{
//    static void Main()
//    {
//        Console.Write("Введіть текст: ");
//        string text = Console.ReadLine();

//        Console.Write("Введіть зсув: ");
//        int shift = Convert.ToInt32(Console.ReadLine());

//        string encrypted = "";

//        for (int i = 0; i < text.Length; i++)
//        {
//            char letter = text[i];

//            if (letter >= 'a' && letter <= 'z')
//                letter = (char)('a' + (letter - 'a' + shift % 26 + 26) % 26);
//            else if (letter >= 'A' && letter <= 'Z')
//                letter = (char)('A' + (letter - 'A' + shift % 26 + 26) % 26);

//            encrypted += letter;
//        }

//        Console.WriteLine("Зашифрований текст: " + encrypted);

//        string decrypted = "";

//        for (int i = 0; i < encrypted.Length; i++)
//        {
//            char letter = encrypted[i];

//            if (letter >= 'a' && letter <= 'z')
//                letter = (char)('a' + (letter - 'a' - shift % 26 + 26) % 26);
//            else if (letter >= 'A' && letter <= 'Z')
//                letter = (char)('A' + (letter - 'A' - shift % 26 + 26) % 26);

//            decrypted += letter;
//        }

//        Console.WriteLine("Розшифрований текст: " + decrypted);
//    }
//}



// Завдання 4


//using System;

//class Program
//{
//    static void Main()
//    {
//        int[,] A = {
//            { 1, 2 },
//            { 3, 4 }
//        };

//        int[,] B = {
//            { 5, 6 },
//            { 7, 8 }
//        };

//        int[,] C = new int[2, 2];
//        int number = 2;

//        Console.WriteLine("Множення матриці A на число:");

//        for (int i = 0; i < 2; i++)
//        {
//            for (int j = 0; j < 2; j++)
//            {
//                Console.Write(A[i, j] * number + "\t");
//            }

//            Console.WriteLine();
//        }

//        Console.WriteLine("Додавання матриць:");

//        for (int i = 0; i < 2; i++)
//        {
//            for (int j = 0; j < 2; j++)
//            {
//                C[i, j] = A[i, j] + B[i, j];
//                Console.Write(C[i, j] + "\t");
//            }

//            Console.WriteLine();
//        }

//        Console.WriteLine("Добуток матриць:");

//        for (int i = 0; i < 2; i++)
//        {
//            for (int j = 0; j < 2; j++)
//            {
//                C[i, j] = 0;

//                for (int k = 0; k < 2; k++)
//                {
//                    C[i, j] += A[i, k] * B[k, j];
//                }

//                Console.Write(C[i, j] + "\t");
//            }

//            Console.WriteLine();
//        }
//    }
//}



// Завдання 5


//using System;

//class Program
//{
//    static void Main()
//    {
//        Console.Write("Введіть вираз: ");
//        string expression = Console.ReadLine();

//        expression = expression.Replace(" ", "");

//        int result = 0;
//        int sign = 1;
//        int i = 0;

//        while (i < expression.Length)
//        {
//            if (expression[i] == '+')
//            {
//                sign = 1;
//                i++;
//            }
//            else if (expression[i] == '-')
//            {
//                sign = -1;
//                i++;
//            }
//            else
//            {
//                int number = 0;

//                while (i < expression.Length &&
//                       expression[i] >= '0' &&
//                       expression[i] <= '9')
//                {
//                    number = number * 10 + (expression[i] - '0');
//                    i++;
//                }

//                result += number * sign;
//            }
//        }

//        Console.WriteLine("Результат: " + result);
//    }
//}



// Завдання 6


//using System;

//class Program
//{
//    static void Main()
//    {
//        Console.WriteLine("Введіть текст:");
//        string text = Console.ReadLine();

//        bool newSentence = true;
//        string result = "";

//        for (int i = 0; i < text.Length; i++)
//        {
//            char letter = text[i];

//            if (newSentence && char.IsLetter(letter))
//            {
//                letter = char.ToUpper(letter);
//                newSentence = false;
//            }

//            result += letter;

//            if (letter == '.' || letter == '!' || letter == '?')
//            {
//                newSentence = true;
//            }
//        }

//        Console.WriteLine("Результат:");
//        Console.WriteLine(result);
//    }
//}



// Завдання 7


//using System;
//using System.Text.RegularExpressions;

//class Program
//{
//    static void Main()
//    {
//        Console.WriteLine("Введіть текст:");
//        string text = Console.ReadLine();

//        string badWord = "die";

//        int count = Regex.Matches(
//            text,
//            @"\b" + badWord + @"\b",
//            RegexOptions.IgnoreCase
//        ).Count;

//        string result = Regex.Replace(
//            text,
//            @"\b" + badWord + @"\b",
//            "***",
//            RegexOptions.IgnoreCase
//        );

//        Console.WriteLine();
//        Console.WriteLine("Результат:");
//        Console.WriteLine(result);

//        Console.WriteLine("Статистика:");
//        Console.WriteLine("Кількість замін: " + count);
//    }
//}



// Завдання 8


//using System;

//class Program
//{
//    static void Main(string[] args)
//    {
//        if (args.Length < 2)
//        {
//            Console.WriteLine("Введіть текст і ключ зсуву!");
//            return;
//        }

//        string text = args[0];
//        int shift = Convert.ToInt32(args[1]);

//        string result = "";

//        for (int i = 0; i < text.Length; i++)
//        {
//            char letter = text[i];

//            if (letter >= 'a' && letter <= 'z')
//            {
//                letter = (char)('a' + (letter - 'a' + shift % 26 + 26) % 26);
//            }
//            else if (letter >= 'A' && letter <= 'Z')
//            {
//                letter = (char)('A' + (letter - 'A' + shift % 26 + 26) % 26);
//            }

//            result += letter;
//        }

//        Console.WriteLine("Зашифрований текст: " + result);
//    }
//}



// Завдання 9


using System;

class Program
{
    static void Main(string[] args)
    {
        if (args.Length < 3)
        {
            Console.WriteLine("Введіть 3 параметри!");
            return;
        }

        int rows = Convert.ToInt32(args[0]);
        int columns = Convert.ToInt32(args[1]);
        int number = Convert.ToInt32(args[2]);

        int[,] A = new int[rows, columns];

        Random random = new Random();

        Console.WriteLine("Результат:");

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < columns; j++)
            {
                A[i, j] = random.Next(1, 11);
                A[i, j] = A[i, j] * number;

                Console.Write(A[i, j] + "\t");
            }

            Console.WriteLine();
        }
    }
}
