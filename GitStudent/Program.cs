using System;
using System.Collections.Generic;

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
                        Console.WriteLine("Add Student (Pending by Member 1)");
                        break;
                    case "2":
                        Console.WriteLine("Search Student (Pending by Member 2)");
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

            // پیدا کردن دانشجو بر اساس شماره دانشجویی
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
