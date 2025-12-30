using ConsoleApp2.Data;
using ConsoleApp2.Models;

namespace ConsoleApp2.Services
{
    public static class PersonnelService
    {
        public static void GetPersonnel(SchoolDbContext context)
        {
            Console.Write("Show all personnel? (y/n): ");
            var input = Console.ReadLine();

            List<Personnel> personnel;

            if (input?.ToLower() == "y")
            {
                personnel = context.Personnel.ToList();
            }
            else
            {
                Console.Write("Enter role (Teacher/Admin/Counselor): ");
                var role = Console.ReadLine();

                personnel = context.Personnel
                                   .Where(p => p.title == role)
                                   .ToList();
            }

            foreach (var p in personnel)
            {
                Console.WriteLine(
                    $"ID: {p.personnel_id}, " +
                    $"Name: {p.fullname}, " +
                    $"Role: {p.title}"
                );
            }
        }

        public static void AddPersonnel(SchoolDbContext context)
        {
            Console.Write("Enter full name: ");
            var name = Console.ReadLine();

            Console.Write("Enter role: ");
            var role = Console.ReadLine();

            var person = new Personnel
            {
                fullname = name,
                title = role
            };

            context.Personnel.Add(person);
            context.SaveChanges();

            Console.WriteLine("Personnel added successfully.");
        }
    }
}