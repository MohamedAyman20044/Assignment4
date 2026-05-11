using System;

/// <summary>
/// I use AI from some Helpe, but I have written the code by myself and I understand it all.
/// </summary>
enum DayOfWeek
{
    Saturday,
    Sunday,
    Monday,
    Tuesday,
    Wednesday,
    Thursday,
    Friday
}


enum Grade { A, B, C, D, F }

class Assignment05
{

    static double Add(double a, double b) => a + b;
    static double Subtract(double a, double b) => a - b;
    static double Multiply(double a, double b) => a * b;
    static double Divide(double a, double b)
    {
        if (b == 0)
        {
            Console.WriteLine("Error: Division by zero is not allowed.");
            return double.NaN;
        }
        return a / b;
    }

    static void CalculateCircle(double radius, out double area, out double circumference)
    {
        area = Math.PI * radius * radius;
        circumference = 2 * Math.PI * radius;
    }

    static Grade GetGrade(int score)
    {
        if (score >= 90) return Grade.A;
        if (score >= 80) return Grade.B;
        if (score >= 70) return Grade.C;
        if (score >= 60) return Grade.D;
        return Grade.F;
    }

    static double CalculateAverage(int[] scores)
    {
        double sum = 0;
        for (int i = 0; i < scores.Length; i++)
            sum += scores[i];
        return sum / scores.Length;
    }

    static void GetMinMax(int[] scores, out int min, out int max)
    {
        min = scores[0];
        max = scores[0];
        for (int i = 1; i < scores.Length; i++)
        {
            if (scores[i] < min) min = scores[i];
            if (scores[i] > max) max = scores[i];
        }
    }

    static void Main()
    {
        // ── Part 1 Q1: Day of the Week ───────────────────────────
        Console.WriteLine("===== Part 1: Day of the Week =====");
        Console.Write("Enter a day number (0 = Saturday ... 6 = Friday): ");
        int dayNumber = int.Parse(Console.ReadLine());

        DayOfWeek day = (DayOfWeek)dayNumber;
        Console.WriteLine($"Day: {day}");

        switch (day)
        {
            case DayOfWeek.Saturday:
            case DayOfWeek.Sunday:
                Console.WriteLine("Weekend");
                break;
            default:
                Console.WriteLine("Workday");
                break;
        }

        Console.WriteLine("\n===== Part 2 Q1: Array Statistics =====");
        Console.Write("Enter the size of the array: ");
        int size = int.Parse(Console.ReadLine());
        int[] arr = new int[size];

        for (int i = 0; i < size; i++)
        {
            Console.Write($"Enter element [{i}]: ");
            arr[i] = int.Parse(Console.ReadLine());
        }

        int sum = 0, arrMax = arr[0], arrMin = arr[0];
        for (int i = 0; i < arr.Length; i++)
        {
            sum += arr[i];
            if (arr[i] > arrMax) arrMax = arr[i];
            if (arr[i] < arrMin) arrMin = arr[i];
        }

        Console.WriteLine($"Sum: {sum}");
        Console.WriteLine($"Average: {(double)sum / size:F2}");
        Console.WriteLine($"Maximum: {arrMax}");
        Console.WriteLine($"Minimum: {arrMin}");

        Console.Write("Reversed: ");
        for (int i = size - 1; i >= 0; i--)
            Console.Write(arr[i] + (i > 0 ? ", " : "\n"));

        // ── Part 2 Q2: Student Grades Matrix ─────────────────────
        Console.WriteLine("\n===== Part 2 Q2: Student Grades Matrix =====");
        int[,] grades = new int[3, 4];
        for (int s = 0; s < 3; s++)
        {
            Console.WriteLine($"Enter 4 grades for Student {s + 1}:");
            for (int g = 0; g < 4; g++)
            {
                Console.Write($"  Subject {g + 1}: ");
                grades[s, g] = int.Parse(Console.ReadLine());
            }
        }

        double classTotal = 0;
        for (int s = 0; s < 3; s++)
        {
            double studentSum = 0;
            for (int g = 0; g < 4; g++) studentSum += grades[s, g];
            double avg = studentSum / 4;
            classTotal += avg;
            Console.WriteLine($"Student {s + 1} Average: {avg:F2}");
        }
        Console.WriteLine($"Class Average: {classTotal / 3:F2}");

        // ── Part 3 Q1: Calculator ─────────────────────────────────
        Console.WriteLine("\n===== Part 3 Q1: Calculator =====");
        Console.Write("Enter first number: ");
        double num1 = double.Parse(Console.ReadLine());
        Console.Write("Enter second number: ");
        double num2 = double.Parse(Console.ReadLine());
        Console.Write("Enter operation (+, -, *, /): ");
        string op = Console.ReadLine();

        double result = op switch
        {
            "+" => Add(num1, num2),
            "-" => Subtract(num1, num2),
            "*" => Multiply(num1, num2),
            "/" => Divide(num1, num2),
            _   => throw new InvalidOperationException("Unknown operator")
        };

        if (!double.IsNaN(result))
            Console.WriteLine($"Result: {result}");

        // ── Part 3 Q2: Circle Calculator ─────────────────────────
        Console.WriteLine("\n===== Part 3 Q2: Circle Calculator =====");
        Console.Write("Enter the radius: ");
        double radius = double.Parse(Console.ReadLine());
        CalculateCircle(radius, out double area, out double circumference);
        Console.WriteLine($"Area: {area:F4}");
        Console.WriteLine($"Circumference: {circumference:F4}");

        // ── Mini Project: Student Grade Manager ──────────────────
        Console.WriteLine("\n===== Mini Project: Student Grade Manager =====");
        int[] scores = new int[5];
        for (int i = 0; i < 5; i++)
        {
            Console.Write($"Enter score for Student {i + 1}: ");
            scores[i] = int.Parse(Console.ReadLine());
        }

        Console.WriteLine("\nResults:");
        for (int i = 0; i < 5; i++)
            Console.WriteLine($"  Student {i + 1}: Score = {scores[i]}, Grade = {GetGrade(scores[i])}");

        GetMinMax(scores, out int minScore, out int maxScore);
        Console.WriteLine($"\nClass Average : {CalculateAverage(scores):F2}");
        Console.WriteLine($"Minimum Score : {minScore}");
        Console.WriteLine($"Maximum Score : {maxScore}");
    }
}
