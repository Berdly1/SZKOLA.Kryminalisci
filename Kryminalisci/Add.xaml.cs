using System;
using System.Windows;
using System.Windows.Controls;

namespace Kryminalisci
{
    /// <summary>
    /// Logika interakcji dla klasy Add.xaml
    /// </summary>
    public partial class Add : Page
    {
        public Add()
        {
            InitializeComponent();
        }


        private void ButtonAdd_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Name.Text) ||
                string.IsNullOrWhiteSpace(Surname.Text) ||
                string.IsNullOrWhiteSpace(Eye.Text) ||
                string.IsNullOrWhiteSpace(Hair.Text) ||
                string.IsNullOrWhiteSpace(Nationality.Text) ||
                string.IsNullOrWhiteSpace(Crime.Text))
            {
                MessageBox.Show(
                    "Wypełnij wszystkie pola przed dodaniem kryminalisty.",
                    "Brakujące dane",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            Criminal criminal = new(
               Name.Text,
               Surname.Text,
               eyeColor: Eye.Text,
               hairColor: Hair.Text,
               nationality: Nationality.Text,
               crime: Crime.Text);

            GlobalVariables.AddCriminal(criminal);

            MessageBox.Show(
                "Dodano pomyślnie.",
                "Sukces",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

        }
    }
}
