
using System;
using System.Text;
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
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            GlobalVariables.LoadCriminalists();
            Form searchForm = new Form();
            searchForm.SearchRequested += ShowResults;
            SearchFrame.Navigate(searchForm);
        }

        private void ShowResults(
            string name,
            string surname,
            string eye,
            string hair,
            string nationality,
            string crime)
        {
            FormWyswietlanie results = new FormWyswietlanie(
                name,
                surname,
                eye,
                hair,
                nationality,
                crime
            );

            // Zamiana formularza na stronę z wynikami
            SearchFrame.Navigate(results);
        }
    }
}