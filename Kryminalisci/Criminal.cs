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
        public float Height { get; set; }
        public float Weight { get; set; }
        public string EyeColor { get; set; }
        public string HairColor { get; set; }
        public string Crime { get; set; }
        public string Nationality { get; set; }
        public string CharacteristicFeatures { get; set; }
        public Criminal(
            string name, 
            string surname, 
            int age = 0, 
            float height = 0.0f,
            float weight = 0.0f,
            string eyeColor = "Brak informacji", 
            string hairColor = "Brak informacji", 
            string crime = "Brak informacji", 
            string nationality = "Brak informacji", 
            string characteristicFeatures = "Brak informacji"
            )
        {
            Name = name;
            Surname = surname;
            Age = age;
            Height = height;
            Weight = weight;
            EyeColor = eyeColor;
            HairColor = hairColor;
            Crime = crime;
            Nationality = nationality;
            CharacteristicFeatures = characteristicFeatures;
        }

        public override string ToString()
        {

            return $"{Name} {Surname}";

        }
    }
}
