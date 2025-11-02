using System;

namespace AbsTask
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Yeni istifadəçi yaradın:");
            Console.Write("Fullname: ");
            string fullname = Console.ReadLine();

            Console.Write("Email: ");
            string email = Console.ReadLine();

            Console.Write("Password: ");
            string password = Console.ReadLine();

            User user = new User(fullname, email, password);

            Console.WriteLine("\n1. Show info");
            Console.WriteLine("2. Create new group");
            Console.Write("Seçiminizi daxil edin: ");
            string firstChoice = Console.ReadLine();

            Group group = null;

            if (firstChoice == "1")
            {
                user.ShowInfo();
                return;
            }
            else if (firstChoice == "2")
            {
                Console.Write("GroupNo daxil edin (məs: AB123): ");
                string groupNo = Console.ReadLine();

                Console.Write("Student limit daxil edin (5-18): ");
                int limit = Convert.ToInt32(Console.ReadLine());

                group = new Group(groupNo, limit);
                Console.WriteLine("Yeni qrup yaradıldı!");
            }

            while (true)
            {
                Console.WriteLine("\n--- MENU ---");
                Console.WriteLine("1. Show all students");
                Console.WriteLine("2. Get student by id");
                Console.WriteLine("3. Add student");
                Console.WriteLine("0. Quit");
                Console.Write("Seçiminizi daxil edin: ");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    var students = group.GetAllStudents();
                    if (students.Count == 0)
                        Console.WriteLine("Qrupda hələ tələbə yoxdur.");
                    else
                        foreach (var s in students)
                            s.ShowInfo();
                }
                else if (choice == "2")
                {
                    Console.Write("Axtardığınız tələbənin id-sini daxil edin: ");
                    int id = Convert.ToInt32(Console.ReadLine());

                    Student s = group.GetStudent(id);
                    if (s == null)
                        Console.WriteLine("Tələbə tapılmadı!");
                    else
                        s.ShowInfo();
                }
                else if (choice == "3")
                {
                    Console.Write("Fullname: ");
                    string stFull = Console.ReadLine();
                    Console.Write("Point: ");
                    double stPoint = Convert.ToDouble(Console.ReadLine());

                    Student st = new Student(stFull, stPoint);
                    group.AddStudent(st);
                }
                else if (choice == "0")
                {
                    Console.WriteLine("Proqram dayandırıldı.");
                    break;
                }
            }
        }
    }
}
