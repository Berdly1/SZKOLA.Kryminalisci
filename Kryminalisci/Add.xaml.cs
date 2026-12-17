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

        private void Check_Click(
            object sender,
            RoutedEventArgs e)
        {
            Criminal criminal = new(
                Name.Text,
                Surname.Text,
                eyeColor: Eye.Text,
                hairColor: Hair.Text,
                nationality: Nationality.Text,
                crime: Crime.Text);

            GlobalVariables.AddCriminal(criminal);

            MessageBox.Show(
                "Kryminalista został dodany i zapisany.",
                "Sukces",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }
}
