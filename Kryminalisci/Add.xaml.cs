using System;
using System.Windows;
using System.Windows.Controls;

namespace Kryminalisci
{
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
                string.IsNullOrWhiteSpace(Age.Text) ||
                string.IsNullOrWhiteSpace(Height.Text) ||
                string.IsNullOrWhiteSpace(Weight.Text) ||
                string.IsNullOrWhiteSpace(Eye.Text) ||
                string.IsNullOrWhiteSpace(Hair.Text) ||
                string.IsNullOrWhiteSpace(Nationality.Text) ||
                string.IsNullOrWhiteSpace(Crime.Text) ||
                string.IsNullOrWhiteSpace(CharFeatures.Text))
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
               int.Parse(Age.Text),
               float.Parse(Height.Text),
               float.Parse(Weight.Text),
               Eye.Text,
               Hair.Text,
               Nationality.Text,
               Crime.Text,
               CharFeatures.Text);

            GlobalVariables.AddCriminal(criminal);

            MessageBox.Show(
                "Dodano pomyślnie.",
                "Sukces",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

        }
    }
}
