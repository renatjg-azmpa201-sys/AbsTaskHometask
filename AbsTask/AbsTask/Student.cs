using System;

namespace AbsTask
{
    public class Student : IPerson
    {
        private static int _idCounter = 0;
        public int Id { get; }
        public string Fullname { get; set; }
        public double Point { get; set; }

        public Student(string fullname, double point)
        {
            if (string.IsNullOrWhiteSpace(fullname))
                throw new Exception("Fullname boş ola bilməz!");
            if (point < 0)
                throw new Exception("Point mənfi ola bilməz!");

            _idCounter++;
            Id = _idCounter;
            Fullname = fullname;
            Point = point;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Id: {Id}, Fullname: {Fullname}, Point: {Point}");
        }
    }
}
