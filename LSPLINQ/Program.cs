using System;
using System.Collections.Generic;
using System.Linq;

namespace LINQ_19
{
    class Student
    {
        public string Name { get; set; }
        public double AverageGrade { get; set; }

        public override string ToString()
        {
            return $"{Name} - {AverageGrade}";
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            // 1
            Console.WriteLine("========== TASK 1 ==========");

            List<int> numbers = new List<int>();

            Console.Write("Enter number of elements: ");
            int count = Convert.ToInt32(Console.ReadLine());

            for (int i = 0; i < count; i++)
            {
                Console.Write($"Enter number {i + 1}: ");
                numbers.Add(Convert.ToInt32(Console.ReadLine()));
            }

            var result1 = numbers
                .Select(x => x * x)
                .Where(x => x % 2 == 0);

            ShowCollection(result1, "Even squares");


            // 2
            Console.WriteLine("\n========== TASK 2 ==========");

            List<string> words = new List<string>();

            Console.Write("Enter number of words: ");
            count = Convert.ToInt32(Console.ReadLine());

            for (int i = 0; i < count; i++)
            {
                Console.Write($"Enter word {i + 1}: ");
                words.Add(Console.ReadLine()!);
            }

            var result2 = words
                .Distinct()
                .Where(x => x.Length > 0 && char.IsUpper(x[0]));

            ShowCollection(result2, "Words starting with uppercase letter");


            // 3
            Console.WriteLine("\n========== TASK 3 ==========");

            List<int> numbers2 = new List<int>();

            Console.Write("Enter number of elements: ");
            count = Convert.ToInt32(Console.ReadLine());

            for (int i = 0; i < count; i++)
            {
                Console.Write($"Enter number {i + 1}: ");
                numbers2.Add(Convert.ToInt32(Console.ReadLine()));
            }

            var result3 = numbers2
                .Where(x => x % 3 == 0 || x % 5 == 0)
                .Sum();

            Console.WriteLine("Sum of numbers divisible by 3 or 5: " + result3);


            // 4
            Console.WriteLine("\n========== TASK 4 ==========");

            List<Student> students = new List<Student>();

            Console.Write("Enter number of students: ");
            count = Convert.ToInt32(Console.ReadLine());

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"\nStudent {i + 1}:");

                Console.Write("Enter name: ");
                string name = Console.ReadLine()!;

                Console.Write("Enter average grade: ");
                double grade = Convert.ToDouble(Console.ReadLine());

                students.Add(new Student
                {
                    Name = name,
                    AverageGrade = grade
                });
            }

            Console.Write("\nEnter minimum average grade: ");
            double threshold = Convert.ToDouble(Console.ReadLine());

            var result4 = students
                .Where(s => s.AverageGrade > threshold)
                .OrderBy(s => s.Name)
                .Select(s => s.Name);

            ShowCollection(result4, "Students with grades above threshold");

            Console.ReadKey();

            // 5
            Console.WriteLine("\n========== TASK 5 ==========");

            List<int> numbers3 = new List<int>();

            Console.Write("Enter number of elements: ");
            count = Convert.ToInt32(Console.ReadLine());

            for (int i = 0; i < count; i++)
            {
                Console.Write($"Enter number {i + 1}: ");
                numbers3.Add(Convert.ToInt32(Console.ReadLine()));
            }

            var result5 = numbers3
                .Where(x => x % 2 != 0)
                .OrderBy(x => x)
                .Take(5);

            ShowCollection(result5, "First 5 odd numbers after sorting");
        }

        static void ShowCollection<T>(
            IEnumerable<T> collection, string? title = null)
        {
            Console.WriteLine($"\n{title ?? "Collection"}:");

            foreach (var item in collection)
            {
                Console.WriteLine(item);
            }

        }
    }


}

