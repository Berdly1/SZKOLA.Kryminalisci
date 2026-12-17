using System;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;

namespace Kryminalisci
{
    public partial class FormWyswietlanie : Page
    {
        private readonly Criminal? criminal;

        public FormWyswietlanie()
        {
            InitializeComponent();
        }

        public FormWyswietlanie(
            Criminal criminal,
            float zgodnosc)
        {
            InitializeComponent();

            this.criminal = criminal;

            NameResult.Text = criminal.Name;
            SurnameResult.Text = criminal.Surname;
            EyeResult.Text = criminal.EyeColor;
            HairResult.Text = criminal.HairColor;
            NationalityResult.Text = criminal.Nationality;
            CrimeResult.Text = criminal.Crime;
            Procenty.Text = $"{Math.Round(zgodnosc)}%";
        }

        private void ButtonGoBack_Click(
            object sender,
            RoutedEventArgs e)
        {
            NavigationService?.Navigate(new Form());
        }

        private void ButtonGenerate_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (criminal is null)
            {
                MessageBox.Show(
                    "Brak danych kryminalisty.",
                    "Błąd",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            SaveFileDialog dialog = new()
            {
                Filter = "Plik PDF (*.pdf)|*.pdf",
                FileName =
                    $"{criminal.Name}_{criminal.Surname}.pdf"
            };

            if (dialog.ShowDialog() != true)
            {
                return;
            }

            PdfService.Generate(
                criminal,
                dialog.FileName);

            MessageBox.Show(
                "Plik PDF został wygenerowany.",
                "Sukces",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }
}