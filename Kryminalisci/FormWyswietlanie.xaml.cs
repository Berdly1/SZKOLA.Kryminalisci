using Microsoft.Win32;
using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Kryminalisci
{
    public partial class FormWyswietlanie : Page
    {
        private readonly Criminal? criminal;


        public FormWyswietlanie(Criminal criminal, float zgodnosc)
        {
            InitializeComponent();

            this.criminal = criminal;

            NameResult.Text = criminal.Name;
            SurnameResult.Text = criminal.Surname;
            EyeResult.Text = criminal.EyeColor;
            HairResult.Text = criminal.HairColor;
            NationalityResult.Text = criminal.Nationality;
            CrimeResult.Text = criminal.Crime;
            Procenty.Text = $"{Math.Round(zgodnosc)}% accuracy";
            double procent = Math.Round(zgodnosc);
            if (procent == 100)
            {
                Procenty.Foreground = Brushes.Green;
            }
            if (procent < 20)
            {
                Procenty.Foreground = Brushes.Red;
            }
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
                    "No criminal record.",
                    "Error",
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
                "The PDF file has been generated.",
                "Success",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }
}