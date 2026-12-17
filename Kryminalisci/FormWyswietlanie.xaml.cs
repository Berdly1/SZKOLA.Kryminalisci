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
    public partial class FormWyswietlanie : Page
    {
        public FormWyswietlanie()
        {
            InitializeComponent();
        }
        public FormWyswietlanie(Criminal cryminalista, float zgodnosc)
        {
            InitializeComponent();
            NameResult.Text = cryminalista.Name;
            SurnameResult.Text = cryminalista.Surname;
            EyeResult.Text = cryminalista.EyeColor;
            HairResult.Text = cryminalista.HairColor;
            NationalityResult.Text = cryminalista.Nationality;
            CrimeResult.Text = cryminalista.Crime;
            Procenty.Text = $"{Math.Round(zgodnosc)}%";
        }

        private void ButtonGoBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new Form());
        }

        private void ButtonGenerate_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}