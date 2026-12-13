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

            return $"{Name} {Surname}";

        }
    }
}
