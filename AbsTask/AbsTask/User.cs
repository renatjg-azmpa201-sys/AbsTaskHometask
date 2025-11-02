using System;
using System.Text.RegularExpressions;

namespace AbsTask
{
    public class User : Account, IPerson
    {
        private static int _idCounter = 0;
        public int Id { get; }
        public string Fullname { get; set; }
        public string Email { get; set; }

        private string _password;
        public string Password
        {
            get => _password;
            private set
            {
                if (!PasswordChecker(value))
                    throw new Exception("Şifrə tələblərə cavab vermir!");
                _password = value;
            }
        }

        public User(string fullname, string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new Exception("Email boş ola bilməz!");
            if (string.IsNullOrWhiteSpace(password))
                throw new Exception("Şifrə boş ola bilməz!");

            _idCounter++;
            Id = _idCounter;
            Fullname = fullname;
            Email = email;
            Password = password;
        }

        public override bool PasswordChecker(string password)
        {
            if (password.Length < 8)
                return false;
            if (!Regex.IsMatch(password, "[A-Z]"))
                return false;
            if (!Regex.IsMatch(password, "[a-z]"))
                return false;
            if (!Regex.IsMatch(password, "[0-9]"))
                return false;

            return true;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Id: {Id}, Fullname: {Fullname}, Email: {Email}");
        }
    }
}
