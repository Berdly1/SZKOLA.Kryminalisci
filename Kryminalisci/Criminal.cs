using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kryminalisci
{
    public class Criminal
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public int Age { get; set; }
        public string Crime { get; set; }
        public string Nationality { get; set; }


        public Criminal(string name, string surname, int age, string crime = "Brak informacji", string nationality = "Brak informacji")
        {
            Name = name;
            Surname = surname;
            Age = age;
            Crime = crime;
            Nationality = nationality;
        }

        public override string ToString()
        {
<<<<<<< HEAD
            return $"{Name} {Surname}, Wiek: {Age}";
=======
            return $"{Name} {Surname}, Age: {Age}";
>>>>>>> Criminal_CriminalList
        }
        public void UpdateName(string name)
        {
            if(!string.IsNullOrWhiteSpace(name))
            {
                Name = name;
            }
            else
            {
                return;
            }
        }
        public void UpdateSurname(string surname)
        {
            if(!string.IsNullOrWhiteSpace(surname))
            {
                Surname = surname;
            }
            else
            {
                return;
            }
        }
        public void UpdateAge(int age)
        {
            if(age > 0)
            {
                Age = age;
            }
            else
            {
                return;
            }
        }
        public void UpdateCrime(string crime)
        {
            if(!string.IsNullOrWhiteSpace(crime))
            {
                Crime = crime;
            }
            else
            {
                return;
            }
        }
        public void UpdateNationality(string nationality)
        {
            if (!string.IsNullOrWhiteSpace(nationality))
            {
                Nationality = nationality;
            }
            else
            {
                return;
            }
        }
    }
}
