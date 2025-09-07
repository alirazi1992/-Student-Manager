using System;
using System.Collections.Generic;

namespace StudentManager
{
    class Program
    {
        static void Main()
        {
            Console.Title = "Student Manager - Day 6";
            var students = new List<Student>();

            while (true)
            {
                ShowMenu();
                string choice = Console.ReadLine()?.Trim() ?? "";

                switch (choice)
                {
                    case "1": AddStudent(students); break;
                    case "2": ListStudents(students); break;
                    case "3": SearchStudent(students); break;
                    case "0":
                        Console.WriteLine("Bye 👋");
                        return;
                    default:
                        Warn("❌ Invalid choice, try again.");
                        break;
                }
            }
        }

        static void ShowMenu()
        {
            Console.WriteLine();
            Console.WriteLine("=== Student Manager ===");
            Console.WriteLine("1) Add student");
            Console.WriteLine("2) List all students");
            Console.WriteLine("3) Search student by name");
            Console.WriteLine("0) Exit");
            Console.Write("Choose: ");
        }

        static void AddStudent(List<Student> students)
        {
            Console.Write("Name: ");
            string name = Console.ReadLine() ?? "";

            int age = ReadInt("Age: ", 5, 100);

            Console.Write("Grade (A-F): ");
            string grade = Console.ReadLine()?.ToUpper() ?? "N/A";

            students.Add(new Student { Name = name, Age = age, Grade = grade });
            Notify("✅ Student added successfully!");
        }

        static void ListStudents(List<Student> students)
        {
            if (students.Count == 0)
            {
                Info("No students yet.");
                return;
            }

            Console.WriteLine("\n#   Name                Age  Grade");
            Console.WriteLine("-----------------------------------");

            for (int i = 0; i < students.Count; i++)
            {
                var s = students[i];
                Console.WriteLine($"{i + 1,2}. {s.Name,-18} {s.Age,3}   {s.Grade}");
            }
        }

        static void SearchStudent(List<Student> students)
        {
            Console.Write("Enter name to search: ");
            string keyword = (Console.ReadLine() ?? "").ToLower();

            var results = students.FindAll(s => s.Name.ToLower().Contains(keyword));

            if (results.Count == 0)
            {
                Warn("No student found.");
                return;
            }

            Console.WriteLine("\nResults:");
            foreach (var s in results)
            {
                Console.WriteLine($"- {s.Name}, Age {s.Age}, Grade {s.Grade}");
            }
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int value) && value >= min && value <= max)
                    return value;

                Warn($"Please enter a number between {min} and {max}.");
            }
        }

        // Colored console helpers
        static void Warn(string msg) { Console.ForegroundColor = ConsoleColor.Yellow; Console.WriteLine(msg); Console.ResetColor(); }
        static void Notify(string msg) { Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine(msg); Console.ResetColor(); }
        static void Info(string msg) { Console.ForegroundColor = ConsoleColor.Cyan; Console.WriteLine(msg); Console.ResetColor(); }
    }

    // OOP: Student class
    class Student
    {
        public string Name { get; set; } = "";
        public int Age { get; set; }
        public string Grade { get; set; } = "N/A";
    }
}
