using ConsoleApp2.Data;
using ConsoleApp2.Models;
using Microsoft.EntityFrameworkCore;

namespace ConsoleApp2.Services
{
    public static class StudentService
    {
        public static void GetStudents(SchoolDbContext context)
        {
            var students = context.Students.ToList();

            foreach (var student in students)
            {
                Console.WriteLine(
                    $"ID: {student.student_id}, " +
                    $"Name: {student.fullname}, " +
                    $"PN: {student.personalnumber}"
                );
            }
        }

        public static void AddStudent(SchoolDbContext context)
        {
            Console.Write("Enter full name: ");
            var fullname = Console.ReadLine();

            Console.Write("Enter PersonalNumber XXXXXXXX-YYY ");
            var dobInput = Console.ReadLine();

            if (!DateTime.TryParse(dobInput, out var dob))
            {
                Console.WriteLine("Invalid date.");
                return;
            }

            var student = new Students
            {
                fullname = fullname,
                personalnumber = dob.ToString("yyyyMMdd")
            };

            context.Students.Add(student);
            context.SaveChanges();

            Console.WriteLine("Student added successfully.");
        }

        public static void ShowStudentInfo(SchoolDbContext context)
        {
            var students = context.Students
                .Include(s => s.Grades)
                    .Include(g => g._class)
                .ToList();

            foreach (var student in students)
            {
                Console.WriteLine(
                    $"ID: {student.student_id}\n" +
                    $"Name: {student.fullname}\n" +
                    $"PN: {student.personalnumber}\n" +
                    $"------------------------" +
                    $"\n" +
                    "Grades:"
                );

                foreach (var _class in student._class)
                {
                    Console.WriteLine(
                        $"Class: {_class.class_name}, " + $"{_class.class_code}"
                    );

                foreach (var grade in student.Grades)
                {

                        if (grade.class_id == _class.class_id)
                        {
                            Console.WriteLine(
                                $"  {grade.grade_score} / {grade.grade_numeric}"
                            );
                        }
                    }

                }
                }





                Console.WriteLine();
            }
        }

    }
