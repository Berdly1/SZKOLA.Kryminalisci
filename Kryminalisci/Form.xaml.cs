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

        private void Check_Click(object sender, RoutedEventArgs e)
        {
            float maxZgodnosc = 0;
            Criminal? najbardziejZgodny = null;
            foreach (Criminal kryminalista in GlobalVariables.criminalList.GetAllCriminals())
            {
                int score = 0;
                if (kryminalista.Name.Trim().ToLower() == Name.Text.Trim().ToLower()) score++;
                if (kryminalista.Surname.Trim().ToLower() == Surname.Text.Trim().ToLower()) score++;
                if (kryminalista.EyeColor.Trim().ToLower() == Eye.Text.Trim().ToLower()) score++;
                if (kryminalista.HairColor.Trim().ToLower() == Hair.Text.Trim().ToLower()) score++;
                if (kryminalista.Nationality.Trim().ToLower() == Nationality.Text.Trim().ToLower()) score++;
                if (kryminalista.Crime.Trim().ToLower() == Crime.Text.Trim().ToLower()) score++;
                    
                if (score > maxZgodnosc)
                {
                    maxZgodnosc = score;
                    najbardziejZgodny = kryminalista;
                    if (maxZgodnosc == 6)
                    {
                        break;
                    }
                }
                
            }
            
            if (najbardziejZgodny == null)
            {
                MessageBox.Show("Nie znaleziono pasującego kryminalisty.");
                return;
            }
            NavigationService?.Navigate(new FormWyswietlanie(najbardziejZgodny, (maxZgodnosc/6f)*100f));
        }
    }
}
