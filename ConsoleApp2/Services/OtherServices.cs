using ConsoleApp2.Data;
using ConsoleApp2.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2.Services
{
    public static class OtherServices
    {

        public static void ShowAllActiveCourses(SchoolDbContext context)
        {
            var courses = context.Classes
                                 .Where(c => c.is_Active)
                                 .ToList();
            foreach (var course in courses)
            {
                Console.WriteLine($"Course ID: {course.class_id}, Course Name: {course.class_name}");
            }


        }

        public static void SetGrade(SchoolDbContext context)
        {
            using var transaction = context.Database.BeginTransaction();

            try
            {
                Console.WriteLine("Enter Student Name:");
                string studentName = Console.ReadLine();

                var student = context.Students
                    .Include(s => s._class)
                    .FirstOrDefault(s => s.fullname == studentName);

                if (student == null)
                {
                    Console.WriteLine("Student not found.");
                    transaction.Rollback();
                    return;
                }

                Console.WriteLine($"Classes attended by {student.fullname}:");
                foreach (var cls in student._class)
                {
                    Console.WriteLine($"{cls.class_name}");
                }

                Console.WriteLine("Enter Class Name:");
                string className = Console.ReadLine();

                var clsSelected = context.Classes.FirstOrDefault(c => c.class_name == className);
                if (clsSelected == null)
                {
                    Console.WriteLine("Class not found.");
                    transaction.Rollback();
                    return;
                }

                Console.WriteLine("Enter Grade Value (A-F):");
                string gradeValue = Console.ReadLine();

                int numericGrade;

                switch (gradeValue.ToUpper())
                {
                    case "A": numericGrade = 4; break;
                    case "B": numericGrade = 3; break;
                    case "C": numericGrade = 2; break;
                    case "D": numericGrade = 1; break;
                    case "F": numericGrade = 0; break;
                    default:
                        Console.WriteLine("Invalid grade value. Please enter A–F.");
                        transaction.Rollback();
                        return;
                }

                var grade = new Grades
                {
                    student_id = student.student_id,
                    class_id = clsSelected.class_id,
                    grade_score = gradeValue,
                    grade_numeric = numericGrade,
                    date_set = DateOnly.FromDateTime(DateTime.Today)
                };

                context.Grades.Add(grade);
                context.SaveChanges();
                transaction.Commit();

                Console.WriteLine("Grade set successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                transaction.Rollback();
            }
        }
    }
    }
