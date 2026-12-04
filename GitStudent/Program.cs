using System;
using System.Collections.Generic;
using System.Linq;

namespace GitStudent
{
    internal class Program
    {
        static List<Student> students = new List<Student>();

        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\n===== Git Student Manager =====");
                Console.WriteLine("1. Add Student");
                Console.WriteLine("2. Search Student");
                Console.WriteLine("3. Delete Student");
                Console.WriteLine("4. Show All Students");
                Console.WriteLine("0. Exit");

                Console.Write("Select an option: ");
                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddStudent();
                        break;
                    case "2":
                        SearchStudent();
                        break;
                    case "3":
                        DeleteStudent();
                        break;
                    case "4":
                        ShowAllStudents();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Invalid option!");
                        break;
                }
            }
        }

        // متد اضافه کردن دانشجو (نفر اول)
        static void AddStudent()
        {
            Console.Write("Enter student name: ");
            string? name = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Name cannot be empty.");
                return;
            }

            Console.Write("Enter student ID: ");
            string? id = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(id))
            {
                Console.WriteLine("Student ID cannot be empty.");
                return;
            }

            Console.Write("Enter major: ");
            string? major = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(major))
            {
                Console.WriteLine("Major cannot be empty.");
                return;
            }

            students.Add(new Student(name.Trim(), id.Trim(), major.Trim()));
            Console.WriteLine($"Student '{name.Trim()}' added successfully.");
        }

        // متد جستجوی دانشجو (نفر دوم - پوریا)
        static void SearchStudent()
        {
            Console.Write("Enter student name or ID to search: ");
            string? query = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(query))
            {
                Console.WriteLine("Search term cannot be empty.");
                return;
            }

            var matches = students.Where(s =>
                s.Name.Contains(query.Trim(), StringComparison.OrdinalIgnoreCase) ||
                s.StudentId.Contains(query.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();

            if (matches.Count == 0)
            {
                Console.WriteLine("No student found matching your search.");
                return;
            }

            Console.WriteLine($"Found {matches.Count} student(s):");
            foreach (var s in matches)
            {
                Console.WriteLine($"- {s.Name} | ID: {s.StudentId} | Major: {s.Major}");
            }
        }

        // متد حذف دانشجو (نفر سوم - علیرضا)
        static void DeleteStudent()
        {
            Console.Write("Enter student ID to delete: ");
            string? id = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(id))
            {
                Console.WriteLine("Student ID cannot be empty.");
                return;
            }

            var studentToDelete = students.FirstOrDefault(s => 
                s.StudentId.Equals(id.Trim(), StringComparison.OrdinalIgnoreCase));

            if (studentToDelete == null)
            {
                Console.WriteLine("Student not found.");
                return;
            }

            Console.WriteLine($"Found: {studentToDelete.Name} | ID: {studentToDelete.StudentId} | Major: {studentToDelete.Major}");
            Console.Write("Are you sure you want to delete this student? (y/n): ");
            string? confirm = Console.ReadLine();

            if (confirm?.Trim().ToLower() == "y")
            {
                students.Remove(studentToDelete);
                Console.WriteLine("Student deleted successfully.");
            }
            else
            {
                Console.WriteLine("Deletion cancelled.");
            }
        }

        // نمایش همه دانشجوها
        static void ShowAllStudents()
        {
            if (students.Count == 0)
            {
                Console.WriteLine("No students in the list.");
                return;
            }
            foreach (var s in students)
            {
                Console.WriteLine($"- {s.Name} | ID: {s.StudentId} | Major: {s.Major}");
            }
        }
    }

    class Student
    {
        public string Name { get; set; }
        public string StudentId { get; set; }
        public string Major { get; set; }

        public Student(string name, string studentId, string major)
        {
            Name = name;
            StudentId = studentId;
            Major = major;
        }
    }
}