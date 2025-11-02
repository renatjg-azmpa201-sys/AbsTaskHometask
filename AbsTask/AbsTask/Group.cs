using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace AbsTask
{
    public class Group
    {
        public string GroupNo { get; set; }
        public int StudentLimit { get; set; }
        private List<Student> Students = new List<Student>();

        public Group(string groupNo, int studentLimit)
        {
            if (!CheckGroupNo(groupNo))
                throw new Exception("GroupNo formatı yanlışdır! (məs: AB123)");
            if (studentLimit < 5 || studentLimit > 18)
                throw new Exception("Student limit 5-18 arasında olmalıdır!");

            GroupNo = groupNo;
            StudentLimit = studentLimit;
        }

        public bool CheckGroupNo(string groupNo)
        {
            return Regex.IsMatch(groupNo, @"^[A-Z]{2}\d{3}$");
        }

        public void AddStudent(Student student)
        {
            if (Students.Count >= StudentLimit)
            {
                Console.WriteLine("Limit dolub, yeni student əlavə edilə bilməz!");
                return;
            }

            Students.Add(student);
            Console.WriteLine("Student uğurla əlavə olundu!");
        }

        public Student GetStudent(int id)
        {
            return Students.Find(s => s.Id == id);
        }

        public List<Student> GetAllStudents()
        {
            return Students;
        }
    }
}
