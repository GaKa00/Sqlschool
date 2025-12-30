using ConsoleApp2.Data;
using ConsoleApp2.Services;

namespace ConsoleApp2
{
    internal static class Menu
    {
        public static void MainMenu()
        {
            using var context = new SchoolDbContext();

            bool running = true;

            while (running)
            {
                Console.Clear();
                Console.WriteLine("===== SQL SCHOOL =====");
                Console.WriteLine("1. Show all students");
                Console.WriteLine("2. Show students with grades & classes");
                Console.WriteLine("3. Add student");
                Console.WriteLine("4. Show personnel");
                Console.WriteLine("5. Add personnel");
                Console.WriteLine("6. Show Active Courses");
                Console.WriteLine("7. Set Grade for Student");
                Console.WriteLine("0. Exit");
                Console.Write("\nChoose an option: ");

                string choice = Console.ReadLine();

                Console.Clear();

                switch (choice)
                {
                    case "1":
                        StudentService.GetStudents(context);
                        break;

                    case "2":
                        StudentService.ShowStudentInfo(context);
                        break;

                    case "3":
                        StudentService.AddStudent(context);
                        break;

                    case "4":
                        PersonnelService.GetPersonnel(context);
                        break;

                    case "5":
                        PersonnelService.AddPersonnel(context);
                        break;
                     case "6":
                         OtherServices.ShowAllActiveCourses(context);
                            break;
                    case "7":
                        OtherServices.SetGrade(context);
                        break; 
                    case "0":
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }

                if (running)
                {
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                }
            }
        }
    }
}