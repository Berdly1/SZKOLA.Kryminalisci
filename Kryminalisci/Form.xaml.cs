using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Kryminalisci
{
    public partial class Form : Page
    {
        public Form()
        {
            InitializeComponent();
        }

        //private void Check_Click(object sender, RoutedEventArgs e)
        //{
        //    float maxZgodnosc = 0;
        //    Criminal? najbardziejZgodny = null;
        //    foreach (Criminal kryminalista in GlobalVariables.criminalList.GetAllCriminals())
        //    {
        //        int score = 0;
        //        if (kryminalista.Name.Trim().ToLower() == Name.Text.Trim().ToLower()) score++;
        //        if (kryminalista.Surname.Trim().ToLower() == Surname.Text.Trim().ToLower()) score++;
        //        if (kryminalista.EyeColor.Trim().ToLower() == Eye.Text.Trim().ToLower()) score++;
        //        if (kryminalista.HairColor.Trim().ToLower() == Hair.Text.Trim().ToLower()) score++;
        //        if (kryminalista.Nationality.Trim().ToLower() == Nationality.Text.Trim().ToLower()) score++;
        //        if (kryminalista.Crime.Trim().ToLower() == Crime.Text.Trim().ToLower()) score++;

        //        if (score > maxZgodnosc)
        //        {
        //            maxZgodnosc = score;
        //            najbardziejZgodny = kryminalista;
        //            if (maxZgodnosc == 6)
        //            {
        //                break;
        //            }
        //        }

        //    }

        //    if (najbardziejZgodny == null)
        //    {
        //        MessageBox.Show("Nie znaleziono pasującego kryminalisty.");
        //        return;
        //    }
        //    NavigationService?.Navigate(new FormWyswietlanie(najbardziejZgodny, (maxZgodnosc/6f)*100f));
        //}
        private void Check_Click(object sender, RoutedEventArgs e)
        {
            var kryteria = new (string wpisane, Func<Criminal, string> pobierz)[]
            {
                (Name.Text, c => c.Name),
                (Surname.Text, c => c.Surname),
                (Age.Text, c => c.Age.ToString()),
                (Height.Text, c => c.Height.ToString()),
                (Weigt.Text, c => c.Weight.ToString()),
                (Eye.Text, c => c.EyeColor),
                (Hair.Text, c => c.HairColor),
                (Nationality.Text, c => c.Nationality),
                (Crime.Text, c => c.Crime),
                (Characteristic_features.Text, c => c.CharacteristicFeatures.ToString()),
            };

            var wypelnione = kryteria
                .Where(k => !string.IsNullOrWhiteSpace(k.wpisane))
                .ToArray();

            if (wypelnione.Length == 0)
            {
                MessageBox.Show("Enter at least one piece of information.");
                return;
            }

            Criminal? najlepszy = null;
            int najlepszyWynik = 0;

            foreach (Criminal osoba in GlobalVariables.criminalList.GetAllCriminals())
            {
                int zgodne = wypelnione.Count(k =>
                    string.Equals(
                        k.wpisane.Trim(),
                        k.pobierz(osoba)?.Trim(),
                        StringComparison.OrdinalIgnoreCase));

                if (zgodne > najlepszyWynik)
                {
                    najlepszyWynik = zgodne;
                    najlepszy = osoba;
                }
            }

            if (najlepszy == null)
            {
                MessageBox.Show("No matching person found.");
                return;
            }

            float procent = najlepszyWynik * 100f / wypelnione.Length;

            NavigationService?.Navigate(
                new FormWyswietlanie(najlepszy, procent));
        }
    }
}
